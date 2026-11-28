using UnityEngine;
using TMPro;

public class EarthLayerInfoManager : MonoBehaviour
{
    [Header("References")]
    public EarthCutawayBuilder earthBuilder;
    public GameObject infoPanel;

    [Header("Text References")]
    public TMP_Text layerTitle;
    public TMP_Text layerDescription;

    public void ShowCrustInfo()
    {
        earthBuilder.ShowCrust();

        DisplayInformation(
            "Crust",
            "The crust is Earth's thin, outermost solid layer. It is made of solid rocks and forms the continents and ocean floors."
        );
    }

    public void ShowMantleInfo()
    {
        earthBuilder.ShowMantle();

        DisplayInformation(
            "Mantle",
            "The mantle is the thickest layer of Earth. It consists of hot rock that moves slowly over long periods."
        );
    }

    public void ShowOuterCoreInfo()
    {
        earthBuilder.ShowOuterCore();

        DisplayInformation(
            "Outer Core",
            "The outer core is a layer of liquid iron and nickel. Its movement helps generate Earth's magnetic field."
        );
    }

    public void ShowInnerCoreInfo()
    {
        earthBuilder.ShowInnerCore();

        DisplayInformation(
            "Inner Core",
            "The inner core is Earth's innermost layer. It is mainly made of solid iron and nickel."
        );
    }

    public void ShowAllInfo()
    {
        earthBuilder.ShowAllLayers();

        DisplayInformation(
            "Earth's Internal Structure",
            "Earth consists of four main layers: the crust, mantle, outer core, and inner core."
        );
    }

    private void DisplayInformation(string title, string description)
    {
        layerTitle.text = title;
        layerDescription.text = description;

        infoPanel.SetActive(true);
    }

    public void CloseInfoPanel()
    {
        infoPanel.SetActive(false);
    }
}