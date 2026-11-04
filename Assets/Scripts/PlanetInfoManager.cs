using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class PlanetInfoManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject infoPanel;
    public TextMeshProUGUI planetNameText;
    public TextMeshProUGUI planetFactText;

    [Header("Camera Reference")]
    public Camera arCamera;

    void Start()
    {
        infoPanel.SetActive(false);
    }

    void Update()
    {
        // Detect mouse clicks in the Unity Editor
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            SelectPlanet(Input.mousePosition);
        }

        // Detect screen touches on Android
        if (Input.touchCount > 0 &&
            Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(
                    Input.GetTouch(0).fingerId))
            {
                return;
            }

            SelectPlanet(Input.GetTouch(0).position);
        }
    }

    void SelectPlanet(Vector2 screenPosition)
    {
        if (arCamera == null)
        {
            Debug.LogError("AR Camera is not assigned!");
            return;
        }

        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Debug.Log("Clicked object: " + hit.collider.gameObject.name);

            PlanetInfo info = hit.collider.GetComponentInParent<PlanetInfo>();

            if (info != null)
            {
                Debug.Log("Planet selected: " + info.planetName);

                planetNameText.text = info.planetName;
                planetFactText.text = info.planetFact;

                infoPanel.SetActive(true);
            }
            else
            {
                Debug.Log("No PlanetInfo component found on clicked object.");
            }
        }
        else
        {
            Debug.Log("Raycast did not hit any object.");
        }
    }

    public void CloseInfoPanel()
    {
        infoPanel.SetActive(false);
    }
}