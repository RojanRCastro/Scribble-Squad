using UnityEngine;

public class ColorButton : MonoBehaviour
{
    public Color color;

    public void SetColor()
    {
        DrawingManager.Instance.currentColor = color;
        Debug.Log("Color set to: " + color);
    }
}
