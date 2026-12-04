using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuHUD : MonoBehaviour
{
    public void Play()
    {
        AudioController.Instance.PlayDefaultMusic();
        SceneManager.LoadScene("Game");
    }
}
