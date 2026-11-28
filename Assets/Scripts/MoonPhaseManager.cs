using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoonPhasesManager : MonoBehaviour
{
    [Header("Moon Phase Display")]
    public Image phaseImage;
    public Sprite[] phaseSprites;

    [Header("Phase Information")]
    public TextMeshProUGUI phaseTitle;
    public TextMeshProUGUI phaseDescription;

    [Header("Navigation Buttons")]
    public Button nextButton;
    public Button previousButton;

    private int currentPhase = 0;

    private string[] phaseNames =
    {
        "New Moon",
        "Waxing Crescent",
        "First Quarter",
        "Waxing Gibbous",
        "Full Moon",
        "Waning Gibbous",
        "Last Quarter",
        "Waning Crescent"
    };

    private string[] phaseDescriptions =
    {
        "The Moon is between Earth and the Sun. Its illuminated side faces away from Earth, so we see very little of it.",
        "A small part of the Moon's visible surface is illuminated. The bright portion gradually increases.",
        "We see half of the Moon's visible surface illuminated. This is the First Quarter phase.",
        "More than half of the Moon's visible surface is illuminated. The bright portion continues to increase.",
        "We can see almost the entire illuminated side of the Moon. This is the Full Moon phase.",
        "More than half of the Moon is illuminated, but the bright portion is gradually decreasing.",
        "We see half of the Moon's visible surface illuminated again. This is the Last Quarter phase.",
        "Only a small part of the Moon's visible surface is illuminated. The bright portion continues to decrease."
    };

    void Start()
    {
        if (nextButton != null)
            nextButton.onClick.AddListener(NextPhase);

        if (previousButton != null)
            previousButton.onClick.AddListener(PreviousPhase);

        ShowPhase();
    }

    public void NextPhase()
    {
        if (currentPhase < phaseNames.Length - 1)
        {
            currentPhase++;
            ShowPhase();
        }
    }

    public void PreviousPhase()
    {
        if (currentPhase > 0)
        {
            currentPhase--;
            ShowPhase();
        }
    }

    void ShowPhase()
    {
        if (phaseImage != null &&
            phaseSprites != null &&
            phaseSprites.Length > currentPhase &&
            phaseSprites[currentPhase] != null)
        {
            phaseImage.sprite = phaseSprites[currentPhase];
        }

        if (phaseTitle != null)
            phaseTitle.text = phaseNames[currentPhase];

        if (phaseDescription != null)
            phaseDescription.text = phaseDescriptions[currentPhase];

        if (previousButton != null)
            previousButton.interactable = currentPhase > 0;

        if (nextButton != null)
            nextButton.interactable = currentPhase < phaseNames.Length - 1;
    }
}