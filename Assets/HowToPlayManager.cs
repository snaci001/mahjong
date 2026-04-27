using UnityEngine;
using UnityEngine.UI;

public class HowToPlayManager : MonoBehaviour
{
    [Header("Pages")]
    public GameObject[] pages;
    private int currentPage = 0;

    [Header("Buttons")]
    public Button nextButton;
    public Button prevButton;
    public Button backButton;

    void Start()
    {
        ShowPage(0);
        backButton.onClick.AddListener(GoBack);
        nextButton.onClick.AddListener(NextPage);
        prevButton.onClick.AddListener(PrevPage);
    }

    void ShowPage(int index)
    {
         for (int i = 0; i < pages.Length; i++)
        pages[i].SetActive(i == index);

        backButton.gameObject.SetActive(index == 0 || index == pages.Length - 1);
        
        prevButton.gameObject.SetActive(index > 0);
        
        nextButton.gameObject.SetActive(index < pages.Length - 1);
    }

    void NextPage()
    {
        if (currentPage < pages.Length - 1)
            ShowPage(++currentPage);
    }

    void PrevPage()
    {
        if (currentPage > 0)
            ShowPage(--currentPage);
    }

    void GoBack()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
