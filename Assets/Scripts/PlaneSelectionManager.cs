using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PlaneSelectionManager : MonoBehaviour
{
    private ARPlaneManager planeManager;
    private ARPlane activePlane;

    void Start()
    {
        planeManager = FindObjectOfType<ARPlaneManager>();
        if (planeManager != null)
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        else
            Debug.LogError("✗ ARPlaneManager not found!");
    }

    void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        // New planes added
        foreach (var plane in args.added)
        {
            if (activePlane == null)
            {
                activePlane = plane;
                plane.gameObject.SetActive(true);
                Debug.Log("✓ Active plane set");
            }
            else
            {
                plane.gameObject.SetActive(false);
            }
        }

        // Updated planes - hide if not active
        foreach (var plane in args.updated)
        {
            if (plane != activePlane)
                plane.gameObject.SetActive(false);
        }
    }

    public void HideActivePlane()
    {
        if (activePlane != null)
        {
            activePlane.gameObject.SetActive(false);
            activePlane = null;
            Debug.Log("✓ Active plane hidden");
        }
    }

    void OnDestroy()
    {
        if (planeManager != null)
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
    }
}