using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// persistent reserve bench dock controller and visual interface at centre bottom of screen
public class ReserveBenchUI : MonoBehaviour
{
    public static ReserveBenchUI instance; // static reference to reserve bench ui

    public GameObject menuPanel; // bottom dock panel
    public RectTransform panelRect; // rect transform for bottom dock
    public Text headerText; // text display for dock title and passive sp bonus
    public bool isOpen = true; // persistent dock is always open

    public Image[] slotCardImages = new Image[5]; // background card image for each slot
    public Text[] slotTitleTexts = new Text[5]; // unit name text for each slot
    public Text[] slotLevelBadges = new Text[5]; // unit level badge text for each slot
    public Button[] slotButtons = new Button[5]; // action button for each slot
    public Text[] slotButtonTexts = new Text[5]; // label text on action buttons

    public bool isSelectingFusion = false; // true while player is selecting units for fusion
    public List<int> fusionSlots = new List<int>(); // slot indices selected for fusion
    public string fusionMessage = ""; // message displayed in header during fusion

    // initialise instance on awake
    void Awake()
    {
        instance = this;
        isOpen = true;
    }

    // set up slot listeners on start
    void Start()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(true);
        }

        // wire button click listeners and attach drag handlers
        for (int i = 0; i < 5; i++)
        {
            if (slotButtons[i] != null)
            {
                int index = i; // local copy for click callback
                slotButtons[i].onClick.RemoveAllListeners();
                slotButtons[i].onClick.AddListener(() => OnSlotActionButtonClicked(index));

                // attach drag handler if not already present
                Transform slotTrans = slotButtons[i].transform.parent;
                if (slotTrans != null)
                {
                    ReserveBenchSlotDragHandler dragHandler = slotTrans.GetComponent<ReserveBenchSlotDragHandler>();
                    if (dragHandler == null)
                    {
                        dragHandler = slotTrans.gameObject.AddComponent<ReserveBenchSlotDragHandler>();
                    }
                    dragHandler.slotIndex = index;
                    dragHandler.benchUI = this;
                }
            }
        }

        Refresh();
    }

    // check keyboard input each frame
    void Update()
    {
        if (PlayerControls.IsDown(ControlAction.QuickRecruit))
        {
            // bound recruit hotkey fills the first empty slot if affordable
            if (ReserveBench.instance != null && ReserveBench.instance.CanRecruitToBench())
            {
                ReserveBench.instance.RecruitToBench();
            }
        }
        else if (PlayerControls.IsDown(ControlAction.Pause) && isSelectingFusion)
        {
            CancelFusionSelection();
        }

        Refresh();
    }

    // legacy toggle method for button hotkeys
    public void Toggle()
    {
        if (ReserveBench.instance != null && ReserveBench.instance.CanRecruitToBench())
        {
            ReserveBench.instance.RecruitToBench();
        }
    }

    // open dock interface
    public void Open()
    {
        isOpen = true;
        if (menuPanel != null)
        {
            menuPanel.SetActive(true);
        }
        Refresh();
    }

    // close dock or cancel active selection
    public void Close()
    {
        CancelFusionSelection();
    }

    // enter fusion selection mode and auto select first valid trio
    public void StartFusionSelection()
    {
        if (ReserveBench.instance == null)
        {
            return;
        }

        if (!isSelectingFusion)
        {
            isSelectingFusion = true;
            fusionSlots.Clear();

            // auto select first matching trio of level 3 bench slots if available
            List<int> matching;
            if (ReserveBench.instance.GetFusibleSlotIndices(out matching) && matching.Count >= 3)
            {
                fusionSlots.AddRange(matching);
                fusionMessage = "3 matching units selected! Click Fuse again to combine.";
            }
            else
            {
                fusionMessage = "Choose 3 matching Level 3 units.";
            }
        }
        else if (fusionSlots.Count != 3)
        {
            fusionMessage = "Select three units before confirming fusion.";
        }
        else
        {
            ConfirmFusion();
        }

        Refresh();
    }

    // confirm fusion of selected units
    public void ConfirmFusion()
    {
        if (ReserveBench.instance == null || fusionSlots.Count != 3)
        {
            return;
        }

        string reason;
        if (ReserveBench.instance.TryFuseSlots(fusionSlots[0], fusionSlots[1], fusionSlots[2], out reason))
        {
            fusionSlots.Clear();
            isSelectingFusion = false;
            fusionMessage = "Fusion complete.";
        }
        else
        {
            fusionMessage = reason;
        }

        Refresh();
    }

    // cancel fusion selection and return to standard dock mode
    public void CancelFusionSelection()
    {
        fusionSlots.Clear();
        fusionMessage = "";
        isSelectingFusion = false;
        Refresh();
    }

    // refresh slot visuals and header texts
    public void Refresh()
    {
        if (menuPanel == null)
        {
            return;
        }

        int benched = 0;
        int maxBench = 5;
        int totalPassive = 0;
        float passiveRate = 0f;

        if (ReserveBench.instance != null)
        {
            benched = ReserveBench.instance.benchedUnits;
            maxBench = ReserveBench.instance.maxBenchUnits;
            totalPassive = ReserveBench.instance.totalPassiveSPEarned;
            passiveRate = ReserveBench.instance.GetPassiveSPPerSecond();
        }

        // update header title and passive bonus text
        if (headerText != null)
        {
            if (fusionMessage != "")
            {
                headerText.text = fusionMessage;
            }
            else
            {
                headerText.text = "RESERVE BENCH (" + benched + "/" + maxBench + ")  •  +"
                    + passiveRate.ToString("0.0") + " SP/s  •  +" + totalPassive + " SP total";
            }
        }

        // update each of the five slots
        for (int i = 0; i < 5; i++)
        {
            if (slotButtons[i] == null)
            {
                continue;
            }

            bool isOccupied = false;
            bool canAfford = false;

            if (ReserveBench.instance != null)
            {
                isOccupied = ReserveBench.instance.IsSlotOccupied(i);
                canAfford = ReserveBench.instance.CanRecruitToSlot(i);
            }

            Image cardImg = slotCardImages[i];
            Text levelBadge = slotLevelBadges[i];

            if (isOccupied)
            {
                BenchUnit unit = ReserveBench.instance.slots[i];
                Color branchColour = Color.white;
                if (SkillTree.instance != null)
                {
                    branchColour = SkillTree.instance.GetBranchColour(unit.branch);
                }

                if (slotTitleTexts[i] != null)
                {
                    slotTitleTexts[i].text = unit.GetTroopName();
                    slotTitleTexts[i].color = branchColour;
                }

                if (levelBadge != null)
                {
                    levelBadge.gameObject.SetActive(true);
                    string tierName = unit.isSuper ? "SUPER UNIT" : (unit.level == 0 ? "LEVEL 0 RECRUIT" : SkillTree.GetLevelName(unit.level).ToUpper());
                    levelBadge.text = tierName;
                    levelBadge.color = unit.isSuper ? Color.yellow : new Color(0.85f, 0.95f, 1f, 0.9f);
                }

                slotButtons[i].interactable = true;
                if (slotButtonTexts[i] != null)
                {
                    if (isSelectingFusion)
                    {
                        slotButtonTexts[i].text = fusionSlots.Contains(i) ? "DESELECT" : "SELECT";
                        slotButtonTexts[i].color = fusionSlots.Contains(i) ? Color.yellow : Color.white;
                    }
                    else
                    {
                        slotButtonTexts[i].text = "DEPLOY";
                        slotButtonTexts[i].color = Color.white;
                    }
                }

                if (cardImg != null)
                {
                    if (fusionSlots.Contains(i))
                    {
                        cardImg.color = new Color(0.8f, 0.65f, 0.1f, 1f);
                    }
                    else if (unit.isSuper)
                    {
                        cardImg.color = new Color(0.28f, 0.22f, 0.08f, 0.95f);
                    }
                    else
                    {
                        cardImg.color = new Color(0.14f, 0.2f, 0.3f, 0.95f);
                    }
                }
            }
            else
            {
                if (slotTitleTexts[i] != null)
                {
                    slotTitleTexts[i].text = "EMPTY SLOT";
                    slotTitleTexts[i].color = new Color(0.55f, 0.58f, 0.65f, 0.8f);
                }

                if (levelBadge != null)
                {
                    levelBadge.gameObject.SetActive(true);
                    levelBadge.text = "Ready to Recruit";
                    levelBadge.color = new Color(0.5f, 0.55f, 0.65f, 0.7f);
                }

                slotButtons[i].interactable = canAfford && !isSelectingFusion;
                if (slotButtonTexts[i] != null)
                {
                    slotButtonTexts[i].text = "+ RECRUIT (20)";
                    slotButtonTexts[i].color = canAfford ? Color.green : new Color(0.6f, 0.6f, 0.6f, 0.6f);
                }

                if (cardImg != null)
                {
                    cardImg.color = new Color(0.08f, 0.1f, 0.15f, 0.75f);
                }
            }
        }
    }

    // handle slot button click for recruit or deploy
    public void OnSlotActionButtonClicked(int slotIndex)
    {
        if (ReserveBench.instance == null)
        {
            return;
        }

        fusionMessage = "";
        if (isSelectingFusion)
        {
            if (!ReserveBench.instance.IsSlotOccupied(slotIndex))
            {
                fusionMessage = "Choose an occupied slot.";
                Refresh();
                return;
            }

            BenchUnit unit = ReserveBench.instance.slots[slotIndex];
            if (fusionSlots.Contains(slotIndex))
            {
                fusionSlots.Remove(slotIndex);
            }
            else if (fusionSlots.Count >= 3)
            {
                fusionMessage = "Too many selected units";
            }
            else if (unit.level != 3)
            {
                fusionMessage = "Can only select level 3 units for fusion.";
            }
            else if (unit.isSuper)
            {
                fusionMessage = "Super units cannot fuse again.";
            }
            else if (unit.branch == Branch.None)
            {
                fusionMessage = "Choose a unit with a branch.";
            }
            else if (fusionSlots.Count > 0 && unit.branch != ReserveBench.instance.slots[fusionSlots[0]].branch)
            {
                fusionMessage = "Choose units from same branch.";
            }
            else
            {
                fusionSlots.Add(slotIndex);
            }
            Refresh();
            return;
        }

        if (ReserveBench.instance.IsSlotOccupied(slotIndex))
        {
            // click to deploy fallback
            if (GridSelector.instance != null)
            {
                GridSelector.instance.StartBenchDeployment(slotIndex);
            }
        }
        else
        {
            ReserveBench.instance.RecruitToSlot(slotIndex);
        }

        Refresh();
    }
}
