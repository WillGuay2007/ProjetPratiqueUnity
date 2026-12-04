using UnityEngine;

public enum DialogueStyle { Normal, Fear }

[System.Serializable]
public class DialogueLine
{
    [TextArea] public string text;
    public DialogueStyle style;
}

[CreateAssetMenu(menuName = "Dialogue/DialogueObject")]
public class DialogueObject : ScriptableObject
{
    [SerializeField] private DialogueLine[] m_dialogueLines;
    public DialogueLine[] DialogueLines => m_dialogueLines;
}