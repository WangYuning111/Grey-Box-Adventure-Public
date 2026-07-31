using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject instructionsPanel;
    public GameObject pausePanel;
    public Button backToMenuButton;
    public Button resumeButton;
    public Button pauseButton;
    
    [Header("Instructions")]
    public TextMeshProUGUI instructionsText;
    
    private bool isPaused = false;

    void Start()
    {
        // Hide panels initially
        if (pausePanel != null) pausePanel.SetActive(false);
        
        // Set button listeners
        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(() => FindObjectOfType<SceneLoader>().LoadScene("MenuScene"));
        
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);
        
        if (pauseButton != null)
            pauseButton.onClick.AddListener(TogglePause);

        // Hide instructions after 5 seconds
        if (instructionsPanel != null)
        {
            Invoke(nameof(HideInstructions), 5f);
        }
    }

    void Update()
    {
        // Press ESC or P to pause
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    void HideInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        
        if (isPaused)
        {
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            ResumeGame();
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
