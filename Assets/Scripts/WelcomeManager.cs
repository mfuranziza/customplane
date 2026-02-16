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
    // [SerializeField] private Slider volumeSlider;
    // [SerializeField] private Toggle vibrationToggle;
    [SerializeField] private TextMeshProUGUI pageIndicator;
    [SerializeField] private TextMeshProUGUI welcomeText;
    
    [Header("AR GameObjects - Drag These Here")]
    [SerializeField] private GameObject arSessionOrigin;  // Drag AR Session Origin here
    [SerializeField] private GameObject managersObject;   // Drag Managers GameObject here
    
    // [Header("Audio")]
    // [SerializeField] private AudioSource buttonAudioSource;
    // [SerializeField] private AudioClip buttonClickSound;
    
    private ARPlaneManager arPlaneManager;
    private ARObjectPlacementManager arPlacementManager;
    
    private int currentPage = 1;
    private int totalPages = 2;
    
    void Start()
    {
        // Get AR components from assigned GameObjects
        if (arSessionOrigin != null)
        {
            arPlaneManager = arSessionOrigin.GetComponent<ARPlaneManager>();
            if (arPlaneManager == null)
            {
                Debug.LogError("AR Plane Manager component not found on AR Session Origin!");
            }
        }
        else
        {
            Debug.LogError("AR Session Origin GameObject not assigned in Inspector!");
        }
        
        if (managersObject != null)
        {
            arPlacementManager = managersObject.GetComponent<ARObjectPlacementManager>();
            if (arPlacementManager == null)
            {
                Debug.LogError("ARObjectPlacementManager component not found on Managers GameObject!");
            }
        }
        else
        {
            Debug.LogError("Managers GameObject not assigned in Inspector!");
        }
        
        // Setup button listeners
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
        
        // Setup slider
        // if (volumeSlider != null)
        // {
        //     volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
        //     volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        //     AudioListener.volume = volumeSlider.value;
        // }
        
        // // Setup toggle
        // if (vibrationToggle != null)
        // {
        //     vibrationToggle.isOn = PlayerPrefs.GetInt("Vibration", 1) == 1;
        //     vibrationToggle.onValueChanged.AddListener(OnVibrationToggled);
        // }
        
        // Show welcome panel
        if (welcomePanel != null)
            welcomePanel.SetActive(true);
        
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
        
        ShowPage(1);
    }
    
    void StartARExperience()
    {
        // PlayButtonSound();
        
        if (welcomePanel != null)
            welcomePanel.SetActive(false);
        
        // Enable AR Plane Manager
        if (arPlaneManager != null)
        {
            arPlaneManager.enabled = true;
            Debug.Log("✓ AR Plane Manager Enabled");
        }
        else
        {
            Debug.LogError("✗ AR Plane Manager is NULL! Check Inspector assignments.");
        }
        
        // Enable AR Placement Manager
        if (arPlacementManager != null)
        {
            arPlacementManager.enabled = true;
            Debug.Log("✓ AR Placement Manager Enabled");
        }
        else
        {
            Debug.LogError("✗ AR Placement Manager is NULL! Check Inspector assignments.");
        }
        
        Debug.Log("========== AR Experience Started! ==========");
    }
    
    void ShowInstructions()
    {
        // PlayButtonSound();
        
        if (welcomePanel != null)
            welcomePanel.SetActive(false);
        
        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);
        
        ShowPage(1);
    }
    
    void ShowWelcome()
    {
        // PlayButtonSound();
        
        if (welcomePanel != null)
            welcomePanel.SetActive(true);
        
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }
    
    void NextPage()
    {
        // PlayButtonSound();
        currentPage++;
        if (currentPage > totalPages)
            currentPage = totalPages;
        
        ShowPage(currentPage);
    }
    
    void PreviousPage()
    {
        // PlayButtonSound();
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
    
    // void OnVolumeChanged(float value)
    // {
    //     AudioListener.volume = value;
    //     PlayerPrefs.SetFloat("Volume", value);
    //     PlayerPrefs.Save();
    // }
    
    // void OnVibrationToggled(bool isOn)
    // {
    //     PlayerPrefs.SetInt("Vibration", isOn ? 1 : 0);
    //     PlayerPrefs.Save();
        
    //     if (isOn)
    //     {
    //         Vibrate();
    //     }
    // }
    
    // void PlayButtonSound()
    // {
    //     if (buttonAudioSource != null && buttonClickSound != null)
    //     {
    //         buttonAudioSource.PlayOneShot(buttonClickSound);
    //     }
    // }
    
    // void Vibrate()
    // {
    //     #if UNITY_ANDROID || UNITY_IOS
    //     Handheld.Vibrate();
    //     #endif
    // }
}