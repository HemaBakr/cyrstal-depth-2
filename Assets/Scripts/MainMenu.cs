using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "SampleScene";
   

    void Start()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }


    public void QuitGame()
    {
        Application.Quit();
    }
}