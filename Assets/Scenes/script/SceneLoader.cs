using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private GameObject canvasToDisable;

    public void LoadScene(string sceneName)
    {
        if (canvasToDisable != null)
        {
            canvasToDisable.SetActive(false);
        }

        SceneManager.LoadScene(sceneName);
    }
}
