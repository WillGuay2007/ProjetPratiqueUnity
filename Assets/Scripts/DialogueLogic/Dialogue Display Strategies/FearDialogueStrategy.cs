using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FearDialogueStrategy : MonoBehaviour, IDialogueDisplayStrategy
{
    [SerializeField] private InputActionReference m_inputActionRef;
    private TypeWriterEffect m_typeWriterEffect;
    private TextShakeEffect m_textShakeEffect;

    public DialogueStyle Style => DialogueStyle.Fear;

    private void Awake()
    {
        m_textShakeEffect = GetComponent<TextShakeEffect>();
        m_typeWriterEffect = GetComponent<TypeWriterEffect>();
    }
    public IEnumerator DisplayDialogue(DialogueWindow window, string textToDisplay)
    {
        bool isFinished = false;
        m_typeWriterEffect.Run(textToDisplay, window.TextLabel, () => isFinished = true);
        yield return null;
        m_textShakeEffect.Run(window.TextLabel, 2f);

        yield return new WaitUntil(() => m_inputActionRef.action.WasPressedThisFrame() || isFinished == true);
    
        if (!isFinished) m_typeWriterEffect.Cancel();

        yield return null;

        yield return new WaitUntil(() => m_inputActionRef.action.WasPressedThisFrame());
        m_textShakeEffect.Stop();
    }
}
