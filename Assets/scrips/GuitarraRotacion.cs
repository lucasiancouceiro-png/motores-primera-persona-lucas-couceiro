
using UnityEngine;

public class GuitarraRotacion : MonoBehaviour
{
    public float velocidad = 60f;

    void Update()
    {
        transform.Rotate(Vector3.up, velocidad * Time.deltaTime, Space.World);
    }
}
