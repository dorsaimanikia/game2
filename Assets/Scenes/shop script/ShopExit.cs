using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopExit : MonoBehaviour
{
    public GameObject shopCanvas; 

    public void ExitShop()
    {
        if (shopCanvas != null)
        {
            shopCanvas.SetActive(false); 
        }

        SceneManager.LoadScene("mainmenu"); 
    }
}
