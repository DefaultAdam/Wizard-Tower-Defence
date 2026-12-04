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

    private static string GetPrefsKey(ControlAction action)
    {
        return PrefsPrefix + action.ToString().ToLowerInvariant();
    }
}
