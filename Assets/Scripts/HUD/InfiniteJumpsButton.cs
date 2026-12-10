using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfiniteJumpsButton : MonoBehaviour
{
    [SerializeField] private PlayerController _plrController;
    private void Awake() => GetComponent<Button>().onClick.AddListener(() => { _plrController.StateMachine.jumpState.ToggleInfiniteJumps(); });

}
