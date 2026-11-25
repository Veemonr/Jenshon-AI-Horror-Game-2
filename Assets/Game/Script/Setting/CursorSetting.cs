using UnityEngine;


public class CursorSetting : MonoBehaviour
//public static CursorSetting : MonoBehaviour
{
    private void HideCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Awake()
    {
        HideCursor();
    }

}
