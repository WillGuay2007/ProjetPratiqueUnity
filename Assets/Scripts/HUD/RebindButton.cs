using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class RebindButton : MonoBehaviour
{
    [SerializeField] private InputActionReference m_action;
    private TMP_Text m_keyLabel;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(StartRebind);
        m_keyLabel = GetComponentInChildren<TMP_Text>();
    }
    private void OnEnable() => Refresh();

    private void StartRebind()
    {
        m_keyLabel.text = "...";
        m_action.action.Disable();

        InputActionRebindingExtensions.RebindingOperation operation = m_action.action.PerformInteractiveRebinding(0);

        operation.WithControlsHavingToMatchPath("<Keyboard>");
        operation.WithCancelingThrough("<Keyboard>/escape");
        operation.OnComplete(Finish);
        operation.OnCancel(Finish);
        operation.Start();
    }

    private void Finish(InputActionRebindingExtensions.RebindingOperation operation)
    {
        operation.Dispose();
        m_action.action.Enable();
        Refresh();
    }

    private void Refresh() => m_keyLabel.text = m_action.action.GetBindingDisplayString(0);
}