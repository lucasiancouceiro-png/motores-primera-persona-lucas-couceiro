
using UnityEngine;

public class DetectorDanio : MonoBehaviour
{
    public int daño = 1;
    public float tiempoEntreDanios = 1f;

    private float proximoDanio = 0f;

    void OnTriggerStay(Collider other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health == null)
            health = other.GetComponentInParent<PlayerHealth>();

        if (health == null)
            return;

        if (Time.time >= proximoDanio && !health.IsDead())
        {
            health.TakeDamage(daño);
            proximoDanio = Time.time + tiempoEntreDanios;
        }
    }
}
