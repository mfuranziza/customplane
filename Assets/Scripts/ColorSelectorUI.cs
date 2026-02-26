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
        if (colorPanel != null)
            colorPanel.SetActive(false);

        SetupColorButtons();
    }

    void SetupColorButtons()
    {
        for (int i = 0; i < colorButtons.Length && i < availableColors.Length; i++)
        {
            Image buttonImage = colorButtons[i].GetComponent<Image>();
            if (buttonImage != null)
                buttonImage.color = availableColors[i];

            // Clear text
            Text buttonText = colorButtons[i].GetComponentInChildren<Text>();
            if (buttonText != null)
                buttonText.text = "";

            TMPro.TextMeshProUGUI tmpText =
                colorButtons[i].GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (tmpText != null)
                tmpText.text = "";

            int index = i;
            colorButtons[i].onClick.AddListener(() => ApplyColor(availableColors[index]));
        }
    }

    public void ShowColorSelector()
    {
        // Always get fresh reference
        placementManager = FindObjectOfType<ARObjectPlacementManager>();

        if (colorPanel != null)
            colorPanel.SetActive(true);

        GetRendererFromSpawnedObject();
    }

    void GetRendererFromSpawnedObject()
    {
        if (placementManager == null)
        {
            Debug.LogError("✗ PlacementManager not found!");
            return;
        }

        GameObject spawnedObject = placementManager.GetSpawnedObject();

        if (spawnedObject == null)
        {
            Debug.LogError("✗ Spawned object is null!");
            return;
        }

        objectRenderer = spawnedObject.GetComponent<Renderer>();
        if (objectRenderer == null)
            objectRenderer = spawnedObject.GetComponentInChildren<Renderer>();

        if (objectRenderer != null)
        {
            objectMaterial = new Material(objectRenderer.material);
            objectRenderer.material = objectMaterial;
            Debug.Log("✓ Renderer found, color selector ready!");
        }
        else
        {
            Debug.LogError("✗ No Renderer found on spawned object!");
        }
    }

    public void HideColorSelector()
    {
        if (colorPanel != null)
            colorPanel.SetActive(false);
    }

    void ApplyColor(Color color)
    {
        if (objectMaterial == null)
            GetRendererFromSpawnedObject();

        if (objectMaterial != null)
        {
            objectMaterial.color = color;

            if (audioSource != null && colorChangeSound != null)
                audioSource.PlayOneShot(colorChangeSound);

            Debug.Log($"✓ Color changed to: {color}");
        }
        else
        {
            Debug.LogError("✗ Cannot apply color, material is null!");
        }
    }
}