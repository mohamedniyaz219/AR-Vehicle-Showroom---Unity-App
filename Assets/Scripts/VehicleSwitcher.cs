using UnityEngine;

public class VehicleSwitcher : MonoBehaviour
{
    public GameObject[] models;
    private int index = 0;

    public void NextModel()
    {
        models[index].SetActive(false);
        index = (index + 1) % models.Length;
        models[index].SetActive(true);
    }
}
