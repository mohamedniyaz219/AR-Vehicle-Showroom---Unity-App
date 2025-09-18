using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject[] cars;
    public GameObject[] bikes;

    public void ShowCars()
    {
        foreach (GameObject c in cars) c.SetActive(true);
        foreach (GameObject b in bikes) b.SetActive(false);
    }

    public void ShowBikes()
    {
        foreach (GameObject c in cars) c.SetActive(false);
        foreach (GameObject b in bikes) b.SetActive(true);
    }
}
