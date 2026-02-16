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
        // Configure plane detection mode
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
        {
            placementIndicator.SetActive(false);
        }
    }
    
    void Update()
    {
        if (!objectPlaced)
        {
            UpdatePlacementPose();
            UpdatePlacementIndicator();
            
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                TryPlaceObject();
            }
        }
    }
    
    void UpdatePlacementPose()
    {
        Vector3 screenCenter = Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));
        
        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            placementPoseIsValid = true;
            placementPose = hits[0].pose;
        }
        else
        {
            placementPoseIsValid = false;
        }
    }
    
    void UpdatePlacementIndicator()
    {
        if (placementIndicator != null)
        {
            if (placementPoseIsValid)
            {
                placementIndicator.SetActive(true);
                placementIndicator.transform.SetPositionAndRotation(placementPose.position, placementPose.rotation);
            }
            else
            {
                placementIndicator.SetActive(false);
            }
        }
    }
    
    void TryPlaceObject()
    {
        if (placementPoseIsValid && spawnedObject == null)
        {
            spawnedObject = Instantiate(objectToPlace, placementPose.position, placementPose.rotation);
            objectPlaced = true;
            
            // Hide placement indicator
            if (placementIndicator != null)
            {
                placementIndicator.SetActive(false);
            }
            
            // Disable plane detection after placement
            DisablePlaneDetection();
            
            // Notify UI manager
            ColorSelectorUI colorUI = FindObjectOfType<ColorSelectorUI>();
            if (colorUI != null)
            {
                colorUI.ShowColorSelector();
            }
            
            // Play placement sound
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.Play();
            }
            
            Debug.Log("Object placed successfully!");
        }
    }
    
    void DisablePlaneDetection()
    {
        if (planeManager != null)
        {
            planeManager.enabled = false;
            
            // Hide all detected planes
            foreach (var plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(false);
            }
        }
    }
    
    public GameObject GetSpawnedObject()
    {
        return spawnedObject;
    }
    
    public bool IsObjectPlaced()
    {
        return objectPlaced;
    }
    
    public void ResetPlacement()
    {
        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
            spawnedObject = null;
        }
        
        objectPlaced = false;
        
        if (planeManager != null)
        {
            planeManager.enabled = true;
        }
    }
}