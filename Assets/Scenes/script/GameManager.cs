using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int score;            
    public GameObject youWinPanel;  

    private bool panelShown = false; 

    void Update()
    {
        if (!panelShown && score >= 20)
        {
            ShowWinPanel();
        }
    }

    void ShowWinPanel()
    {
        youWinPanel.SetActive(true); 
        Time.timeScale = 0f;         
        panelShown = true;           
    }
}
