using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class NormalDialogueStrategy : MonoBehaviour, IDialogueDisplayStrategy
{
    [SerializeField] private InputActionReference m_inputActionRef;
    private const float SHAKE_DURATION = 0.25f;
    private const float SHAKE_AMPLITUDE = 5f;
    private TypeWriterEffect m_typeWriterEffect;

    public DialogueStyle Style => DialogueStyle.Normal;

    private void Awake() => m_typeWriterEffect = GetComponent<TypeWriterEffect>();

    public IEnumerator DisplayDialogue(DialogueWindow window, string textToDisplay)
    {
        yield return null;
        ShakeController.Instance.SetImpactShake(window.transform, SHAKE_AMPLITUDE, SHAKE_DURATION);

        bool isTypingDone = false;
        m_typeWriterEffect.Run(textToDisplay, window.TextLabel, () => isTypingDone = true);

        yield return new WaitUntil(() => m_inputActionRef.action.WasPressedThisFrame() || isTypingDone);

        if (!isTypingDone) m_typeWriterEffect.Cancel();

        yield return null;
        yield return new WaitUntil(() => m_inputActionRef.action.WasPressedThisFrame());
    }
}
