using System.Collections;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class DialogueController : MonoBehaviour
{
    [SerializeField] private PlayerController m_playerController;
    [SerializeField] DialogueWindow m_dialogueWindow;
    [SerializeField] private MonoBehaviour[] m_strategies;

    private Dictionary<DialogueStyle, IDialogueDisplayStrategy> m_strategyByStyle;

    private void Awake() => m_strategyByStyle = m_strategies.Cast<IDialogueDisplayStrategy>().ToDictionary(strategy => strategy.Style);
    private void Start() => EndDialogue();

    public Coroutine ShowDialogue(DialogueObject dialogueObject)
    {
        m_playerController.MovementController.SetVelocity(new Vector2(0, 0));
        m_playerController.InputController.SetInputEnabled(false);
        HUDController.Instance.OpenWindow(m_dialogueWindow);
        return StartCoroutine(StepThroughDialogue(dialogueObject));
    }

    private IEnumerator StepThroughDialogue(DialogueObject dialogueObject)
    {
        foreach (DialogueLine line in dialogueObject.DialogueLines)
            yield return m_dialogueWindow.SetText(line.text, m_strategyByStyle[line.style]);

        EndDialogue();
    }

    private void EndDialogue()
    {
        m_playerController.InputController.SetInputEnabled(true);
        m_playerController.GravityController.SetPhysics(true);
        HUDController.Instance.CloseWindow(m_dialogueWindow);
        m_dialogueWindow.ResetWindow();
    }
}
