using UnityEngine;
using UnityEngine.UI;

// heads up display for game stats and fortress energy
public class HUD : MonoBehaviour
{
    public static HUD instance; // static reference to hud

    public Text spText; // text display for current skill points
    public Text treeTokenText; // text display for current tree tokens
    private Text treeTokenRewardText; // temporary wave reward message
    public float treeTokenRewardDuration = 1.5f;
    private float treeTokenRewardTimer = 0f;
    public Text milestoneText; // text display for current milestone tier
    public Text waveText; // text display for current wave
    public Text timerText; // text display for wave countdown timer
    public Slider spSlider; // slider bar for fortress energy pool
    public GameObject gameOverPanel; // game over screen overlay
    public GameObject victoryPanel; // victory screen overlay
    public GameObject pausePanel; // pause screen overlay
    public GameObject inspectorPanel; // unit inspector panel overlay
    public Text unitNameText; // text display for selected unit name
    public Text unitLevelText; // text display for selected unit level tier
    public Text unitStatsText; // text display for selected unit combat stats
    public Text spDeductionText; // text display for energy subtraction
    public Text towerCountText; // text display for placed towers count
    public Button towerButton; // button to trigger tower placement
    public Button veteranButton; // button to trigger veteran tower placement
    public Text benchCountText; // text display for reserve bench count
    public Button benchButton; // button to trigger recruitment to reserve bench
    public Text passiveBonusText; // text display for passive sp bonus gained
    public float bonusDuration = 1.5f; // display duration for passive bonus text
    private float bonusTimer = 0f; // countdown timer for bonus display
    public float deductionDuration = 1.5f; // display duration for deduction text
    private float deductionTimer = 0f; // countdown timer for deduction display
    public int startingSP = 100; // starting fortress energy pool
    public int maxSP = 500; // maximum energy value for slider bar
    public int veteranUnlockSP = 350; // energy required to unlock veteran tower
    public int currentSP; // current fortress energy pool
    public int currentWave = 1; // current wave number
    public float waveTimer = 30f; // countdown timer for wave

    public Button speedButton; // button that switches between 1x and 2x speed
    public Text speedButtonText; // label on the speed toggle button
    public Text returnHoldText; // feedback while the return key is held

    // set instance and reset time scale on awake
    void Awake()
    {
        instance = this;

        if (ReserveBench.instance == null)
        {
            GameObject benchObj = new GameObject("ReserveBench");
            benchObj.AddComponent<ReserveBench>();
        }

        // the skill tree object went missing from the scene, so make one if theres none
        // search the scene instead of checking instance, its awake might not have run yet
        if (FindFirstObjectByType<SkillTree>() == null)
        {
            GameObject skillTreeObj = new GameObject("Skill Tree");
            skillTreeObj.AddComponent<SkillTree>();
        }

        if (GetComponent<ReserveBenchUI>() == null)
        {
            gameObject.AddComponent<ReserveBenchUI>();
        }

        if (GetComponent<DifficultySelectionHUD>() == null)
        {
            gameObject.AddComponent<DifficultySelectionHUD>();
        }

        // cutscenes get their own object, not on the hud, so their canvas can sit on top of everything
        if (CutscenePlayer.instance == null)
        {
            GameObject cutsceneObj = new GameObject("Cutscenes");
            cutsceneObj.AddComponent<CutscenePlayer>();
            cutsceneObj.AddComponent<CutsceneUI>();
        }

        Time.timeScale = 1f;
    }

