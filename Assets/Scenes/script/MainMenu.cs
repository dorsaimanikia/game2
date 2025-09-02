using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainCanvas; 

    public void PlayGame()
    {
        DisableCanvas();
        SceneManager.LoadScene("Level1");
    }

    public void OpenShop()
    {
        DisableCanvas();
        SceneManager.LoadScene("Shop");
    }

    public void ExitGame()
    {
        Debug.Log("exit");
        Application.Quit();
    }

    private void DisableCanvas()
    {
        if (mainCanvas != null)
            mainCanvas.SetActive(false);
    }
}
