using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkipStageButton : MonoBehaviour
{
    [SerializeField] private PlayerCheckpointController _checkpointController;
    private void Awake() => GetComponent<Button>().onClick.AddListener(_checkpointController.SkipToNextCheckpoint);

}
