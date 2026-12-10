using UnityEngine;

//Cette classe a été concue pour être attachée au player. Sinon, ca marche pas.
public class PlayerCheckpointController : MonoBehaviour, ISpawnProvider
{
    private Vector2 m_checkpointSpawn;
    private int m_currentCheckpointIndex = 0;
    private PlayerCheckpoint[] m_checkpoints;

    [SerializeField] private MonoBehaviour m_notificationService;
    [SerializeField] private bool m_isDebug;
    private INotificationService NotificationService => m_notificationService as INotificationService;

    private void Awake()
    {
        m_checkpointSpawn = transform.position;
        m_checkpoints = FindObjectsByType<PlayerCheckpoint>(FindObjectsSortMode.None);
    }
    public Vector2 ProvideSpawn()
    {
        return m_checkpointSpawn;
    }

    public void SkipToNextCheckpoint()
    {
        PlayerCheckpoint next = null;
        foreach (var checkpoint in m_checkpoints) if (checkpoint.CheckpointIndex == m_currentCheckpointIndex + 1) next = checkpoint;
        if (next == null) return;

        HandleCheckpointReached(next);
        transform.position = next.transform.position;
        GetComponent<PlayerController>().MovementController.ResetVelocity();
    }

    public void Restart()
    {
        GetComponent<PlayerController>().MovementController.ResetVelocity();
        m_currentCheckpointIndex = 1;
        foreach (var checkpoint in m_checkpoints)
        {
            checkpoint.IsClaimed = false;
            if (checkpoint.CheckpointIndex == 1) transform.position = checkpoint.transform.position;
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent<PlayerCheckpoint>(out PlayerCheckpoint checkpoint)) return;
        if (!ShouldProcessCheckpoint(checkpoint)) return;

        HandleCheckpointReached(checkpoint);
    }

    private void HandleCheckpointReached(PlayerCheckpoint checkpoint)
    {
        checkpoint.Claim();
        UpdateCurrentCheckpoint(checkpoint);
        NotificationService.Notify("Player reached checkpoint " + m_currentCheckpointIndex);
    }

    private void UpdateCurrentCheckpoint(PlayerCheckpoint checkpoint)
    {
        m_currentCheckpointIndex = checkpoint.CheckpointIndex;
        m_checkpointSpawn = checkpoint.transform.position;
    }

    private bool ShouldProcessCheckpoint(PlayerCheckpoint checkpoint)
    {
        if (checkpoint.IsClaimed) return false;
        if (!IsNextCheckpoint(checkpoint)) return false;
        if (IsCheckpointSkipped(checkpoint))
        {
            NotificationService.Notify("Please go back. You skipped a checkpoint.");
            return false;
        }

        return true;
    }

    private bool IsCheckpointSkipped(PlayerCheckpoint checkpoint)
    {
        if (m_isDebug) return !(m_currentCheckpointIndex < checkpoint.CheckpointIndex);
        return checkpoint.CheckpointIndex > m_currentCheckpointIndex + 1;
    }

    private bool IsNextCheckpoint(PlayerCheckpoint checkpoint)
    {
        if (m_isDebug) return m_currentCheckpointIndex < checkpoint.CheckpointIndex; //Pour quand je drag le joueur (donc d'un sens il skip les checkpoints)
        return checkpoint.CheckpointIndex - 1 == m_currentCheckpointIndex;
    }
}
