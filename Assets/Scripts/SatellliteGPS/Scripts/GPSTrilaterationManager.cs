using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GPSTrilaterationManager : MonoBehaviour
{
    public TMP_Text explanationText;

    public Button previousButton;
    public Button nextButton;

    public MeshRenderer satellite1Highlight;
    public MeshRenderer satellite2Highlight;
    public MeshRenderer satellite3Highlight;

    public MeshRenderer receiverHighlight;

    private int currentStep = 0;

    private string[] steps =
    {
        "GPS uses distance measurements from multiple satellites to estimate the receiver's location.\n\nPress Next to begin.",

        "STEP 1: FIRST SATELLITE\n\nThe first satellite sends a signal to the GPS receiver. The receiver estimates the distance using signal travel time.",

        "STEP 2: SECOND SATELLITE\n\nThe second satellite provides another distance measurement. Combining the first and second measurements helps narrow down the receiver's possible location.",

        "STEP 3: THIRD SATELLITE\n\nThe third satellite provides an additional measurement. Combining all three measurements helps narrow down the possible position.",

        "STEP 4: LOCATION IDENTIFIED\n\nMultiple satellite measurements help determine the receiver's position. Real GPS normally uses at least four satellites to calculate a 3D position and correct clock error."
    };

    void Start()
    {
        UpdateStep();
    }

    public void NextStep()
    {
        if (currentStep < steps.Length - 1)
        {
            currentStep++;
            UpdateStep();
        }
    }

    public void PreviousStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            UpdateStep();
        }
    }

    void UpdateStep()
    {
        explanationText.text = steps[currentStep];

        // Satellite highlights accumulate with each step.
        satellite1Highlight.enabled = currentStep >= 1;
        satellite2Highlight.enabled = currentStep >= 2;
        satellite3Highlight.enabled = currentStep >= 3;

        // Highlight the receiver at the final step.
        receiverHighlight.enabled = currentStep == 4;

        previousButton.interactable = currentStep > 0;
        nextButton.interactable = currentStep < steps.Length - 1;
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }
}