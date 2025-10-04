using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Load Driving (your Balloon/Runner challenge)
    public void PlayFlying()
    {
        SceneManager.LoadScene("Challenge 1");  // replace with exact scene name
    }

    // Load Flying (your plane challenge)
    public void PlayDriving()
    {
        SceneManager.LoadScene("Challenge 3");  // replace with exact scene name
    }

    // Load Sumo (ball pushing challenge)
    public void PlaySumo()
    {
        SceneManager.LoadScene("Challenge 4");  // replace with exact scene name
    }

    // Quit the game
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit!"); // only shows in Unity Editor
    }
}