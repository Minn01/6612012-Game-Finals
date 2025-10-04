using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    
    [Header("Scene Names")]
    public string drivingGameScene = "DrivingGame";
    public string flyingGameScene = "FlyingGame";
    public string sumoGameScene = "SumoGame";

    void Start()
    {
        // Ensure main menu is visible
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
        
        // Unlock cursor for menu interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayDrivingGame()
    {
        Debug.Log("Loading Driving Game...");
        SceneManager.LoadScene(drivingGameScene);
    }

    public void PlayFlyingGame()
    {
        Debug.Log("Loading Flying Game...");
        SceneManager.LoadScene(flyingGameScene);
    }

    public void PlaySumoGame()
    {
        Debug.Log("Loading Sumo Game...");
        SceneManager.LoadScene(sumoGameScene);
    }

    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}