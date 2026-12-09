using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// skill tree window ui controller
public class SkillTreeUI : MonoBehaviour
{
    public static SkillTreeUI instance; // static reference to skill tree ui

    public GameObject window; // full screen skill tree window root
    public Text spText; // window SP and tree token balances
    public Button openButton; // button to open skill tree window
    public Button closeButton; // button to close skill tree window
    public bool isOpen = false; // current window open state

    private static readonly Color affordableColour = new Color(0.35f, 1f, 0.45f); // unlockable node glow
    private static readonly Color deniedColour = new Color(1f, 0.35f, 0.3f); // failed unlock flash

    private int lastSP = -1; // used to detect sp changes while the window is open
    private float spPulseTimer = 0f;
    private Color spTextBaseColour = Color.white;
    private Vector3 spTextBaseScale = Vector3.one;
    private bool spTextBaseCached = false;

    private readonly List<Text> nodeLabels = new List<Text>(); // every node label for the pulse animation
    private readonly Dictionary<Text, bool> nodeAffordable = new Dictionary<Text, bool>(); // previous affordability
    private readonly Dictionary<Text, Color> nodeBaseColours = new Dictionary<Text, Color>(); // resting label colour
    private readonly Dictionary<Text, float> nodePulseTimers = new Dictionary<Text, float>();
    private readonly Dictionary<Text, Color> nodePulseColours = new Dictionary<Text, Color>();

    public Button physicalApprenticeButton; // button to unlock physical apprentice
    public Button mechanicApprenticeButton; // button to unlock mechanic apprentice
    public Button magicApprenticeButton; // button to unlock magic apprentice
    public Button imaginaryApprenticeButton; // button to unlock imaginary apprentice

    public Text physicalApprenticeText; // text display for physical apprentice button
    public Text mechanicApprenticeText; // text display for mechanic apprentice button
    public Text magicApprenticeText; // text display for magic apprentice button
    public Text imaginaryApprenticeText; // text display for imaginary apprentice button

    public Button physicalVeteranButton; // button to unlock physical veteran
    public Button mechanicVeteranButton; // button to unlock mechanic veteran
    public Button magicVeteranButton; // button to unlock magic veteran
    public Button imaginaryVeteranButton; // button to unlock imaginary veteran

    public Text physicalVeteranText; // text display for physical veteran button
    public Text mechanicVeteranText; // text display for mechanic veteran button
    public Text magicVeteranText; // text display for magic veteran button
    public Text imaginaryVeteranText; // text display for imaginary veteran button

    // initialise instance on awake
    void Awake()
    {
        instance = this;
    }

    // set up button click listeners on start
    void Start()
    {
        if (openButton != null)
        {
            openButton.onClick.AddListener(Toggle);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Close);
        }

        if (physicalApprenticeButton != null)
        {
            physicalApprenticeButton.onClick.AddListener(UnlockPhysicalApprentice);
        }

        if (mechanicApprenticeButton != null)
        {
            mechanicApprenticeButton.onClick.AddListener(UnlockMechanicApprentice);
        }

        if (magicApprenticeButton != null)
        {
            magicApprenticeButton.onClick.AddListener(UnlockMagicApprentice);
        }

        if (imaginaryApprenticeButton != null)
        {
            imaginaryApprenticeButton.onClick.AddListener(UnlockImaginaryApprentice);
        }

        if (physicalVeteranButton != null)
        {
            physicalVeteranButton.onClick.AddListener(UnlockPhysicalVeteran);
        }

        if (mechanicVeteranButton != null)
        {
            mechanicVeteranButton.onClick.AddListener(UnlockMechanicVeteran);
        }

        if (magicVeteranButton != null)
        {
            magicVeteranButton.onClick.AddListener(UnlockMagicVeteran);
        }

        if (imaginaryVeteranButton != null)
        {
            imaginaryVeteranButton.onClick.AddListener(UnlockImaginaryVeteran);
        }

        if (window != null)
        {
            window.SetActive(false);
        }

