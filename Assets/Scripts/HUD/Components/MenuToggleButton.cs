using UnityEngine;
using UnityEngine.UI;

public class MenuToggleButton : MonoBehaviour
{
    [SerializeField] private Menu m_menu;

    private void Awake() => GetComponent<Button>().onClick.AddListener(m_menu.Toggle);
}