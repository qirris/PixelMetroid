using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ControlTrampolin : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fuerza = 14.5f;
    [SerializeField] private float alturaParaRebotar = 1.26f;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (!colision.CompareTag("Player") || !colision.TryGetComponent(out MovimientoJugador jugador))
            return;

        Rigidbody2D fisica = jugador.GetComponent<Rigidbody2D>();
        // El centro del jugador debe estar por encima del trampolín y bajando.
        if (jugador.transform.position.y < transform.position.y + alturaParaRebotar || fisica.linearVelocity.y > 0.1f)
            return;

        jugador.Rebotar(fuerza);
    }
}
