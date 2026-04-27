using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void OpenHowToPlay()
    {
        SceneManager.LoadScene("HowToPlay");
    }

    public void OpenMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void StartGame()
    {
        Debug.Log("Start Game clicked");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Exit clicked");
    }
}