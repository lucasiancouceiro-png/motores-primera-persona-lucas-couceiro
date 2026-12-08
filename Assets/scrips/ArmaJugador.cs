

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class ArmaJugador : MonoBehaviour
{
    public GameObject proyectilPrefab;
    public Transform puntoDisparo;

    public float tiempoEntreDisparos = 0.3f;

    public AudioSource sonidoDisparo;

    private float proximoDisparo;

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Time.timeScale == 0f)
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame &&
            Time.time >= proximoDisparo)
        {
            if (proyectilPrefab == null || puntoDisparo == null)
            {
                Debug.LogError("Falta asignar el proyectil o el punto de disparo.");
                return;
            }

            Disparar();

            if (sonidoDisparo != null)
                sonidoDisparo.Play();

            proximoDisparo = Time.time + tiempoEntreDisparos;
        }
    }

    void Disparar()
    {
        Instantiate(
            proyectilPrefab,
            puntoDisparo.position,
            puntoDisparo.rotation
        );
    }
}
