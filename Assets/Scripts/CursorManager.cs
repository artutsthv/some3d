using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Texture2D AtackCursorTexture;
    public Texture2D BuildCursorTexture;
    public Vector2 hotspot = Vector2.zero;
    public CursorMode cursorMode = CursorMode.Auto;

    void Start()
    {
        SetCursorForAtacking();
    }

    public void SetCursorForAtacking()
    {
        Cursor.SetCursor(AtackCursorTexture, hotspot, cursorMode);
    }

    public void SetCursorForBuilding()
    {
        Cursor.SetCursor(BuildCursorTexture, hotspot, cursorMode);
    }
}
