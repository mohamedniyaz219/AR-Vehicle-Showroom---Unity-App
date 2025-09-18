using UnityEngine;

public class VehicleRotator : MonoBehaviour
{
    public GameObject target;
    public float speed = 100f;

    public void Rotate()
    {
        if (target != null)
            target.transform.Rotate(Vector3.up * speed * Time.deltaTime);
    }
}