        RegisterNode(physicalApprenticeText);
        RegisterNode(mechanicApprenticeText);
        RegisterNode(magicApprenticeText);
        RegisterNode(imaginaryApprenticeText);
        RegisterNode(physicalVeteranText);
        RegisterNode(mechanicVeteranText);
        RegisterNode(magicVeteranText);
        RegisterNode(imaginaryVeteranText);

        if (spText != null)
        {
            spTextBaseColour = spText.color;
            spTextBaseScale = spText.rectTransform.localScale;
            spTextBaseCached = true;
        }
    }

    // remember a node label so it can pulse when its state changes
    void RegisterNode(Text label)
    {
        if (label == null)
        {
            return;
        }

        nodeLabels.Add(label);
        nodeBaseColours[label] = label.color;
        nodeAffordable[label] = false;
    }

    // handle toggle key and refresh open window
    void Update()
    {
        if (PlayerControls.IsDown(ControlAction.SkillTree))
        {
            Toggle();
        }

        if (isOpen)
        {
            RefreshWindow();
            AnimateFeedback();
        }
    }

    // open or close skill tree window
    public void Toggle()
    {
        if (isOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    // open skill tree window and clear placement or selection
    public void Open()
    {
        isOpen = true;

        if (window != null)
        {
            window.SetActive(true);
        }

        if (GridSelector.instance != null)
        {
            GridSelector.instance.CancelPlacement();
            GridSelector.instance.ClearSelection();
        }

        RefreshWindow();
    }

    // close skill tree window
    public void Close()
    {
        isOpen = false;
        spPulseTimer = 0f;

        // drop any node pulses so they dont replay next time the window opens
        foreach (Text label in nodeLabels)
        {
            nodePulseTimers[label] = 0f;
            label.rectTransform.localScale = Vector3.one;
        }

        if (window != null)
        {
            window.SetActive(false);
        }
    }

    // update window display elements and node buttons
    public void RefreshWindow()
    {
        SkillTree skillTree = SkillTree.instance;

        if (skillTree == null)
        {
            return;
        }

        if (spText != null)
        {
            spText.text = "SP: " + skillTree.GetCurrentSP() + "   Tree tokens: " + skillTree.TreeTokens;
        }

        int currentSP = skillTree.GetCurrentSP();

        if (lastSP >= 0 && currentSP != lastSP)
        {
            spPulseTimer = 0.45f;
        }

        lastSP = currentSP;

        UpdateNodeButton(physicalApprenticeButton, physicalApprenticeText, Branch.Physical, 1);
        UpdateNodeButton(mechanicApprenticeButton, mechanicApprenticeText, Branch.Mechanic, 1);
        UpdateNodeButton(magicApprenticeButton, magicApprenticeText, Branch.Magic, 1);
        UpdateNodeButton(imaginaryApprenticeButton, imaginaryApprenticeText, Branch.Imaginary, 1);

        UpdateNodeButton(physicalVeteranButton, physicalVeteranText, Branch.Physical, 2);
        UpdateNodeButton(mechanicVeteranButton, mechanicVeteranText, Branch.Mechanic, 2);
        UpdateNodeButton(magicVeteranButton, magicVeteranText, Branch.Magic, 2);
        UpdateNodeButton(imaginaryVeteranButton, imaginaryVeteranText, Branch.Imaginary, 2);
    }

    // update state and text for a tree node button
    void UpdateNodeButton(Button button, Text label, Branch branch, int level)
    {
        if (button == null || SkillTree.instance == null)
        {
            return;
        }

        SkillTree skillTree = SkillTree.instance;
        bool unlocked = skillTree.IsPathUnlocked(branch, level);
        string reason;
        bool canUnlock = skillTree.CanUnlockPath(branch, level, out reason);

        // small power line under the name so players know what theyre unlocking
        string power = "\n<size=13>" + SkillTree.GetPowerDescription(branch, level) + "</size>";

        if (unlocked)
        {
            button.interactable = false;
            if (label != null)
            {
                label.text = SkillTree.GetTroopName(branch, level) + "\n(UNLOCKED)" + power;
            }
        }
        else
        {
            button.interactable = canUnlock;
            if (label != null)
            {
                label.text = SkillTree.GetTroopName(branch, level) + "\n(" + reason + ")" + power;
            }
        }

        if (label == null)
        {
            return;
        }

        // glow the node the moment it becomes affordable
        bool wasAffordable = false;
        nodeAffordable.TryGetValue(label, out wasAffordable);

        if (!unlocked && canUnlock && !wasAffordable)
        {
            TriggerNodePulse(label, affordableColour);
        }

        nodeAffordable[label] = !unlocked && canUnlock;

        Color baseColour = nodeBaseColours.ContainsKey(label) ? nodeBaseColours[label] : label.color;
        label.color = (!unlocked && canUnlock) ? affordableColour : baseColour;
    }

    // start a short colour and scale pulse on a node label
    void TriggerNodePulse(Text label, Color colour)
    {
        nodePulseTimers[label] = 0.45f;
        nodePulseColours[label] = colour;
    }

    // animate sp and node pulses while the window is open
    void AnimateFeedback()
    {
        float delta = Time.unscaledDeltaTime;

        if (spPulseTimer > 0f)
        {
            spPulseTimer -= delta;
        }

        if (spText != null && spTextBaseCached)
        {
            float strength = Mathf.Clamp01(spPulseTimer / 0.45f);
            spText.rectTransform.localScale = spTextBaseScale * (1f + 0.1f * strength);
            spText.color = Color.Lerp(spTextBaseColour, affordableColour, strength);
        }

        foreach (Text label in nodeLabels)
        {
            if (label == null)
            {
                continue;
            }

            float timer;

            if (!nodePulseTimers.TryGetValue(label, out timer) || timer <= 0f)
            {
                label.rectTransform.localScale = Vector3.one;
                continue;
            }

            timer -= delta;
            nodePulseTimers[label] = timer;

            float strength = Mathf.Clamp01(timer / 0.45f);
            Color baseColour = nodeBaseColours.ContainsKey(label) ? nodeBaseColours[label] : label.color;
            Color pulseColour = nodePulseColours.ContainsKey(label) ? nodePulseColours[label] : affordableColour;

            label.rectTransform.localScale = Vector3.one * (1f + 0.08f * strength);
            label.color = Color.Lerp(baseColour, pulseColour, strength);
        }
    }

    // unlock physical apprentice path
    public void UnlockPhysicalApprentice()
    {
        TryUnlock(Branch.Physical, 1, physicalApprenticeText);
    }

    // unlock mechanic apprentice path
    public void UnlockMechanicApprentice()
    {
        TryUnlock(Branch.Mechanic, 1, mechanicApprenticeText);
    }

    // unlock magic apprentice path
    public void UnlockMagicApprentice()
    {
        TryUnlock(Branch.Magic, 1, magicApprenticeText);
    }

    // unlock imaginary apprentice path
    public void UnlockImaginaryApprentice()
    {
        TryUnlock(Branch.Imaginary, 1, imaginaryApprenticeText);
    }

    // unlock physical veteran path
    public void UnlockPhysicalVeteran()
    {
        TryUnlock(Branch.Physical, 2, physicalVeteranText);
    }

    // unlock mechanic veteran path
    public void UnlockMechanicVeteran()
    {
        TryUnlock(Branch.Mechanic, 2, mechanicVeteranText);
    }

    // unlock magic veteran path
    public void UnlockMagicVeteran()
    {
        TryUnlock(Branch.Magic, 2, magicVeteranText);
    }

    // unlock imaginary veteran path
    public void UnlockImaginaryVeteran()
    {
        TryUnlock(Branch.Imaginary, 2, imaginaryVeteranText);
    }

    // attempt path unlock and refresh the window then flash the label green or red
    void TryUnlock(Branch branch, int level, Text label)
    {
        if (SkillTree.instance == null)
        {
            return;
        }

        bool unlocked = SkillTree.instance.TryUnlockPath(branch, level);

        if (label != null)
        {
            TriggerNodePulse(label, unlocked ? affordableColour : deniedColour);
        }

        RefreshWindow();
    }
}
