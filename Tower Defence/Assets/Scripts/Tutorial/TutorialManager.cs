using UnityEngine;

// controls step-by-step tutorial flow
public class TutorialManager : MonoBehaviour
{
    public TutorialUI tutorialUI;

    private int currentTutorialStep = 0;

    void Start()
    {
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
    }
}
