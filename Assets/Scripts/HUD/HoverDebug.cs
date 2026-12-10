using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class HoverDebug : MonoBehaviour
{
    private string m_hovered = "";

    private void Update()
    {
        var pointer = new PointerEventData(EventSystem.current) { position = Mouse.current.position.ReadValue() };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);
        m_hovered = results.Count > 0 ? results[0].gameObject.name : "(nothing)";
    }

    //Pour savoir je hover sur quoi (debug)
    private void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = 40 };
        GUI.Label(new Rect(10, 900, 1200, 60), "Hovering: " + m_hovered, style);
    }
}