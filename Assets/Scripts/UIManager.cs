using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Main Panels")]
    public GameObject homePanel;
    public GameObject solarSystemPanel;
    public GameObject learningPanel;
    public GameObject earthLayerPanel;
    public GameObject quizPanel;
    public GameObject moonPhasesPanel;

    [Header("Other Panels")]
    public GameObject earthInfoPanel;
    public GameObject earthStructureModel;

    [Header("Solar System Home Button")]
    public GameObject solarSystemHomeButton;

    [Header("Learning Manager")]
    public LearningManager learningManager;

    [Header("Moon Phases Module")]
    public GameObject moonPhasesModuleObjects;

    [Header("Satellite GPS Module")]
    public GameObject satelliteGPSModuleObjects;
    public GameObject satelliteInfoPanel;


    void Start()
    {
        OpenHome();
    }


    public void OpenHome()
    {
        CloseAllPanels();

        if (homePanel != null)
            homePanel.SetActive(true);
    }


    public void OpenSolarSystem()
    {
        CloseAllPanels();

        if (solarSystemPanel != null)
            solarSystemPanel.SetActive(true);

        if (solarSystemHomeButton != null)
            solarSystemHomeButton.SetActive(true);
    }


    public void OpenLearning()
    {
        CloseAllPanels();

        if (learningPanel != null)
            learningPanel.SetActive(true);
    }


    public void OpenEarthLayers()
    {
        CloseAllPanels();

        if (earthLayerPanel != null)
            earthLayerPanel.SetActive(true);

        if (earthStructureModel != null)
        {
            earthStructureModel.SetActive(true);

            Debug.Log("Earth Structure Model Activated: " +
                      earthStructureModel.activeSelf);
        }
        else
        {
            Debug.LogError("Earth Structure Model reference is missing!");
        }
    }


    public void OpenQuiz()
    {
        CloseAllPanels();

        if (quizPanel != null)
            quizPanel.SetActive(true);
    }


    public void OpenMoonPhases()
    {
        CloseAllPanels();

        if (moonPhasesModuleObjects != null)
            moonPhasesModuleObjects.SetActive(true);

        if (moonPhasesPanel != null)
            moonPhasesPanel.SetActive(true);
    }


    public void OpenSatelliteGPS()
    {
        CloseAllPanels();

        if (satelliteGPSModuleObjects != null)
            satelliteGPSModuleObjects.SetActive(true);

        if (satelliteInfoPanel != null)
            satelliteInfoPanel.SetActive(true);
    }


    public void CloseAllPanels()
    {
        if (learningManager != null)
            learningManager.StopLearningAnimation();

        SetPanelInactive(homePanel);
        SetPanelInactive(solarSystemPanel);
        SetPanelInactive(learningPanel);
        SetPanelInactive(earthLayerPanel);
        SetPanelInactive(quizPanel);
        SetPanelInactive(moonPhasesPanel);
        SetPanelInactive(satelliteInfoPanel);

        SetPanelInactive(earthInfoPanel);
        SetPanelInactive(earthStructureModel);

        SetPanelInactive(solarSystemHomeButton);
        SetPanelInactive(moonPhasesModuleObjects);
        SetPanelInactive(satelliteGPSModuleObjects);
    }


    void SetPanelInactive(GameObject panel)
    {
        if (panel != null)
            panel.SetActive(false);
    }


    public void ExitApplication()
    {
        Application.Quit();
    }
}