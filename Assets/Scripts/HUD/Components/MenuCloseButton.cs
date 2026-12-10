using UnityEngine;
using UnityEngine.UI;

public class MenuCloseButton : MonoBehaviour
{
    void Awake()
    {
       Button btn = GetComponent<Button>();
       if (btn == null) return;
       btn.onClick.AddListener(Menu.CloseCurrent);
    }
}
