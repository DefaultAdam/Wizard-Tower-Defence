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
