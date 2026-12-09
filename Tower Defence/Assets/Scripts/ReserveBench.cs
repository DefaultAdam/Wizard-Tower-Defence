using UnityEngine;

[System.Serializable]
public struct BenchUnit
{
    public bool occupied;
    public int level;
    public Branch branch;
    public bool isSuper;
    public bool hasCombatStats; // newly recruited bench units still use prefab defaults
    public float attackRange;
    public float attackCooldown;
    public float damage;
    public float damagePerWave;
    public float aoeRadius;
    public float aoeDamagePercent;
    public TargetPriority targetPriority;
    public float rotationSpeed;
    public GameObject projectilePrefab;
    public float veteranWallHealth;
    public float veteranWallCooldown;
    public float veteranWallLifetime;

    public string GetTroopName()
    {
        return isSuper ? "Super " + branch : SkillTree.GetTroopName(branch, level);
    }

    // restore saved values without charging upgrade fees again
    public void RestoreTo(Tower tower)
    {
        if (!occupied || tower == null)
        {
            return;
        }

        tower.level = level;
        tower.branch = branch;
        tower.isSuper = isSuper;
        if (hasCombatStats)
        {
            tower.attackRange = attackRange;
            tower.attackCooldown = attackCooldown;
            tower.damage = damage;
            tower.damagePerWave = damagePerWave;
            tower.aoeRadius = aoeRadius;
            tower.aoeDamagePercent = aoeDamagePercent;
            tower.targetPriority = targetPriority;
            tower.rotationSpeed = rotationSpeed;
            tower.projectilePrefab = projectilePrefab;
            tower.veteranWallHealth = veteranWallHealth;
            tower.veteranWallCooldown = veteranWallCooldown;
            tower.veteranWallLifetime = veteranWallLifetime;
        }

        tower.ApplyColour();
    }

    // copy base stats leaving wave bonuses to be calculated when the unit fights
    public static BenchUnit FromTower(Tower tower)
    {
        if (tower == null)
        {
            return new BenchUnit();
        }

        return new BenchUnit
        {
            occupied = true,
            level = tower.level,
            branch = tower.branch,
            isSuper = tower.isSuper,
            hasCombatStats = true,
            attackRange = tower.attackRange,
            attackCooldown = tower.attackCooldown,
            damage = tower.damage,
            damagePerWave = tower.damagePerWave,
            aoeRadius = tower.aoeRadius,
            aoeDamagePercent = tower.aoeDamagePercent,
            targetPriority = tower.targetPriority,
            rotationSpeed = tower.rotationSpeed,
            projectilePrefab = tower.projectilePrefab,
            veteranWallHealth = tower.veteranWallHealth,
            veteranWallCooldown = tower.veteranWallCooldown,
            veteranWallLifetime = tower.veteranWallLifetime
        };
    }
}

// reserve bench manager for unplaced units and passive sp generation
public class ReserveBench : MonoBehaviour
{
    public static ReserveBench instance; // static reference to reserve bench

    public int benchedUnits = 0; // number of units waiting on bench
    public int maxBenchUnits = 5; // maximum capacity of bench
    public int recruitCost = 20; // sp fee to hire recruit
    public float passiveMultiplier = 1.5f; // passive sp multiplier
    public int totalPassiveSPEarned = 0; // total passive sp earned
    public bool allowPassiveOutsideSpawner = false; // fallback for testing outside spawner
    public BenchUnit[] slots = new BenchUnit[5]; // unit details for each bench slot

    // initialise instance on awake
    void Awake()
    {
        instance = this;
    }

    // refresh hud on start
    void Start()
    {
        UpdateBenchedCount();
        UpdateUI();
    }