    // initialise hud on start
    void Start()
    {
        // keep paused until difficulty is confirmed
        if (DifficultySelectionHUD.instance == null || DifficultySelectionHUD.instance.isConfigured)
        {
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 0f;
        }

        currentSP = startingSP;

        if (spSlider != null)
        {
            spSlider.maxValue = maxSP;
            spSlider.value = currentSP;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (inspectorPanel != null)
        {
            inspectorPanel.SetActive(false);
        }

        if (spDeductionText != null)
        {
            spDeductionText.text = "";
            spDeductionText.color = Color.red;
        }

        if (towerCountText != null && GridSelector.instance != null)
        {
            UpdateTowerCount(GridSelector.instance.placedTowers, GridSelector.instance.maxTowers);
        }

        if (towerButton != null)
        {
            towerButton.onClick.AddListener(OnTowerButtonClicked);
        }

        if (veteranButton != null)
        {
            veteranButton.onClick.AddListener(OnVeteranButtonClicked);
        }

        if (treeTokenText == null && spText != null)
        {
            treeTokenText = Instantiate(spText, spText.transform.parent);
            treeTokenText.name = "Tree Token Text";
            treeTokenText.transform.SetSiblingIndex(spText.transform.GetSiblingIndex() + 1);
            treeTokenText.rectTransform.anchoredPosition = treeTokenText.rectTransform.anchoredPosition + new Vector2(330f, 0f);
            treeTokenText.rectTransform.sizeDelta = new Vector2(360f, 45f);
            treeTokenText.fontSize = 24;
            treeTokenText.raycastTarget = false;
        }

        if (treeTokenText != null)
        {
            treeTokenRewardText = Instantiate(treeTokenText, treeTokenText.transform.parent);
            treeTokenRewardText.name = "Tree Token Reward Text";
            treeTokenRewardText.transform.SetSiblingIndex(treeTokenText.transform.GetSiblingIndex() + 1);
            treeTokenRewardText.rectTransform.anchoredPosition = treeTokenRewardText.rectTransform.anchoredPosition + new Vector2(0f, -26f);
            treeTokenRewardText.rectTransform.sizeDelta = new Vector2(360f, 25f);
            treeTokenRewardText.fontSize = 16;
            treeTokenRewardText.color = new Color(0.2f, 0.9f, 0.3f);
            treeTokenRewardText.raycastTarget = false;
            treeTokenRewardText.text = "";
        }

        UpdateTreeTokenText();
        EnsurePassiveBonusText();

        if (passiveBonusText != null)
        {
            passiveBonusText.text = "";
            passiveBonusText.color = new Color(0.2f, 0.9f, 0.3f);
        }

        UpdateSPText();
        UpdateMilestoneText();
        UpdateWaveText();
        UpdateTimerText();
        UpdateVeteranButtonState();
        UpdateBenchButtonState();

        if (speedButton != null)
        {
            speedButton.onClick.AddListener(OnSpeedButtonClicked);
        }

        RefreshSpeedButton();
        RefreshControlHints();
    }

    void OnSpeedButtonClicked()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.ToggleGameSpeed();
        }
    }

    // update the speed button to show the selected multiplier
    public void RefreshSpeedButton()
    {
        if (speedButtonText == null)
        {
            return;
        }

        if (GameManager.instance != null && GameManager.instance.IsDoubleSpeed)
        {
            speedButtonText.text = "Speed x2";
            speedButtonText.color = new Color(1f, 0.85f, 0.35f);
        }
        else
        {
            speedButtonText.text = "Speed x1";
            speedButtonText.color = Color.white;
        }
    }

    // show how long the player has held the return key or clear it at zero
    public void SetReturnHoldDisplay(float progress)
    {
        if (returnHoldText == null)
        {
            return;
        }

        if (progress <= 0f)
        {
            returnHoldText.text = "";
            return;
        }

        float remaining = PlayerControls.HoldToReturnSeconds * (1f - Mathf.Clamp01(progress));
        returnHoldText.text = "Keep holding "
            + PlayerControls.GetKeyLabel(ControlAction.ReturnToMenu)
            + " to return to menu ("
            + remaining.ToString("0.0")
            + "s)";
    }

    // keep pause and end-screen hints in sync with the saved bindings
    void RefreshControlHints()
    {
        string pauseLabel = PlayerControls.GetKeyLabel(ControlAction.Pause);
        string returnLabel = PlayerControls.GetKeyLabel(ControlAction.ReturnToMenu);

        Text pauseHint = FindChildText(pausePanel, "Pause Hint Text");
        if (pauseHint != null)
        {
            pauseHint.text = "Press "
                + pauseLabel
                + " to Resume   |   Hold "
                + returnLabel
                + " to return to menu";
        }

        string endHint = "Hold " + returnLabel + " to return to menu, or press " + pauseLabel + ".";
        Text gameOverText = FindChildText(gameOverPanel, "Game Over Text");
        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER\n\n\n    <size=24>" + endHint + "</size>";
        }

        Text victoryText = FindChildText(victoryPanel, "Victory Text");
        if (victoryText != null)
        {
            victoryText.text = "VICTORY!\n\n\n    <size=24>" + endHint + "</size>";
        }
    }

    Text FindChildText(GameObject root, string childName)
    {
        if (root == null)
        {
            return null;
        }

        Transform child = root.transform.Find(childName);
        if (child == null)
        {
            return null;
        }

        return child.GetComponent<Text>();
    }

    // refresh token balance and clear timed messages
    void Update()
    {
        UpdateTreeTokenText();

        if (treeTokenRewardTimer > 0f)
        {
            treeTokenRewardTimer = treeTokenRewardTimer - Time.deltaTime;
            if (treeTokenRewardTimer <= 0f && treeTokenRewardText != null)
            {
                treeTokenRewardText.text = "";
            }
        }

        if (deductionTimer > 0f)
        {
            deductionTimer -= Time.deltaTime;
            if (deductionTimer <= 0f)
            {
                if (spDeductionText != null)
                {
                    spDeductionText.text = "";
                }
            }
        }

        if (bonusTimer > 0f)
        {
            bonusTimer -= Time.deltaTime;
            if (bonusTimer <= 0f)
            {
                if (passiveBonusText != null)
                {
                    passiveBonusText.text = "";
                }
            }
        }

        UpdateBenchButtonState();
    }

    // show the tree token earned for completing a wave
    public void ShowTreeTokenReward()
    {
        if (treeTokenRewardText != null)
        {
            treeTokenRewardText.text = "+1 Tree Token";
            treeTokenRewardTimer = treeTokenRewardDuration;
        }
    }

    // update tree token balance display
    void UpdateTreeTokenText()
    {
        if (treeTokenText != null && SkillTree.instance != null)
        {
            treeTokenText.text = "Tree tokens: " + SkillTree.instance.TreeTokens;
        }
    }

    // update sp text display
    public void UpdateSPText()
    {
        if (spText != null)
        {
            spText.text = "SP: " + currentSP;
        }
    }

    // update current milestone tier text
    public void UpdateMilestoneText()
    {
        if (milestoneText == null)
        {
            return;
        }

        if (currentSP >= 500)
        {
            milestoneText.text = "Milestone: Ultimate Skill";
        }
        else if (currentSP >= 400)
        {
            milestoneText.text = "Milestone: Level 3 Master";
        }
        else if (currentSP >= 350)
        {
            milestoneText.text = "Milestone: Level 2 Veteran";
        }
        else if (currentSP >= 250)
        {
            milestoneText.text = "Milestone: Level 1 Apprentice";
        }
        else if (currentSP >= 100)
        {
            milestoneText.text = "Milestone: Level 0 Recruit";
        }
        else
        {
            milestoneText.text = "Milestone: None (Fortress Critical)";
        }
    }

    // update wave counter text
    public void UpdateWaveText()
    {
        if (waveText != null)
        {
            waveText.text = "Wave: " + currentWave;
        }
    }

    // update wave countdown timer text
    public void UpdateTimerText()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(waveTimer);
            timerText.text = "Next Wave: " + seconds + "s";
        }
    }

    // set wave number and refresh display
    public void SetWave(int waveNumber)
    {
        currentWave = waveNumber;
        UpdateWaveText();
    }

    // set wave timer and refresh display
    public void SetTimer(float timeRemaining)
    {
        waveTimer = timeRemaining;
        UpdateTimerText();
    }

    // set wave timer display to show wave is active
    public void SetWaveInProgress()
    {
        if (timerText != null)
        {
            timerText.text = "Wave In Progress";
        }
    }

    // update sp slider display
    public void UpdateSPSlider()
    {
        if (spSlider != null)
        {
            spSlider.value = currentSP;
        }
    }

    // check if fortress energy is depleted
    public void CheckGameOver()
    {
        if (currentSP <= 0)
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            Time.timeScale = 0f;
        }
    }

    // check if victory milestone is reached
    public void CheckVictory()
    {
        if (currentSP >= maxSP)
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }

            Time.timeScale = 0f;
        }
    }

    // modify sp and update display
    public void ModifySP(int amount)
    {
        currentSP += amount;

        if (currentSP < 0)
        {
            currentSP = 0;
        }

        UpdateSPText();
        UpdateMilestoneText();
        UpdateSPSlider();
        UpdateVeteranButtonState();
        UpdateBenchButtonState();
        CheckGameOver();
        CheckVictory();
    }

    // add sp to energy pool
    public void AddSP(int amount)
    {
        ModifySP(amount);
    }

    // deduct sp from energy pool
    public void DeductSP(int amount)
    {
        ModifySP(-amount);
    }

    // show energy subtraction amount in red colour
    public void ShowDeduction(int amount)
    {
        if (spDeductionText != null)
        {
            spDeductionText.text = "-" + amount;
            deductionTimer = deductionDuration;
        }
    }

    // update tower count text display
    public void UpdateTowerCount(int current, int max)
    {
        if (towerCountText != null)
        {
            towerCountText.text = "Towers: " + current + "/" + max;
        }
    }

    // update bench display
    public void UpdateBenchCount(int current, int max)
    {
        UpdateBenchButtonState();
    }

    // show passive sp bonus in green colour
    public void ShowPassiveSPBonus(int amount)
    {
        if (passiveBonusText != null)
        {
            passiveBonusText.text = "+" + amount + " SP (1.5x Bench)";
            bonusTimer = bonusDuration;
        }
    }

    // handle bench recruitment button click to toggle drawer menu
    public void OnBenchButtonClicked()
    {
        if (ReserveBenchUI.instance != null)
        {
            ReserveBenchUI.instance.Toggle();
        }
        else if (ReserveBench.instance != null)
        {
            ReserveBench.instance.RecruitToBench();
        }
    }

    // bench open button is managed directly by ReserveBenchUI
    void EnsureBenchHUDButton()
    {
    }

    // ensure passive bonus floating text exists near sp display
    void EnsurePassiveBonusText()
    {
        if (passiveBonusText != null)
        {
            return;
        }

        if (spText != null)
        {
            GameObject bonusObj = new GameObject("PassiveBonusText");
            bonusObj.transform.SetParent(spText.transform.parent, false);
            RectTransform rt = bonusObj.AddComponent<RectTransform>();
            RectTransform spRt = spText.GetComponent<RectTransform>();
            if (spRt != null)
            {
                rt.anchorMin = spRt.anchorMin;
                rt.anchorMax = spRt.anchorMax;
                rt.pivot = spRt.pivot;
                rt.anchoredPosition = spRt.anchoredPosition + new Vector2(0f, -26f);
                rt.sizeDelta = new Vector2(250f, 25f);
            }

            passiveBonusText = bonusObj.AddComponent<Text>();
            passiveBonusText.font = spText.font;
            passiveBonusText.fontSize = 13;
            passiveBonusText.fontStyle = FontStyle.Bold;
            passiveBonusText.color = new Color(0.25f, 0.95f, 0.45f);
            passiveBonusText.alignment = TextAnchor.MiddleLeft;
            passiveBonusText.text = "";
        }
    }

    // bench open button is managed directly by ReserveBenchUI
    public void UpdateBenchButtonState()
    {
    }

    // handle tower placement button click
    public void OnTowerButtonClicked()
    {
        if (GridSelector.instance != null)
        {
            GridSelector.instance.TogglePlacement();
        }
    }

    // handle veteran placement button click
    public void OnVeteranButtonClicked()
    {
        if (GridSelector.instance != null)
        {
            GridSelector.instance.ToggleVeteranPlacement();
        }
    }

    // update veteran button interactable state based on energy pool
    public void UpdateVeteranButtonState()
    {
        if (veteranButton != null)
        {
            if (currentSP >= veteranUnlockSP)
            {
                veteranButton.interactable = true;
            }
            else
            {
                veteranButton.interactable = false;
            }
        }
    }

    // display unit details in inspector panel
    public void ShowUnitInspector(string unitName, string levelText, string statsText)
    {
        if (inspectorPanel != null)
        {
            inspectorPanel.SetActive(true);
        }

        if (unitNameText != null)
        {
            unitNameText.text = unitName;
        }

        if (unitLevelText != null)
        {
            unitLevelText.text = levelText;
        }

        if (unitStatsText != null)
        {
            unitStatsText.text = statsText;
        }
    }

    // hide unit inspector panel
    public void HideUnitInspector()
    {
        if (inspectorPanel != null)
        {
            inspectorPanel.SetActive(false);
        }
    }
}
