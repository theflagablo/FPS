using UnityEngine;

public class GameCursor : MonoBehaviour
{
    void Start()
    {
        LockCursor();
        Debug.Log("GameCursor started");
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            LockCursor();
    }

    void LateUpdate()
    {
        if (Cursor.lockState != CursorLockMode.Locked || Cursor.visible)
            LockCursor();
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
