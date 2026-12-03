
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Credits UI")]
    public GameObject creditsPanel;

    void Start()
    {
        // hide credits when the main menu loads
        creditsPanel.SetActive(false);
    }

    public void StartGame()
    {
        // load the gameplay scene
        SceneManager.LoadScene("GameScene");
    }

    public void ShowCredits()
    {
        // display the credits panel
        creditsPanel.SetActive(true);
    }

    public void HideCredits()
    {
        // close the credits panel
        creditsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        // close the application
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
