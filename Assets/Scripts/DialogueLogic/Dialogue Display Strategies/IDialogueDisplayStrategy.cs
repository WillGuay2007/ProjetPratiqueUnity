using System.Collections;
using UnityEngine;

public interface IDialogueDisplayStrategy
{
    DialogueStyle Style { get; }
    public IEnumerator DisplayDialogue(DialogueWindow window, string textToDisplay);
}
