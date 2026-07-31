using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Scene names - make sure these match your scene file names exactly
    public const string MENU_SCENE = "MenuScene";
    public const string CHARACTER_SCENE = "CharacterScene";
    public const string GAME_SCENE = "GameScene";
    
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    // Static methods for easy access from other scripts
    public static void LoadMenuScene()
    {
        SceneManager.LoadScene(MENU_SCENE);
    }
    
    public static void LoadCharacterScene()
    {
        SceneManager.LoadScene(CHARACTER_SCENE);
    }
    
    public static void LoadGameScene()
    {
        SceneManager.LoadScene(GAME_SCENE);
    }
}
