using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject menuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    
    [Header("Menu Buttons")]
    public Button playButton;
    public Button settingsButton;
    public Button creditsButton;
    public Button quitButton;
    
    [Header("Back Buttons")]
    public Button settingsBackButton;
    public Button creditsBackButton;
    
    [Header("Text Elements")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI instructionsText;

    void Start()
    {
        // Show menu, hide others
        ShowMenu();
        
        // Add button listeners
        BindButton(playButton, OnPlayButtonClicked);
        BindButton(settingsButton, ShowSettings);
        BindButton(creditsButton, ShowCredits);
        BindButton(quitButton, OnQuitButtonClicked);
        BindButton(settingsBackButton, BackToMenu);
        BindButton(creditsBackButton, BackToMenu);
    }
    
    private void BindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
            Debug.Log($"Button '{button.name}' bound successfully.");
        }
        else
        {
            Debug.LogWarning("A button reference is missing in UIManager.");
        }
    }
    
    public void OnPlayButtonClicked()
    {
        Debug.Log("Play button clicked - Loading CharacterScene...");
        SceneManager.LoadScene("CharacterScene");
    }
    
    public void OnQuitButtonClicked()
    {
        Debug.Log("Quit button clicked.");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void ShowMenu()
    {
        if (menuPanel != null) menuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void ShowCredits()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        ShowMenu();
    }
}
