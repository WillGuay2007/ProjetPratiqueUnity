using System.Collections.Generic;
using UnityEngine;

public class Menu : Window
{
    static Menu openedMenu;
    public static void CloseCurrent() { if (openedMenu != null) openedMenu.Hide(); }
    public void Toggle()
    {
        if (openedMenu == this)
        {
            openedMenu.Hide();
            return;
        }
        if (openedMenu != null) openedMenu.Hide();
        openedMenu = this;
        base.Show();
    }

    public override void Show()
    {
        if (openedMenu != null) openedMenu.Hide();
        openedMenu = this;
        base.Show();
    }

    public override void Hide()
    {
        openedMenu = null;
        base.Hide();
    }
}
