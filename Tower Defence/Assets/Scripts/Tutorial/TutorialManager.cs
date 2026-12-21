using UnityEngine;

// controls step-by-step tutorial flow
public class TutorialManager : MonoBehaviour
{
    public TutorialUI tutorialUI;
    public GameObject gruntPrefab;
    public Grid grid;

    private int currentTutorialStep = 0;
    private GameObject activeEnemyTutorial;
    private bool enemySpawned = false;
    private int benchCountBeforeDeploy = 0;

    void Start()
    {
        if (grid == null)
        {
            grid = FindObjectOfType<Grid>();
        }

        if (tutorialUI == null)
        {
            tutorialUI = GetComponent<TutorialUI>();
        }

        if (tutorialUI == null)
        {
            return;
        }

        tutorialUI.SetNextAction(NextTutorialStep);
        ShowCurrentTutorialStep();
    }

    void Update()
    {
        if (currentTutorialStep == 1 && GridSelector.instance != null && GridSelector.instance.placedTowers >= 1)
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 3 && enemySpawned && activeEnemyTutorial == null)
        {
            enemySpawned = false;
            NextTutorialStep();
        }
        else if (currentTutorialStep == 5 && HasUnlockedAnyBranch())
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 6 && HasUpgradedTower())
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 8 && ReserveBench.instance != null && ReserveBench.instance.benchedUnits >= 1)
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 9 && ReserveBench.instance != null && ReserveBench.instance.benchedUnits < benchCountBeforeDeploy)
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 11 && HasSuperUnit())
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 13 && CountSuperTowersOnField() >= 1)
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 15 && CountSuperTowersOnField() >= 2)
        {
            NextTutorialStep();
        }
        else if (currentTutorialStep == 17 && enemySpawned && activeEnemyTutorial == null)
        {
            enemySpawned = false;
            NextTutorialStep();
        }
    }

    void NextTutorialStep()
    {
        currentTutorialStep = currentTutorialStep + 1;
        ShowCurrentTutorialStep();
    }

    void ShowCurrentTutorialStep()
    {
        if (currentTutorialStep == 0)
        {
            tutorialUI.ShowTutorialStep("Step 1: Welcome and SP", "Skill Points (SP) are both used as your currency and for your fortress health. Click Next to continue.", true);
        }
        else if (currentTutorialStep == 1)
        {
            tutorialUI.ShowTutorialStep("Step 2: Place Recruit", "Click Recruit button, left-click any open green tile beside the path to place a unit down(20 SP cost).", false);
        }
        else if (currentTutorialStep == 2)
        {
            tutorialUI.ShowTutorialStep("Recruit has been Placed!", "Your placed recruit will automatically attack incoming enemies.", true);
        }
        else if (currentTutorialStep == 3)
        {
            tutorialUI.ShowTutorialStep("Step 3: Defend the Path", "A Grunt is coming! Watch as your recruit defends your fortress. Kills earn you SP, breaches will drain your SP.", false);
            SpawnTutorialEnemy(gruntPrefab, 50.00f);
        }
        else if (currentTutorialStep == 4)
        {
            tutorialUI.ShowTutorialStep("Grunt Successfully Killed!", "Good Job killing the grunt! You earned 4 SP. Earning SP grows your pool so that you can buy more units and unlock upgrades. Click Next to continue.", true);
        }
        else if (currentTutorialStep == 5)
        {
            EnsureMinimumSP(400);
            tutorialUI.ShowTutorialStep("Step 4: Skill Tree", "We've given you 400 SP! Open the Skill Tree (Tab or the button) and unlock any Level 1 path (25 SP cost).", false);
        }
        else if (currentTutorialStep == 6)
        {
            EnsureMinimumSP(350);
            tutorialUI.ShowTutorialStep("Step 5: Upgrade a Troop", "Close the Skill Tree, click the placed recruit on the map, and upgrade it to Level 1 (100 SP cost).", false);
        }
        else if (currentTutorialStep == 7)
        {
            tutorialUI.ShowTutorialStep("Troop Successfully Upgraded!", "Your recruit has now become a Level 1 Apprentice that now has its own magic ability. Click Next to continue.", true);
        }
        else if (currentTutorialStep == 8)
        {
            EnsureMinimumSP(100);
            tutorialUI.ShowTutorialStep("Step 6: Reserve Bench", "Send a unit to the Bench by selecting it and pressing X, or by pressing B / clicking a bench slot to hire. Benched units keep any upgrades and earn passive SP during each wave.", false);
        }
        else if (currentTutorialStep == 9)
        {
            benchCountBeforeDeploy = ReserveBench.instance != null ? ReserveBench.instance.benchedUnits : 1;
            tutorialUI.ShowTutorialStep("Step 7: Deploy from Bench", "Deploy a unit from the Reserve Bench by clicking Deploy on it's slot or by dragging it onto a green tile.", false);
        }
        else if (currentTutorialStep == 10)
        {
            tutorialUI.ShowTutorialStep("Reserve Bench Completed!", "Benched units keep their current level and magic branch whereever they are redeployed. Click Next to continue.", true);
        }
        else if (currentTutorialStep == 11)
        {
            EnsureMinimumSP(1200);
            GiveThreeMastersOnBench();
            tutorialUI.ShowTutorialStep("Step 8: 3-to-1 Super Fusion", "We've given you three Level 3 Physical Masters on your bench. Click Fuse on the bench twice to merge them into a Super Apprentice that has 6x the power.", false);
        }
        else if (currentTutorialStep == 12)
        {
            tutorialUI.ShowTutorialStep("Super Apprentice Created!", "You fused three Level 3 Masters into a Super Apprentice that has 6x the power. Click Next to deploy it.", true);
        }
        else if (currentTutorialStep == 13)
        {
            if (GridSelector.instance != null && GridSelector.instance.maxTowers <= GridSelector.instance.placedTowers)
            {
                GridSelector.instance.maxTowers = GridSelector.instance.placedTowers + 1;
            }
            tutorialUI.ShowTutorialStep("Step 9: Deploy Super Apprentice", "Deploy your Super Physical Apprentice from the bench onto a green 2x2 area beside the path.", false);
        }
        else if (currentTutorialStep == 14)
        {
            SpawnBattlefieldMasters();
            tutorialUI.ShowTutorialStep("Step 10: Battlefield Super Fusion", "Battlefield fusion combines 3 matching Level 3 units that are within a 3x3 grid. Click next to try it out.", true);
        }
        else if (currentTutorialStep == 15)
        {
            tutorialUI.ShowTutorialStep("Step 10: Battlefield Super Fusion", "Click one of the 3 purple magic masters on the map, click fuse, select the other 2, click fuse again, then place it on a green 2x2 area.", false);
        }
        else if (currentTutorialStep == 16)
        {
            tutorialUI.ShowTutorialStep("Battlefield Fusion Complete!", "You now know both bench and battlefield super fusion! Click next to continue.", true);
        }
        else if (currentTutorialStep == 17)
        {
            tutorialUI.ShowTutorialStep("Step 11: Super Apprentices in Action", "A difficult enemy is coming down the path! Watch your Super Apprentices crush it.", false);
            SpawnTutorialEnemy(gruntPrefab, 120.00f);
        }
        else if (currentTutorialStep == 18)
        {
            tutorialUI.ShowTutorialStep("Tutorial Complete!", "You now know all the basics of the game. Reaching 3000 SP in a real game allows you to defeat the Dark Evil Wizard and win the game. Click Menu to return to the Main Menu.", false);
        }
    }

    void EnsureMinimumSP(int targetSP)
    {
        if (HUD.instance != null && HUD.instance.currentSP < targetSP)
        {
            HUD.instance.AddSP(targetSP - HUD.instance.currentSP, false);
        }
    }

    bool HasUnlockedAnyBranch()
    {
        if (SkillTree.instance == null)
        {
            return false;
        }

        foreach (Branch branch in SkillTree.branches)
        {
            if (SkillTree.instance.IsPathUnlocked(branch, 1))
            {
                return true;
            }
        }

        return false;
    }

    bool HasUpgradedTower()
    {
        Tower[] towers = FindObjectsOfType<Tower>();
        foreach (Tower tower in towers)
        {
            if (tower.level >= 1)
            {
                return true;
            }
        }

        return false;
    }

    void GiveThreeMastersOnBench()
    {
        if (ReserveBench.instance == null)
        {
            return;
        }

        for (int i = 0; i < 3; i++)
        {
            ReserveBench.instance.slots[i] = new BenchUnit
            {
                occupied = true,
                level = 3,
                branch = Branch.Physical,
                isSuper = false
            };
        }

        ReserveBench.instance.UpdateBenchedCount();
        ReserveBench.instance.UpdateUI();
    }

    bool HasSuperUnit()
    {
        if (ReserveBench.instance == null)
        {
            return false;
        }

        foreach (BenchUnit unit in ReserveBench.instance.slots)
        {
            if (unit.occupied && unit.isSuper)
            {
                return true;
            }
        }

        return false;
    }

    int CountSuperTowersOnField()
    {
        int count = 0;
        foreach (Tower tower in FindObjectsOfType<Tower>())
        {
            if (tower.isSuper) count++;
        }
        return count;
    }

    void SpawnBattlefieldMasters()
    {
        if (grid == null || GridSelector.instance == null || GridSelector.instance.towerPrefab == null) return;

        for (int x = 5; x < grid.width - 2; x++)
        {
            Vector2Int c0 = new Vector2Int(x, 10);
            Vector2Int c1 = new Vector2Int(x + 1, 10);
            Vector2Int c2 = new Vector2Int(x, 11);
            Vector2Int c3 = new Vector2Int(x + 1, 11);

            if (grid.GetCellType(c0) != Grid.CellType.Free || grid.GetCellType(c1) != Grid.CellType.Free ||
                grid.GetCellType(c2) != Grid.CellType.Free || grid.GetCellType(c3) != Grid.CellType.Free)
                continue;

            Vector2Int[] spots = { c0, c1, c2 };

            foreach (Vector2Int cell in spots)
            {
                GameObject obj = Instantiate(GridSelector.instance.towerPrefab, grid.GetCellCenter(cell), Quaternion.identity);
                Tower tower = obj.GetComponent<Tower>();
                tower.branch = Branch.Magic;
                tower.level = 3;
                tower.ApplyColour();
                grid.SetCellType(cell, Grid.CellType.Used);
                GridSelector.instance.placedTowers = GridSelector.instance.placedTowers + 1;
            }

            GridSelector.instance.maxTowers = Mathf.Max(GridSelector.instance.maxTowers, GridSelector.instance.placedTowers + 1);
            return;
        }
    }

    void SpawnTutorialEnemy(GameObject prefab, float health)
    {
        if (prefab == null || grid == null)
        {
            Debug.LogError("TutorialManager: gruntPrefab or grid has not been assigned on the TutorialController.");
            return;
        }

        Vector2Int[] path = grid.GetPath(0);
        if (path == null || path.Length == 0)
        {
            return;
        }

        Vector3 spawnPos = grid.GetCellCenter(path[0]);
        activeEnemyTutorial = Instantiate(prefab, spawnPos, Quaternion.identity);
        enemySpawned = true;

        Health enemyHealth = activeEnemyTutorial.GetComponent<Health>();
        if (enemyHealth != null)
        {
            enemyHealth.maxHealth = health;
            enemyHealth.currentHealth = health;
        }

        EnemyMovement movement = activeEnemyTutorial.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.grid = grid;
            movement.pathNumber = 0;
        }
    }
}
