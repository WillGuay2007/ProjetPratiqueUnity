using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioClip[] m_footstepClips;
    [SerializeField] private AudioSource m_audioSource;
    [SerializeField] private PlayerController m_playerController;

    public void PlayFootstep()
    {
        if (!m_playerController.SurfaceDetector.IsOnGround()) return;
        m_audioSource.pitch = Random.Range(0.9f, 1.1f);
        m_audioSource.PlayOneShot(m_footstepClips[Random.Range(0, m_footstepClips.Length)]);
    }
}