    // update count of benched units from slots
    public void UpdateBenchedCount()
    {
        int count = 0;
        if (slots != null)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].occupied)
                {
                    count++;
                }
            }
        }
        benchedUnits = count;
    }

    // check if bench slot is occupied
    public bool IsSlotOccupied(int slotIndex)
    {
        if (slots == null || slotIndex < 0 || slotIndex >= slots.Length)
        {
            return false;
        }
        return slots[slotIndex].occupied;
    }

    // bench fusion uses unit identity only benched units have no grid positions
    public bool CanFuseSlots(int firstIndex, int secondIndex, int thirdIndex, out string reason)
    {
        reason = "";
        if (!IsSlotOccupied(firstIndex) || !IsSlotOccupied(secondIndex) || !IsSlotOccupied(thirdIndex))
        {
            reason = "Select three occupied bench slots";
            return false;
        }

        if (firstIndex == secondIndex || firstIndex == thirdIndex || secondIndex == thirdIndex)
        {
            reason = "Select three different bench slots";
            return false;
        }

        BenchUnit first = slots[firstIndex];
        BenchUnit second = slots[secondIndex];
        BenchUnit third = slots[thirdIndex];
        if (first.level != 3 || second.level != 3 || third.level != 3)
        {
            reason = "All three units must be Level 3";
            return false;
        }

        if (first.isSuper || second.isSuper || third.isSuper)
        {
            reason = "Super Apprentices cannot fuse again";
            return false;
        }

        if (first.branch == Branch.None || first.branch != second.branch || first.branch != third.branch)
        {
            reason = "All three units must have the same specialisation branch";
            return false;
        }

        return true;
    }

    // keep the first selected unit's saved stats matching battlefield fusion
    public bool TryFuseSlots(int firstIndex, int secondIndex, int thirdIndex, out string reason)
    {
        if (!CanFuseSlots(firstIndex, secondIndex, thirdIndex, out reason))
        {
            return false;
        }

        slots[firstIndex].isSuper = true;
        slots[secondIndex] = new BenchUnit();
        slots[thirdIndex] = new BenchUnit();
        UpdateBenchedCount();
        UpdateUI();
        return true;
    }

    // check if bench contains 3 matching level 3 units eligible for fusion
    public bool HasFusibleUnits()
    {
        if (slots == null) return false;
        System.Collections.Generic.Dictionary<Branch, int> counts = new System.Collections.Generic.Dictionary<Branch, int>();
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].occupied && slots[i].level == 3 && !slots[i].isSuper && slots[i].branch != Branch.None)
            {
                if (!counts.ContainsKey(slots[i].branch))
                {
                    counts[slots[i].branch] = 0;
                }
                counts[slots[i].branch]++;
                if (counts[slots[i].branch] >= 3)
                {
                    return true;
                }
            }
        }
        return false;
    }

    // find first matching trio of level 3 bench slots
    public bool GetFusibleSlotIndices(out System.Collections.Generic.List<int> matchingIndices)
    {
        matchingIndices = new System.Collections.Generic.List<int>();
        if (slots == null) return false;
        System.Collections.Generic.Dictionary<Branch, System.Collections.Generic.List<int>> branchSlots = new System.Collections.Generic.Dictionary<Branch, System.Collections.Generic.List<int>>();
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].occupied && slots[i].level == 3 && !slots[i].isSuper && slots[i].branch != Branch.None)
            {
                if (!branchSlots.ContainsKey(slots[i].branch))
                {
                    branchSlots[slots[i].branch] = new System.Collections.Generic.List<int>();
                }
                branchSlots[slots[i].branch].Add(i);
                if (branchSlots[slots[i].branch].Count >= 3)
                {
                    matchingIndices = branchSlots[slots[i].branch].GetRange(0, 3);
                    return true;
                }
            }
        }
        return false;
    }

    // check if player can afford to hire into slot
    public bool CanRecruitToSlot(int slotIndex)
    {
        if (slots == null || slotIndex < 0 || slotIndex >= slots.Length)
        {
            return false;
        }

        if (slots[slotIndex].occupied)
        {
            return false;
        }

        if (HUD.instance == null)
        {
            return false;
        }

        return HUD.instance.currentSP > recruitCost;
    }

    // hire recruit directly into bench slot
    public bool RecruitToSlot(int slotIndex)
    {
        if (!CanRecruitToSlot(slotIndex))
        {
            return false;
        }

        if (HUD.instance != null)
        {
            HUD.instance.DeductSP(recruitCost);
            FloatingText.SpawnScreen(Input.mousePosition, "-" + recruitCost + " SP", new Color(1f, 0.35f, 0.3f), 1.1f);
        }

        slots[slotIndex] = new BenchUnit { occupied = true };
        UpdateBenchedCount();
        UpdateUI();
        return true;
    }

    // deploy recruit from bench slot
    public bool DeployFromSlot(int slotIndex)
    {
        if (!IsSlotOccupied(slotIndex))
        {
            return false;
        }

        slots[slotIndex] = new BenchUnit();
        UpdateBenchedCount();
        UpdateUI();
        return true;
    }

    // check if bench has free space
    public bool HasCapacity()
    {
        UpdateBenchedCount();
        return benchedUnits < maxBenchUnits;
    }

    // check if wave is currently active
    public bool IsWaveActive()
    {
        if (EnemySpawner.instance != null)
        {
            return EnemySpawner.instance.isWaveInProgress;
        }

        return allowPassiveOutsideSpawner;
    }

    // check if player can afford to recruit to bench
    public bool CanRecruitToBench()
    {
        if (!HasCapacity())
        {
            return false;
        }

        if (HUD.instance == null)
        {
            return false;
        }

        return HUD.instance.currentSP > recruitCost;
    }

    // recruit level 0 recruit to first free bench slot
    public bool RecruitToBench()
    {
        if (!CanRecruitToBench())
        {
            return false;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].occupied)
            {
                return RecruitToSlot(i);
            }
        }

        return false;
    }

    // deploy recruit from first occupied bench slot
    public bool DeployFromBench()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].occupied)
            {
                return DeployFromSlot(i);
            }
        }

        return false;
    }

    // save a battlefield unit in the first free slot before its object is removed
    public bool BenchFromField(Tower tower)
    {
        if (tower == null || !HasCapacity())
        {
            return false;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].occupied)
            {
                slots[i] = BenchUnit.FromTower(tower);
                UpdateBenchedCount();
                UpdateUI();
                return true;
            }
        }

        return false;
    }

    // calculate passive sp reward for one unit
    public int CalculateUnitPassiveSP(int baseKillReward)
    {
        return Mathf.RoundToInt(baseKillReward * passiveMultiplier);
    }

    // calculate total passive sp reward for all benched units
    public int CalculateTotalPassiveSP(int baseKillReward)
    {
        UpdateBenchedCount();
        if (benchedUnits <= 0)
        {
            return 0;
        }

        return CalculateUnitPassiveSP(baseKillReward) * benchedUnits;
    }

    // process kill reward during active wave and give passive sp
    public int OnEnemyKilled(int baseKillReward)
    {
        if (!IsWaveActive())
        {
            return 0;
        }

        int passiveSP = CalculateTotalPassiveSP(baseKillReward);
        if (passiveSP > 0)
        {
            totalPassiveSPEarned += passiveSP;

            if (HUD.instance != null)
            {
                // the bonus line already shows this gain so skip the duplicate popup
                HUD.instance.AddSP(passiveSP, false);
                HUD.instance.ShowPassiveSPBonus(passiveSP);
            }
        }

        return passiveSP;
    }

    // refresh hud displays
    public void UpdateUI()
    {
        if (HUD.instance != null)
        {
            HUD.instance.UpdateBenchCount(benchedUnits, maxBenchUnits);
            HUD.instance.UpdateBenchButtonState();
        }

        if (ReserveBenchUI.instance != null)
        {
            ReserveBenchUI.instance.Refresh();
        }
    }
}
