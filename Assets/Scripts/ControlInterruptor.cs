using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class ControlInterruptor : MonoBehaviour
{
    [SerializeField] private BoxCollider2D bloqueoPuerta;
    [SerializeField] private SpriteRenderer dibujoPuerta;
    [SerializeField] private Color colorActivado = Color.green;

    private bool pulsado;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (pulsado || !colision.CompareTag("Player") || bloqueoPuerta == null || dibujoPuerta == null)
            return;

        // El interruptor quita la barrera y los soportes quedan en su sitio.
        pulsado = true;
        GetComponent<SpriteRenderer>().color = colorActivado;
        Destroy(bloqueoPuerta);
        Destroy(dibujoPuerta);
    }
}
