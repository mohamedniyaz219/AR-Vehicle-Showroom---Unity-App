using TMPro;
using UnityEngine;

public class VehicleInfoDisplay : MonoBehaviour
{
    public TextMeshProUGUI infoText;
    public string[] specs;
    int index = 0;

    public void ShowSpec()
    {
        infoText.text = specs[index];
        index = (index + 1) % specs.Length;
    }
}
