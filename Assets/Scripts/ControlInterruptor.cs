using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class ControlInterruptor : MonoBehaviour
{
    [SerializeField] private BoxCollider2D bloqueoPuerta;
    [SerializeField] private SpriteRenderer dibujoPuerta;
    [SerializeField] private Color colorActivado = new Color(0.45f, 1f, 0.65f, 1f);

    private bool pulsado;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (pulsado || !colision.CompareTag("Player") || bloqueoPuerta == null || dibujoPuerta == null)
            return;

        // Al pisar el botón cambia de color y se abre la puerta asociada en el Inspector.
        pulsado = true;
        GetComponent<SpriteRenderer>().color = colorActivado;
        bloqueoPuerta.enabled = false;
        dibujoPuerta.enabled = false;
    }
}
