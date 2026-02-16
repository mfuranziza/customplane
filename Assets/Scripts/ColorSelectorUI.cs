using UnityEngine;
using UnityEngine.UI;

public class ColorSelectorUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject colorPanel;
    [SerializeField] private Button[] colorButtons;
    
    [Header("Colors")]
    [SerializeField] private Color[] availableColors = new Color[]
    {
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow,
        Color.magenta,
        Color.cyan
    };
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip colorChangeSound;
    
    private ARObjectPlacementManager placementManager;
    private Renderer objectRenderer;
    private Material objectMaterial;
    
    void Start()
    {
        placementManager = FindObjectOfType<ARObjectPlacementManager>();
        
        if (colorPanel != null)
            colorPanel.SetActive(false);
        
        // Setup color buttons
        SetupColorButtons();
    }
    
    void SetupColorButtons()
    {
        for (int i = 0; i < colorButtons.Length && i < availableColors.Length; i++)
        {
            // Set button color
            Image buttonImage = colorButtons[i].GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.color = availableColors[i];
            }
            
            // Add listener
            int index = i; // Capture for closure
            colorButtons[i].onClick.AddListener(() => ApplyColor(availableColors[index]));
        }
    }
    
    public void ShowColorSelector()
    {
        if (colorPanel != null)
        {
            colorPanel.SetActive(true);
        }
        
        // Get renderer from placed object
        if (placementManager != null)
        {
            GameObject spawnedObject = placementManager.GetSpawnedObject();
            if (spawnedObject != null)
            {
                objectRenderer = spawnedObject.GetComponentInChildren<Renderer>();
                
                if (objectRenderer != null)
                {
                    // Create a new material instance to avoid modifying the original
                    objectMaterial = new Material(objectRenderer.material);
                    objectRenderer.material = objectMaterial;
                }
            }
        }
    }
    
    public void HideColorSelector()
    {
        if (colorPanel != null)
        {
            colorPanel.SetActive(false);
        }
    }
    
    void ApplyColor(Color color)
    {
        if (objectMaterial != null)
        {
            objectMaterial.color = color;
            
            // Play sound
            if (audioSource != null && colorChangeSound != null)
            {
                audioSource.PlayOneShot(colorChangeSound);
            }
            
            // Vibrate
            Vibrate();
            
            Debug.Log($"Color changed to: {color}");
        }
    }
    
    void Vibrate()
    {
        if (PlayerPrefs.GetInt("Vibration", 1) == 1)
        {
            #if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
            #endif
        }
    }
}