using UnityEngine;
using UnityEngine.SceneManagement;

public class BallSelector : MonoBehaviour
{
    public string ballName;
    public GameObject selectionCanvas; 

    public void SelectBallAndPlay()
    {
        if (selectionCanvas != null)
        {
            selectionCanvas.SetActive(false); 
        }

        PlayerPrefs.SetString("SelectedBall", ballName);
        PlayerPrefs.Save(); 
        Debug.Log("selected ball " + ballName);

        SceneManager.LoadScene("Level1"); 
    }
}
