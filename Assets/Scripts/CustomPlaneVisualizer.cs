using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

[RequireComponent(typeof(ARPlane))]
public class CustomPlaneVisualizer : MonoBehaviour
{
    [Header("IMPORTANT: Enter YOUR full name here")]
    [SerializeField] private string displayName = "Moss Aimelyse";
    
    [Header("Visual Settings")]
    [SerializeField] private Color planeColor = new Color(0f, 0.5f, 1f, 0.5f);
    [SerializeField] private float textSize = 0.3f;
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private bool showDebugInfo = true;
    
    private ARPlane arPlane;
    private GameObject visualContainer;
    private GameObject quadObject;
    private GameObject nameTextObject;
    private TextMeshPro textMeshPro;
    
    void Awake()
    {
        arPlane = GetComponent<ARPlane>();
        
        DisableDefaultVisualization();
        CreateCustomVisualization();
        
        if (showDebugInfo)
            Debug.Log($"✓ Custom Plane Visualizer created for: {displayName}");
    }
    
    void DisableDefaultVisualization()
    {
        // Disable default AR plane visualization
        MeshRenderer defaultRenderer = GetComponent<MeshRenderer>();
        if (defaultRenderer != null)
        {
            defaultRenderer.enabled = false;
        }
        
        MeshFilter defaultFilter = GetComponent<MeshFilter>();
        if (defaultFilter != null)
        {
            defaultFilter.mesh = null;
        }
        
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
        
        MeshCollider meshCollider = GetComponent<MeshCollider>();
        if (meshCollider != null)
        {
            meshCollider.enabled = false;
        }
    }
    
    void CreateCustomVisualization()
    {
        // Create container
        visualContainer = new GameObject("CustomPlaneVisual");
        visualContainer.transform.SetParent(transform, false);
        visualContainer.transform.localPosition = Vector3.zero;
        visualContainer.transform.localRotation = Quaternion.identity;
        visualContainer.transform.localScale = Vector3.one;
        
        CreateQuad();
        CreateNameTextTMP(); // Using TextMeshPro
    }
    
    void CreateQuad()
    {
        quadObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quadObject.name = "PlaneQuad";
        quadObject.transform.SetParent(visualContainer.transform, false);
        quadObject.transform.localRotation = Quaternion.Euler(90, 0, 0);
        quadObject.transform.localPosition = Vector3.zero;
        
        // Remove collider
        Collider quadCollider = quadObject.GetComponent<Collider>();
        if (quadCollider != null)
        {
            Destroy(quadCollider);
        }
        
        // Setup material
        MeshRenderer quadRenderer = quadObject.GetComponent<MeshRenderer>();
        if (quadRenderer != null)
        {
            Material quadMaterial = new Material(Shader.Find("Sprites/Default"));
            quadMaterial.color = planeColor;
            quadRenderer.material = quadMaterial;
            
            if (showDebugInfo)
                Debug.Log("✓ Quad created with material");
        }
    }
    
    void CreateNameTextTMP()
    {
        // Create GameObject for text
        nameTextObject = new GameObject("NameText_TMP");
        nameTextObject.transform.SetParent(visualContainer.transform, false);
        
        // Position above the quad (important!)
        nameTextObject.transform.localPosition = new Vector3(0, 0.05f, 0);
        nameTextObject.transform.localRotation = Quaternion.Euler(90, 0, 0);
        
        // Add TextMeshPro component
        textMeshPro = nameTextObject.AddComponent<TextMeshPro>();
        
        // Configure TextMeshPro
        textMeshPro.text = displayName;
        textMeshPro.fontSize = 4;
        textMeshPro.color = textColor;
        textMeshPro.alignment = TextAlignmentOptions.Center;
        textMeshPro.horizontalAlignment = HorizontalAlignmentOptions.Center;
        textMeshPro.verticalAlignment = VerticalAlignmentOptions.Middle;
        
        // CRITICAL: Set font material properties for visibility
        textMeshPro.fontMaterial.SetFloat("_FaceDilate", 0.3f);
        textMeshPro.fontMaterial.SetColor("_FaceColor", textColor);
        textMeshPro.fontMaterial.SetFloat("_OutlineWidth", 0.2f);
        textMeshPro.fontMaterial.SetColor("_OutlineColor", Color.black);
        
        // Set rendering properties
        textMeshPro.fontMaterial.renderQueue = 3001; // Render on top
        
        // Set initial scale
        nameTextObject.transform.localScale = Vector3.one * textSize;
        
        // Get the RectTransform and set size
        RectTransform rectTransform = nameTextObject.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = new Vector2(10, 2);
        }
        
        if (showDebugInfo)
            Debug.Log($"✓ TextMeshPro created: {displayName}");
    }
    
    void Update()
    {
        UpdateVisualization();
    }
    
    void UpdateVisualization()
    {
        if (arPlane == null || visualContainer == null) return;
        
        Vector2 planeSize = arPlane.size;
        
        if (planeSize.x > 0.01f && planeSize.y > 0.01f)
        {
            // Scale quad
            if (quadObject != null)
            {
                quadObject.transform.localScale = new Vector3(planeSize.x, planeSize.y, 1f);
            }
            
            // Scale text
            if (nameTextObject != null)
            {
                float avgSize = (planeSize.x + planeSize.y) / 2f;
                float scale = Mathf.Clamp(avgSize * 0.15f, 0.2f, 1.0f);
                nameTextObject.transform.localScale = Vector3.one * scale;
            }
        }
    }
    
    void OnEnable()
    {
        if (arPlane != null)
        {
            arPlane.boundaryChanged += OnBoundaryChanged;
        }
    }
    
    void OnDisable()
    {
        if (arPlane != null)
        {
            arPlane.boundaryChanged -= OnBoundaryChanged;
        }
    }
    
    void OnBoundaryChanged(ARPlaneBoundaryChangedEventArgs args)
    {
        // Keep disabling default visualization
        MeshRenderer defaultRenderer = GetComponent<MeshRenderer>();
        if (defaultRenderer != null && defaultRenderer.enabled)
        {
            defaultRenderer.enabled = false;
        }
    }
    
    void OnDestroy()
    {
        if (visualContainer != null)
        {
            Destroy(visualContainer);
        }
    }
}