using UnityEngine;

// spawner for enemy waves along grid paths
public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; // enemy prefab to spawn
    public GameObject sprintPrefab;
    public GameObject juggernautPrefab;
    public GameObject disruptPrefab;
    public int sprintStartWave = 3;
    public int juggernautStartWave = 6;
    public int disruptStartWave = 8;
    public int healthScalingStartWave = 3; // wave when enemy health increase begins
    public float healthGrowthPerWave = 1.07f; // compounding health multiplier each scaling wave
    public Grid grid; // reference to grid
    public float timeBetweenWaves = 10f; // countdown between waves in seconds
    public float spawnInterval = 0.4f; // seconds between individual enemy spawns
    public float spawnRateIncrease = 0.05f; // reduction in spawn interval each wave
    public float minimumSpawnInterval = 0.15f; // lowest spawn interval limit
    public int enemiesPerWave = 5; // number of enemies in first wave
    public int maxEnemiesPerWave = 60; // hard cap so late waves do not run away
    public float difficultyHealthMultiplier = 1f; // difficulty health scaling applied to every enemy
    public float breachDamageMultiplier = 1f; // difficulty fortress damage scaling

    public int baseEnemyBonus = 2; // extra enemies added each wave before round five

    public int roundFiveEnemyBonus = 3; // extra enemies added each wave starting round five

    public int roundTenEnemyBonus = 4; // extra enemies added each wave starting round ten

    public int roundFifteenEnemyBonus = 5; // extra enemies added each wave starting round fifteen
    public int currentWave = 0; // current wave counter

    public int groupSize = 1; // number of enemies to spawn in each group
    public int maxGroupSize = 6; // cap so late waves spawn a steadier stream
    public float enemyBaseHealth = 100f; // fallback health used when an enemy has no stats

    private float waveTimer = 10f; // countdown timer to next wave
    private float spawnTimer = 0f; // countdown timer to next enemy spawn
    private int enemiesLeftToSpawn = 0; // remaining enemies to spawn in wave
    private int currentPathIndex = 0; // current path index to spawn on
    private float enemyCountTimer = 0f; // refresh timer for the alive enemy count
    private int aliveEnemyCount = 0; // enemies still on the board this wave

    public bool isWaveInProgress = false; // check if wave is actively running
    private float currentEnemyHealth = 100f; // fallback health assigned when prefab stats are missing

    public static EnemySpawner instance; // static reference to enemy spawner

    // initialise instance on awake
    void Awake()
    {
        instance = this;
    }

    // initialise references on start
    void Start()
    {
        currentEnemyHealth = enemyBaseHealth;

        if (grid == null)
        {
            grid = FindObjectOfType<Grid>();
        }

        if (HUD.instance != null)
        {
            HUD.instance.SetWave(currentWave);
            HUD.instance.SetTimer(waveTimer);
        }
    }

    // handle wave timers and enemy spawning
    void Update()
    {
        // pause wave logic until difficulty is confirmed
        if (DifficultySelectionHUD.instance != null && !DifficultySelectionHUD.instance.isConfigured)
        {
            return;
        }

        if (isWaveInProgress)
        {
            if (enemiesLeftToSpawn > 0)
            {
                spawnTimer -= Time.deltaTime;

                if (spawnTimer <= 0f)
                {
                    SpawnGroup();
                    spawnTimer = spawnInterval;
                }
            }

            if (HUD.instance != null)
            {
                // refresh the alive count a few times a second so the hud can show how many are left
                enemyCountTimer -= Time.deltaTime;

                if (enemyCountTimer <= 0f)
                {
                    enemyCountTimer = 0.25f;
                    aliveEnemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
                }

                HUD.instance.SetWaveInProgress(enemiesLeftToSpawn + aliveEnemyCount);
            }

            if (enemiesLeftToSpawn <= 0 && GameObject.FindWithTag("Enemy") == null)
            {
                isWaveInProgress = false;
                waveTimer = timeBetweenWaves;

                bool fortressSurvived = HUD.instance == null || HUD.instance.currentSP > 0;
                bool gameOver = HUD.instance != null && HUD.instance.gameOverPanel != null && HUD.instance.gameOverPanel.activeSelf;

                if (fortressSurvived && !gameOver)
                {
                    WaveBanner.ShowCleared();
                }

                if (HUD.instance != null && SkillTree.instance != null && fortressSurvived && !gameOver)
                {
                    SkillTree.instance.AwardTreeToken();
                    HUD.instance.ShowTreeTokenReward();
                }
            }

            return;
        }

        waveTimer -= Time.deltaTime;

        if (HUD.instance != null)
        {
            HUD.instance.SetTimer(waveTimer);
        }

        if (waveTimer <= 0f)
        {
            StartNextWave();
        }
    }

    // calculate total enemies to spawn in wave
    int CalculateWaveEnemyCount(int wave)
    {
        int count = enemiesPerWave;

        for (int i = 2; i <= wave; i++)
        {
            if (i >= 15)
            {
                count += roundFifteenEnemyBonus;
            }
            else if (i >= 10)
            {
                count += roundTenEnemyBonus;
            }
            else if (i >= 5)
            {
                count += roundFiveEnemyBonus;
            }
            else
            {
                count += baseEnemyBonus;
            }
        }

        return Mathf.Min(count, maxEnemiesPerWave);
    }

    // begin next enemy wave
    void StartNextWave()
    {
        currentWave++;
        isWaveInProgress = true;

        // round cutscene first, it pauses the game so the wave only starts once its finished
        if (CutscenePlayer.instance != null)
        {
            CutscenePlayer.instance.Play(CutsceneLibrary.GetRoundCutscene(currentWave));
        }
        int totalEnemies = CalculateWaveEnemyCount(currentWave);

        if (totalEnemies < 1)
        {
            totalEnemies = 1;
        }

        enemiesLeftToSpawn = totalEnemies;
        waveTimer = timeBetweenWaves;
        spawnTimer = 0f;

        spawnInterval -= spawnRateIncrease;

        if (spawnInterval < minimumSpawnInterval)
        {
            spawnInterval = minimumSpawnInterval;
        }

        if (HUD.instance != null)
        {
            HUD.instance.SetWave(currentWave);
        }

        WaveBanner.ShowWave(currentWave, totalEnemies);

        if (currentWave > 1 && currentWave % 2 == 0 && groupSize < maxGroupSize)
        {
            groupSize++;
        }

        if (GridSelector.instance != null)
        {
            GridSelector.instance.UpdateAllowedTowers(currentWave);
        }

        if (currentWave == 1)
        {
            currentEnemyHealth = enemyBaseHealth;
        }
    }

    // spawn group of enemies on paths
    void SpawnGroup()
    {
        for (int i = 0; i < groupSize; i++)
        {
            if (enemiesLeftToSpawn > 0)
            {
                SpawnEnemy();
                enemiesLeftToSpawn--;
            }
        }
    }

    // choose enemy prefab based on current wave probabilities
    GameObject ChooseEnemyPrefab()
    {
        if (currentWave < sprintStartWave)
        {
            return enemyPrefab;
        }

        float roll = Random.value;

        if (currentWave < juggernautStartWave)
        {
            if (sprintPrefab != null && roll < 0.50f)
            {
                return sprintPrefab;
            }

            return enemyPrefab;
        }

        if (currentWave >= disruptStartWave)
        {
            if (roll < 0.05f)
            {
                return disruptPrefab;
            }

            if (juggernautPrefab != null && roll < 0.25f)
            {
                return juggernautPrefab;
            }

            if (sprintPrefab != null && roll < 0.55f)
            {
                return sprintPrefab;
            }

            return enemyPrefab;
        }

        if (juggernautPrefab != null && roll < 0.12f)
        {
            return juggernautPrefab;
        }

        if (sprintPrefab != null && roll < 0.525f)
        {
            return sprintPrefab;
        }

        return enemyPrefab;
    }

    // spawn single enemy on path
    void SpawnEnemy()
    {
        if (enemyPrefab == null || grid == null)
        {
            return;
        }

        Vector2Int[] path = grid.GetPath(currentPathIndex);

        if (path == null || path.Length == 0)
        {
            return;
        }

        Vector3 spawnPosition = grid.GetCellCenter(path[0]);
        GameObject enemyObject = Instantiate(ChooseEnemyPrefab(), spawnPosition, Quaternion.identity);

        Health enemyHealth = enemyObject.GetComponent<Health>();
        Enemy enemyScript = enemyObject.GetComponent<Enemy>();

        if (enemyHealth != null)
        {
            float totalHealth = currentEnemyHealth;

            if (enemyScript != null)
            {
                totalHealth = enemyScript.baseHealth;

                // standard enemies scale from round three and specials from the wave after they debut
                int firstScalingWave = enemyScript.startWave <= 1
                    ? healthScalingStartWave
                    : enemyScript.startWave + 1;

                if (currentWave >= firstScalingWave)
                {
                    int scalingWaves = currentWave - firstScalingWave + 1;

                    // flat growth keeps early waves readable
                    totalHealth += scalingWaves * enemyScript.healthPerWave;

                    // compounding growth makes late waves outpace linear tower damage
                    totalHealth *= Mathf.Pow(healthGrowthPerWave, scalingWaves);
                }
            }

            // difficulty scales every enemy including the fallback health path
            totalHealth *= difficultyHealthMultiplier;

            enemyHealth.maxHealth = totalHealth;
            enemyHealth.currentHealth = totalHealth;
        }

        EnemyMovement movement = enemyObject.GetComponent<EnemyMovement>();

        if (movement != null)
        {
            movement.grid = grid;
            movement.pathNumber = currentPathIndex;
        }

        currentPathIndex = (currentPathIndex + 1) % 3;
    }
}
