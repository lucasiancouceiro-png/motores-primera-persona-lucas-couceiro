
using UnityEngine;

public class ObjetoRecolectable : MonoBehaviour
{
    public int puntos = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.SumarPuntos(puntos);
            Destroy(gameObject);
        }
    }
}
