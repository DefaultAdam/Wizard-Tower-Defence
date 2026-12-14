using UnityEngine;

// skill tree manager
public class SkillTree : MonoBehaviour
{
    public static SkillTree instance; // static reference to skill tree
    public int TreeTokens = 0; // current tree token balance

    public static readonly Branch[] branches = { Branch.Physical, Branch.Mechanic, Branch.Magic, Branch.Imaginary }; // all specialisation branches

    public int apprenticeUnlockSP = 250; // sp milestone needed to unlock level 1 apprentices
    public int apprenticePathTokenCost = 1; // tree tokens needed to unlock an apprentice path
    public int apprenticeUpgradeCost = 100; // fee to upgrade recruit to level 1 apprentice
    public int veteranUnlockSP = 650; // sp milestone needed to unlock level 2 veterans
    public int veteranPathTokenCost = 2; // tree tokens needed to unlock a veteran path
    public int veteranUpgradeCost = 150; // fee to upgrade apprentice to level 2 veteran

    private bool[] apprenticeUnlocked = new bool[5]; // unlocked apprentice paths indexed by branch
    private bool[] veteranUnlocked = new bool[5]; // unlocked veteran paths indexed by branch
    public int masterUnlockSP = 1100; // sp milestone needed to unlock level 3 masters
    public int masterUpgradeCost = 200; // fee to upgrade veteran to level 3 master

    public Color recruitColour = Color.white; // colour for level 0 recruits
    public Color physicalColour = new Color(0.78f, 0.6f, 0.42f); // light brown
    public Color mechanicColour = new Color(0.45f, 0.56f, 0.68f); // grey blue
    public Color magicColour = new Color(0.6f, 0.3f, 0.85f); // purple
    public Color imaginaryColour = new Color(1f, 0.85f, 0.2f); // yellow

    // initialise instance on awake
    void Awake()
    {
        instance = this;
        TreeTokens = 0;
    }

    public void AwardTreeToken()
    {
        TreeTokens++;
    }

    public bool TrySpendTreeTokens(int amount)
    {
        if (amount <= 0 || TreeTokens < amount)
        {
            return false;
        }

        TreeTokens = TreeTokens - amount;
        return true;
    }

    // get current sp from hud
    public int GetCurrentSP()
    {
        if (HUD.instance == null)
        {
            return 0;
        }

        return HUD.instance.currentSP;
    }

    // get sp milestone needed for a level
    public int GetUnlockSP(int level)
    {
        if (level == 1)
        {
            return apprenticeUnlockSP;
        }

        if (level == 2)
        {
            return veteranUnlockSP;
        }

        if (level == 3)
        {
            return masterUnlockSP;
        }

        return 0;
    }

    public int GetPathTokenCost(int level)
    {
        if (level == 1)
        {
            return apprenticePathTokenCost;
        }

        if (level == 2)
        {
            return veteranPathTokenCost;
        }

        return 0;
    }

    // check if a branch path has been unlocked in the skill tree for a level
    public bool IsPathUnlocked(Branch branch, int level)
    {
        if (level <= 0)
        {
            return true;
        }

        if (branch == Branch.None)
        {
            return false;
        }

        if (level == 1)
        {
            return apprenticeUnlocked[(int)branch];
        }

        if (level == 2 || level == 3)
        {
            return veteranUnlocked[(int)branch];
        }

        return false;
    }

    // check if a skill tree path can be unlocked and give the reason if not
    public bool CanUnlockPath(Branch branch, int level, out string reason)
    {
        reason = "";

        if (branch == Branch.None || level < 1 || level > 2)
        {
            reason = "Unavailable";
            return false;
        }

        if (IsPathUnlocked(branch, level))
        {
            reason = "Unlocked";
            return false;
        }

        if (level == 2 && !IsPathUnlocked(branch, 1))
        {
            reason = "Needs Level 1";
            return false;
        }

        if (GetCurrentSP() < GetUnlockSP(level))
        {
            reason = "Needs " + GetUnlockSP(level) + " SP milestone";
            return false;
        }

        int tokenCost = GetPathTokenCost(level);
        string tokenName = "tree tokens";

        if (tokenCost == 1)
        {
            tokenName = "tree token";
        }

        if (TreeTokens < tokenCost)
        {
            reason = "Needs " + tokenCost + " " + tokenName;
            return false;
        }

        reason = "Unlock: " + tokenCost + " " + tokenName;
        return true;
    }

    // spend tree tokens to unlock a skill tree path
    public bool TryUnlockPath(Branch branch, int level)
    {
        string reason;

        if (!CanUnlockPath(branch, level, out reason))
        {
            return false;
        }

        int cost = GetPathTokenCost(level);

        if (!TrySpendTreeTokens(cost))
        {
            return false;
        }

        if (level == 1)
        {
            apprenticeUnlocked[(int)branch] = true;
        }
        else if (level == 2)
        {
            veteranUnlocked[(int)branch] = true;
        }

        return true;
    }

    // get fee to upgrade a troop to a level
    public int GetUpgradeCost(int level)
    {
        if (level == 1)
        {
            return apprenticeUpgradeCost;
        }

        if (level == 2)
        {
            return veteranUpgradeCost;
        }

        if (level == 3)
        {
            return masterUpgradeCost;
        }

        return 0;
    }

