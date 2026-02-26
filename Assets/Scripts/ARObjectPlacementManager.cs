using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ARObjectPlacementManager : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;
    
    [Header("Prefabs")]
    [SerializeField] private GameObject objectToPlace;
    
    [Header("Placement Indicator")]
    [SerializeField] private GameObject placementIndicator;
    
    [Header("UI Hints")]
    [SerializeField] private GameObject hintsText;
    
    [Header("Settings")]
    [SerializeField] private bool detectHorizontalPlanes = true;
    [SerializeField] private bool detectVerticalPlanes = false;
    
    private GameObject spawnedObject;
    private bool objectPlaced = false;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private Pose placementPose;
    private bool placementPoseIsValid = false;
    
    void Start()
    {
        if (planeManager != null)
        {
            PlaneDetectionMode mode = PlaneDetectionMode.None;
            if (detectHorizontalPlanes)
                mode |= PlaneDetectionMode.Horizontal;
            if (detectVerticalPlanes)
                mode |= PlaneDetectionMode.Vertical;
            planeManager.requestedDetectionMode = mode;
        }
        
        if (placementIndicator != null)
            placementIndicator.SetActive(false);
            
        if (hintsText != null)
            hintsText.SetActive(false);
    }
    
    void Update()
    {
        if (!objectPlaced)
        {
            // Update pose from screen center for the indicator
            UpdatePlacementPoseFromCenter();
            UpdatePlacementIndicator();
            
            // Show/hide hint text
            if (hintsText != null)
            {
                bool showHints = PlayerPrefs.GetInt("ShowHints", 1) == 1;
                hintsText.SetActive(placementPoseIsValid && showHints);
            }
            
            // Detect tap
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    Debug.Log("👆 Tap detected at: " + touch.position);
                    
                    // Raycast from the EXACT tap position
                    if (RaycastFromTap(touch.position))
                    {
                        TryPlaceObject();
                    }
                    else
                    {
                        Debug.Log("✗ No plane hit at tap position - point camera at surface");
                    }
                }
            }
        }
        else
        {
            if (hintsText != null)
                hintsText.SetActive(false);
        }
    }
    
    // Raycast from screen CENTER for the placement indicator
    void UpdatePlacementPoseFromCenter()
    {
        if (raycastManager == null || Camera.main == null) return;
        
        Vector3 screenCenter = Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));
        
        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            placementPoseIsValid = true;
            placementPose = hits[0].pose;
            
            // Make indicator face the camera
            Vector3 cameraForward = Camera.main.transform.forward;
            Vector3 cameraBearing = new Vector3(cameraForward.x, 0, cameraForward.z).normalized;
            placementPose.rotation = Quaternion.LookRotation(cameraBearing);
        }
        else
        {
            placementPoseIsValid = false;
        }
    }
    
    // Raycast from EXACT TAP position
    bool RaycastFromTap(Vector2 tapPosition)
    {
        if (raycastManager == null) return false;
        
        List<ARRaycastHit> tapHits = new List<ARRaycastHit>();
        
        if (raycastManager.Raycast(tapPosition, tapHits, TrackableType.PlaneWithinPolygon))
        {
            placementPose = tapHits[0].pose;
            return true;
        }
        
        return false;
    }
    
    void UpdatePlacementIndicator()
    {
        if (placementIndicator == null) return;
        
        if (placementPoseIsValid)
        {
            placementIndicator.SetActive(true);
            placementIndicator.transform.SetPositionAndRotation(
                placementPose.position,
                placementPose.rotation
            );
        }
        else
        {
            placementIndicator.SetActive(false);
        }
    }
    
    void TryPlaceObject()
    {
        if (objectToPlace == null)
        {
            Debug.LogError("✗ objectToPlace is NULL! Assign prefab in Inspector!");
            return;
        }

        // Spawn the object at tap position on the plane
        spawnedObject = Instantiate(
            objectToPlace,
            placementPose.position,
            placementPose.rotation
        );

        objectPlaced = true;

        // Hide placement indicator
        if (placementIndicator != null)
            placementIndicator.SetActive(false);

        // Hide active plane
        PlaneSelectionManager planeSelector = FindObjectOfType<PlaneSelectionManager>();
        if (planeSelector != null)
            planeSelector.HideActivePlane();

        // Disable all plane detection
        DisablePlaneDetection();

        // Show color selector
        ColorSelectorUI colorUI = FindObjectOfType<ColorSelectorUI>();
        if (colorUI != null)
            colorUI.ShowColorSelector();
        else
            Debug.LogError("✗ ColorSelectorUI not found!");

        // Play sound
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && audioSource.clip != null)
            audioSource.Play();

        Debug.Log("✓ Object placed at: " + placementPose.position);
    }
    
    void DisablePlaneDetection()
    {
        if (planeManager != null)
        {
            planeManager.enabled = false;
            
            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(false);
            
            Debug.Log("✓ All planes hidden");
        }
    }
    
    public GameObject GetSpawnedObject() => spawnedObject;
    public bool IsObjectPlaced() => objectPlaced;
    
    public void ResetPlacement()
    {
        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
            spawnedObject = null;
        }
        
        objectPlaced = false;
        
        if (planeManager != null)
            planeManager.enabled = true;
    }
}