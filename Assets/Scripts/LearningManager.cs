using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LearningManager : MonoBehaviour
{
    [Header("Learning UI")]
    public GameObject learningPanel;
    public TextMeshProUGUI learningTitle;
    public TextMeshProUGUI learningContent;
    public TextMeshProUGUI learningCodeText;

    [Header("Navigation Buttons")]
    public Button nextButton;
    public Button previousButton;

    [Header("3D Earth Model")]
    public GameObject learningEarth;

    private int currentStep = 0;

    private string[] contents =
    {
        "STEP 1: UNDERSTANDING EARTH'S ROTATION\n\n" +
        "Earth rotates around an imaginary line called its axis.\n\n" +
        "One complete rotation takes approximately 24 hours.\n\n" +
        "This rotation causes day and night.",

        "STEP 2: DIRECTION OF ROTATION\n\n" +
        "Earth rotates from west to east.\n\n" +
        "This makes the Sun appear to rise in the east and set in the west.",

        "STEP 3: DAY AND NIGHT\n\n" +
        "The side of Earth facing the Sun experiences daytime.\n\n" +
        "The opposite side experiences nighttime.",

        "STEP 4: SEE EARTH ROTATING\n\n" +
        "Observe the 3D Earth model rotating around its axis.\n\n" +
        "This animation demonstrates Earth's rotation."
    };

    private string[] code =
    {
        "Earth rotates around its axis.\n\n" +
        "One complete rotation = 24 hours.",

        "Rotation Direction:\n\n" +
        "West  ->  East",

        "Day and Night:\n\n" +
        "Facing the Sun = Day\n" +
        "Away from the Sun = Night",

        "Earth Rotation Animation:\n\n" +
        "transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);"
    };

    void Start()
    {
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextStep);
        }

        if (previousButton != null)
        {
            previousButton.onClick.AddListener(PreviousStep);
        }

        ShowStep();
    }

    void ShowStep()
    {
        if (learningTitle != null)
        {
            learningTitle.text = "EARTH ROTATION";
        }

        if (learningContent != null)
        {
            learningContent.text = contents[currentStep];
        }

        if (learningCodeText != null)
        {
            learningCodeText.text = code[currentStep];
        }

        if (previousButton != null)
        {
            previousButton.interactable = currentStep > 0;
        }

        if (nextButton != null)
        {
            nextButton.interactable = currentStep < contents.Length - 1;
        }

        // Show Earth only at Step 4
        if (learningEarth != null)
        {
            learningEarth.SetActive(currentStep == 3);

            EarthRotation rotation =
                learningEarth.GetComponentInChildren<EarthRotation>(true);

            if (rotation != null)
            {
                rotation.enabled = currentStep == 3;
            }
        }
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

    // Stop Earth animation when leaving the learning module
    public void StopLearningAnimation()
    {
        if (learningEarth != null)
        {
            EarthRotation rotation =
                learningEarth.GetComponentInChildren<EarthRotation>(true);

            if (rotation != null)
            {
                rotation.enabled = false;
            }

            learningEarth.SetActive(false);
        }
    }
}