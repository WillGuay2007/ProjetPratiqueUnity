using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuHUD : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("Game");
        AudioController.Instance.PlayDefaultMusic();
    }
}
