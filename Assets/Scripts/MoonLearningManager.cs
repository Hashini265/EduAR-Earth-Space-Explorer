using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoonLearningManager : MonoBehaviour
{
    [Header("Moon Learning UI")]
    public TextMeshProUGUI learningTitle;
    public TextMeshProUGUI learningContent;
    public TextMeshProUGUI learningCodeText;

    [Header("Navigation Buttons")]
    public Button nextButton;
    public Button previousButton;

    private int currentStep = 0;

    private string[] contents =
    {
        "STEP 1: INTRODUCTION TO THE MOON\n\n" +
        "The Moon is Earth's natural satellite.\n\n" +
        "It revolves around Earth.\n\n" +
        "The Moon does not produce its own light. It reflects sunlight.",

        "STEP 2: THE MOON'S SURFACE\n\n" +
        "The Moon has a rocky and dusty surface.\n\n" +
        "Its surface contains many craters formed by impacts.\n\n" +
        "It also has mountains and large flat plains.",

        "STEP 3: THE MOON'S MOVEMENT\n\n" +
        "The Moon revolves around Earth.\n\n" +
        "It takes approximately 27.3 days to complete one orbit around Earth.\n\n" +
        "It also rotates on its own axis.",

        "STEP 4: PHASES OF THE MOON\n\n" +
        "The Moon appears to change shape during the month.\n\n" +
        "These changes are called lunar phases.\n\n" +
        "They occur because we see different portions of the Moon's sunlit side."
    };

    private string[] code =
    {
        "THE MOON\n\nNatural Satellite of Earth\n\nReflects sunlight.",

        "MOON SURFACE\n\nRocky Surface\nImpact Craters\nMountains and Plains",

        "MOON MOVEMENT\n\nRevolves around Earth\nOne orbit = approximately 27.3 days",

        "LUNAR PHASES\n\nNew Moon\nFirst Quarter\nFull Moon\nLast Quarter"
    };

    void Start()
    {
        currentStep = 0;

        if (nextButton != null)
            nextButton.onClick.AddListener(NextStep);

        if (previousButton != null)
            previousButton.onClick.AddListener(PreviousStep);

        ShowStep();
    }

    public void OpenMoonLearning()
    {
        currentStep = 0;
        ShowStep();
    }

    public void CloseMoonLearning()
    {
        // Moon model visibility is controlled by UIManager.
    }

    public void NextStep()
    {
        if (currentStep < contents.Length - 1)
        {
            currentStep++;
            ShowStep();
        }
    }

    public void PreviousStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            ShowStep();
        }
    }

    void ShowStep()
    {
        if (learningTitle != null)
            learningTitle.text = "MOON EXPLORER";

        if (learningContent != null)
            learningContent.text = contents[currentStep];

        if (learningCodeText != null)
            learningCodeText.text = code[currentStep];

        if (previousButton != null)
            previousButton.interactable = currentStep > 0;

        if (nextButton != null)
            nextButton.interactable = currentStep < contents.Length - 1;
    }
}