using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuManager : MonoBehaviour
{
    [Header("About Panel")]
    public GameObject aboutPanel;
    [Header("Scene Settings")]
    public string gameSceneName = "SampleScene";
    void Start()
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(false);
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    public void QuitGame()
    {
        Debug.Log("Quitting BAD DAY...");
        Application.Quit();
    }
    public void OpenAbout()
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(true);
    }
    public void CloseAbout()
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(false);
    }
}