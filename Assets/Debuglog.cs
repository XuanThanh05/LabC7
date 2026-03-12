using UnityEngine;

public class Debuglog : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("Start button clicked");
    }

    public void OpenOptions()
    {
        Debug.Log("Options button clicked");
    }

    public void ExitGame()
    {
        Debug.Log("Exit button clicked");
    }
}