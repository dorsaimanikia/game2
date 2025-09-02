using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private bool isMuted = false;

    public void ToggleSound()
    {
        isMuted = !isMuted;
        AudioListener.pause = isMuted;

        Debug.Log("sound: " + (isMuted ? "Muted" : "Playing"));
    }

    void Awake()
    {
        DontDestroyOnLoad(gameObject); 
    }
}
