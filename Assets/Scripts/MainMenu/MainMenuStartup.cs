using UnityEngine;

public class MainMenuStartup : MonoBehaviour
{
    [SerializeField] private AudioClip m_menuMusic;
    private void Start()
    {
       AudioController.Instance.PlayNewMusicWithFade(m_menuMusic);
    }
}
