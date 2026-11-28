using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using TMPro;

public class ARObjectPlacement : MonoBehaviour
{
    [Header("AR Object")]
    public GameObject earthPrefab;

    [Header("Information Panel")]
    public GameObject earthInfoPanel;
    public TextMeshProUGUI earthInfoText;

    private ARRaycastManager raycastManager;
    private GameObject placedEarth;

    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    void Start()
    {
        raycastManager = GetComponent<ARRaycastManager>();

        if (earthInfoPanel != null)
            earthInfoPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.touchCount == 0 ||
            Input.GetTouch(0).phase != TouchPhase.Began)
            return;

        Vector2 touchPosition = Input.GetTouch(0).position;

        Ray ray = Camera.main.ScreenPointToRay(touchPosition);

        if (Physics.Raycast(ray, out RaycastHit objectHit))
        {
            // Mars information
            MarsInfo marsInfo =
                objectHit.collider.GetComponentInParent<MarsInfo>();

            // Jupiter information
            JupiterInfo jupiterInfo =
                objectHit.collider.GetComponentInParent<JupiterInfo>();

            // Saturn information
            SaturnInfo saturnInfo =
                objectHit.collider.GetComponentInParent<SaturnInfo>();

            if (marsInfo != null)
            {
                ShowPlanetInformation(marsInfo.GetInfo());
                return;
            }

            if (jupiterInfo != null)
            {
                ShowPlanetInformation(jupiterInfo.GetInfo());
                return;
            }

            if (saturnInfo != null)
            {
                ShowPlanetInformation(saturnInfo.GetInfo());
                return;
            }
        }

        // AR plane detection and Earth placement
        if (raycastManager != null &&
            raycastManager.Raycast(
                touchPosition,
                hits,
                TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (placedEarth == null)
            {
                placedEarth = Instantiate(
                    earthPrefab,
                    hitPose.position,
                    hitPose.rotation
                );
            }
            else
            {
                placedEarth.transform.position = hitPose.position;
                placedEarth.transform.rotation = hitPose.rotation;
            }

            if (earthInfoPanel != null)
                earthInfoPanel.SetActive(false);
        }
    }

    private void ShowPlanetInformation(string information)
    {
        if (earthInfoText != null)
            earthInfoText.text = information;

        if (earthInfoPanel != null)
            earthInfoPanel.SetActive(true);
    }
}