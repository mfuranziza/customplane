using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.ARFoundation;

public class WelcomeManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject welcomePanel;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private GameObject page1;
    [SerializeField] private GameObject page2;

    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button instructionsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextPageButton;
    [SerializeField] private Button previousPageButton;
    [SerializeField] private Button closeInstructionsButton;

    [Header("Other UI Elements")]
    [SerializeField] private TextMeshProUGUI pageIndicator;
    [SerializeField] private TextMeshProUGUI welcomeText;
    [SerializeField] private Toggle hintsToggle;

    [Header("AR GameObjects - Drag These Here")]
    [SerializeField] private GameObject arSessionOrigin;
    [SerializeField] private GameObject managersObject;

    private ARPlaneManager arPlaneManager;
    private ARObjectPlacementManager arPlacementManager;

    private int currentPage = 1;
    private int totalPages = 2;

    void Start()
    {
        if (arSessionOrigin != null)
        {
            arPlaneManager = arSessionOrigin.GetComponentInChildren<ARPlaneManager>();
            if (arPlaneManager == null)
                Debug.LogError("✗ ARPlaneManager not found!");
            else
                Debug.Log("✓ ARPlaneManager found");
        }
        else
        {
            Debug.LogError("✗ AR Session Origin not assigned!");
        }

        if (managersObject != null)
        {
            arPlacementManager = managersObject.GetComponent<ARObjectPlacementManager>();
            if (arPlacementManager == null)
                Debug.LogError("✗ ARObjectPlacementManager not found!");
            else
                Debug.Log("✓ ARObjectPlacementManager found");
        }
        else
        {
            Debug.LogError("✗ Managers GameObject not assigned!");
        }

        // Button listeners
        if (startButton != null)
            startButton.onClick.AddListener(StartARExperience);

        if (instructionsButton != null)
            instructionsButton.onClick.AddListener(ShowInstructions);

        if (backButton != null)
            backButton.onClick.AddListener(ShowWelcome);

        if (closeInstructionsButton != null)
            closeInstructionsButton.onClick.AddListener(ShowWelcome);

        if (nextPageButton != null)
            nextPageButton.onClick.AddListener(NextPage);

        if (previousPageButton != null)
            previousPageButton.onClick.AddListener(PreviousPage);

        // Hints toggle
        if (hintsToggle != null)
        {
            hintsToggle.isOn = PlayerPrefs.GetInt("ShowHints", 1) == 1;
            hintsToggle.onValueChanged.AddListener(OnHintsToggled);
        }

        // Show welcome, hide everything else
        if (welcomePanel != null)
            welcomePanel.SetActive(true);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);

        ShowPage(1);
    }

    void StartARExperience()
    {
        if (welcomePanel != null)
            welcomePanel.SetActive(false);

        if (arPlaneManager != null)
        {
            arPlaneManager.enabled = true;
            Debug.Log("✓ ARPlaneManager enabled");
        }
        else
        {
            Debug.LogError("✗ ARPlaneManager is null!");
        }

        if (arPlacementManager != null)
        {
            arPlacementManager.enabled = true;
            Debug.Log("✓ ARPlacementManager enabled");
        }
        else
        {
            Debug.LogError("✗ ARPlacementManager is null!");
        }

        Debug.Log("========== AR Experience Started ==========");
    }

    void ShowInstructions()
    {
        if (welcomePanel != null)
            welcomePanel.SetActive(false);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);

        ShowPage(1);
    }

    void ShowWelcome()
    {
        if (welcomePanel != null)
            welcomePanel.SetActive(true);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }

    void NextPage()
    {
        currentPage++;
        if (currentPage > totalPages)
            currentPage = totalPages;
        ShowPage(currentPage);
    }

    void PreviousPage()
    {
        currentPage--;
        if (currentPage < 1)
            currentPage = 1;
        ShowPage(currentPage);
    }

    void ShowPage(int pageNumber)
    {
        if (page1 != null)
            page1.SetActive(pageNumber == 1);

        if (page2 != null)
            page2.SetActive(pageNumber == 2);

        if (previousPageButton != null)
            previousPageButton.interactable = pageNumber > 1;

        if (nextPageButton != null)
            nextPageButton.interactable = pageNumber < totalPages;

        if (pageIndicator != null)
            pageIndicator.text = $"Page {pageNumber}/{totalPages}";
    }

    void OnHintsToggled(bool isOn)
    {
        PlayerPrefs.SetInt("ShowHints", isOn ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log($"✓ Hints toggled: {isOn}");
    }
}