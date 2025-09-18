using UnityEngine;

public class ColorSwitcher : MonoBehaviour
{
    public Renderer targetRenderer;
    public Material[] colors;
    private int index = 0;

    public void NextColor()
    {
        index = (index + 1) % colors.Length;
        targetRenderer.material = colors[index];
    }
}
