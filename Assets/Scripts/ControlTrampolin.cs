using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ControlTrampolin : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fuerza = 14.5f;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (!colision.CompareTag("Player") || !colision.TryGetComponent(out MovimientoJugador jugador))
            return;

        // Solo rebota si los pies llegan por encima de la base y el jugador no está subiendo.
        if (colision.bounds.min.y < transform.position.y - 0.35f || colision.attachedRigidbody.linearVelocity.y > 0.1f)
            return;

        jugador.Rebotar(fuerza);
    }
}