    // get display colour for a branch
    public Color GetBranchColour(Branch branch)
    {
        if (branch == Branch.Physical)
        {
            return physicalColour;
        }

        if (branch == Branch.Mechanic)
        {
            return mechanicColour;
        }

        if (branch == Branch.Magic)
        {
            return magicColour;
        }

        if (branch == Branch.Imaginary)
        {
            return imaginaryColour;
        }

        return recruitColour;
    }

    // check if a troop can be upgraded to a branch tier and give reason if not
    public bool CanUpgradeTroop(Tower tower, Branch branch, int targetLevel, out string reason)
    {
        reason = "";

        if (tower == null || tower.level != targetLevel - 1)
        {
            reason = "Unavailable";
            return false;
        }

        if (targetLevel >= 2 && tower.branch != branch)
        {
            reason = "Wrong path";
            return false;
        }

        if (!IsPathUnlocked(branch, targetLevel))
        {
            reason = "Path locked in tree";
            return false;
        }

        if (GetCurrentSP() < GetUnlockSP(targetLevel))
        {
            reason = "Needs " + GetUnlockSP(targetLevel) + " SP milestone";
            return false;
        }

        if (GetCurrentSP() < GetUpgradeCost(targetLevel))
        {
            reason = "Not enough SP";
            return false;
        }

        reason = GetUpgradeCost(targetLevel) + " SP";
        return true;
    }

    // spend sp to upgrade a placed troop
    public bool TryUpgradeTroop(Tower tower, Branch branch, int targetLevel)
    {
        string reason;

        if (!CanUpgradeTroop(tower, branch, targetLevel, out reason))
        {
            return false;
        }

        int cost = GetUpgradeCost(targetLevel);

        if (HUD.instance != null)
        {
            HUD.instance.DeductSP(cost);
            FloatingText.SpawnWorld(tower.transform.position + Vector3.up * 0.9f, "-" + cost + " SP", new Color(1f, 0.35f, 0.3f), 1f);
        }

        if (targetLevel == 1)
        {
            Tower apprenticeTemplate = null;

            if (GridSelector.instance != null && GridSelector.instance.veteranPrefab != null)
            {
                apprenticeTemplate = GridSelector.instance.veteranPrefab.GetComponent<Tower>();
            }

            tower.UpgradeToApprentice(branch, apprenticeTemplate);
        }
        else if (targetLevel == 2)
        {
            Tower veteranTemplate = null;

            if (GridSelector.instance != null && GridSelector.instance.veteranPrefab != null)
            {
                veteranTemplate = GridSelector.instance.veteranPrefab.GetComponent<Tower>();
            }

            tower.UpgradeToVeteran(veteranTemplate);
        }
        else if (targetLevel == 3)
        {
            tower.UpgradeToMaster(null);
        }

        // show the upgrade on the board, a colour burst plus the new troop name
        Color branchColour = tower.GetBranchColour();
        FloatingText.SpawnWorld(tower.transform.position + Vector3.up * 1.6f, tower.GetTroopName(), branchColour, 1.1f);
        BoltImpact.Spawn(tower.transform.position + Vector3.up * 0.6f, branchColour, 1.4f, 10, 0.4f);
        tower.PlayUpgradePop();

        return true;
    }

    // get display name for a troop of a branch and level
    public static string GetTroopName(Branch branch, int level)
    {
        if (level <= 0)
        {
            return "Recruit";
        }

        if (branch == Branch.None)
        {
            if (level == 1)
            {
                return "Apprentice";
            }

            if (level == 2)
            {
                return "Veteran";
            }

            return "Master";
        }

        if (level == 1)
        {
            return branch + " Apprentice";
        }

        if (level == 2)
        {
            return branch + " Veteran";
        }

        return branch + " Master";
    }

    // get display text for a level tier
    public static string GetLevelName(int level)
    {
        if (level == 1)
        {
            return "Level 1 Apprentice";
        }

        if (level == 2)
        {
            return "Level 2 Veteran";
        }

        if (level == 3)
        {
            return "Level 3 Master";
        }

        return "Level 0 Recruit";
    }

    // short line saying what a paths power does, shown on the troop panel and skill tree
    // veterans and masters get the stronger version so they share a line
    public static string GetPowerDescription(Branch branch, int level)
    {
        bool veteran = level >= 2;

        if (branch == Branch.Physical)
        {
            return veteran ? "Fires big energy bolts, faster" : "Fires big energy bolts between attacks";
        }

        if (branch == Branch.Mechanic)
        {
            return veteran ? "Throws enemies 3 tiles back" : "Throws enemies 2 tiles back down the path";
        }

        if (branch == Branch.Magic)
        {
            return veteran ? "Traps enemies in a bubble for 2.5s" : "Traps enemies in a bubble for 1.5s";
        }

        if (branch == Branch.Imaginary)
        {
            return veteran ? "Builds tougher walls, more often" : "Builds a wall on the path in front of enemies";
        }

        // recruits dont have a power
        return "";
    }
}
