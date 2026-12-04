using System;
using System.Collections.Generic;
using UnityEngine;

// every keyboard action the player can rebind from the settings menu
public enum ControlAction
{
    Pause,
    ToggleSpeed,
    ReturnToMenu,
    SkillTree,
    QuickRecruit,
    BenchTower,
    CutsceneNext
}

// central keyboard binding registry shared by the menu and the game scene
public static class PlayerControls
{
    public const float HoldToReturnSeconds = 1f; // how long the return key must be held

    private const string PrefsPrefix = "controls.";

    // fixed order for the settings rows and reset loop
    public static readonly ControlAction[] AllActions =
    {
        ControlAction.Pause,
        ControlAction.ToggleSpeed,
        ControlAction.ReturnToMenu,
        ControlAction.SkillTree,
        ControlAction.QuickRecruit,
        ControlAction.BenchTower,
        ControlAction.CutsceneNext
    };

    public static readonly KeyCode[] AllKeyCodes = (KeyCode[])Enum.GetValues(typeof(KeyCode));

    private static readonly Dictionary<ControlAction, KeyCode> defaultBindings =
        new Dictionary<ControlAction, KeyCode>
        {
            { ControlAction.Pause, KeyCode.Escape },
            { ControlAction.ToggleSpeed, KeyCode.F },
            { ControlAction.ReturnToMenu, KeyCode.R },
            { ControlAction.SkillTree, KeyCode.Tab },
            { ControlAction.QuickRecruit, KeyCode.B },
            { ControlAction.BenchTower, KeyCode.X },
            { ControlAction.CutsceneNext, KeyCode.Space }
        };

    private static readonly Dictionary<ControlAction, KeyCode> bindings =
        new Dictionary<ControlAction, KeyCode>();

    private static bool isLoaded;

    // load saved bindings once and fall back to defaults for missing or invalid keys
    public static void EnsureLoaded()
    {
        if (isLoaded)
        {
            return;
        }

        isLoaded = true;

        foreach (ControlAction action in AllActions)
        {
            int storedValue = PlayerPrefs.GetInt(GetPrefsKey(action), (int)defaultBindings[action]);
            KeyCode storedKey = (KeyCode)storedValue;

            if (!IsBindableKey(storedKey))
            {
                storedKey = defaultBindings[action];
            }

            bindings[action] = storedKey;
        }
    }

    public static KeyCode GetKey(ControlAction action)
    {
        EnsureLoaded();
        return bindings[action];
    }

    public static bool IsDown(ControlAction action)
    {
        return Input.GetKeyDown(GetKey(action));
    }

    public static bool IsHeld(ControlAction action)
    {
        return Input.GetKey(GetKey(action));
    }

    // assign a key after checking that it is usable and not already taken
    public static bool TrySetKey(ControlAction action, KeyCode key, out string error)
    {
        EnsureLoaded();
        error = "";

        if (!IsBindableKey(key))
        {
            error = "That key cannot be bound.";
            return false;
        }

        foreach (KeyValuePair<ControlAction, KeyCode> pair in bindings)
        {
            if (pair.Key != action && pair.Value == key)
            {
                error = "Already used by " + GetActionLabel(pair.Key) + ".";
                return false;
            }
        }

        bindings[action] = key;
        PlayerPrefs.SetInt(GetPrefsKey(action), (int)key);
        PlayerPrefs.Save();
        return true;
    }

    // restore every binding to its default key and save immediately
    public static void ResetToDefaults()
    {
        EnsureLoaded();

        foreach (ControlAction action in AllActions)
        {
            bindings[action] = defaultBindings[action];
            PlayerPrefs.SetInt(GetPrefsKey(action), (int)defaultBindings[action]);
        }

        PlayerPrefs.Save();
    }

    public static bool IsBindableKey(KeyCode key)
    {
        if (key == KeyCode.None)
        {
            return false;
        }

        // mouse buttons stay fixed to selection and cancellation
        if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6)
        {
            return false;
        }

        return true;
    }

    public static string GetKeyLabel(ControlAction action)
    {
        return GetKeyLabel(GetKey(action));
    }

    public static string GetKeyLabel(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.Escape:
                return "Esc";
            case KeyCode.Return:
                return "Enter";
            case KeyCode.KeypadEnter:
                return "Num Enter";
            case KeyCode.LeftControl:
                return "Left Ctrl";
            case KeyCode.RightControl:
                return "Right Ctrl";
            case KeyCode.LeftShift:
                return "Left Shift";
            case KeyCode.RightShift:
                return "Right Shift";
            case KeyCode.LeftAlt:
                return "Left Alt";
            case KeyCode.RightAlt:
                return "Right Alt";
            case KeyCode.UpArrow:
                return "Up Arrow";
            case KeyCode.DownArrow:
                return "Down Arrow";
            case KeyCode.LeftArrow:
                return "Left Arrow";
            case KeyCode.RightArrow:
                return "Right Arrow";
            case KeyCode.PageUp:
                return "Page Up";
            case KeyCode.PageDown:
                return "Page Down";
            case KeyCode.Mouse0:
                return "Left Click";
            case KeyCode.Mouse1:
                return "Right Click";
        }

        string label = key.ToString();

        if (label.StartsWith("Alpha", StringComparison.Ordinal) && label.Length == 6)
        {
            return label.Substring(5);
        }

        if (label.StartsWith("Keypad", StringComparison.Ordinal) && label.Length > 6)
        {
            return "Num " + label.Substring(6);
        }

        return label;
    }

    public static string GetActionLabel(ControlAction action)
    {
        switch (action)
        {
            case ControlAction.Pause:
                return "Pause / Resume";
            case ControlAction.ToggleSpeed:
                return "Toggle Speed";
            case ControlAction.ReturnToMenu:
                return "Return to Menu (hold)";
            case ControlAction.SkillTree:
                return "Skill Tree";
            case ControlAction.QuickRecruit:
                return "Quick Recruit";
            case ControlAction.BenchTower:
                return "Bench Tower";
            case ControlAction.CutsceneNext:
                return "Next Cutscene Slide";
        }

        return action.ToString();
    }

    private static string GetPrefsKey(ControlAction action)
    {
        return PrefsPrefix + action.ToString().ToLowerInvariant();
    }
}
