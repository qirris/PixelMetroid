using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PlataformaDerrumbe : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float tiempoAviso = 0.75f;
    [SerializeField, Min(0.1f)] private float tiempoRegenerar = 3f;
    [SerializeField] private Color colorAviso = new Color(1f, 0.35f, 0.3f, 1f);

    private BoxCollider2D suelo;
    private SpriteRenderer dibujo;
    private Color colorOriginal;
    private bool pisada;

    private void Awake()
    {
        suelo = GetComponent<BoxCollider2D>();
        dibujo = GetComponent<SpriteRenderer>();
        colorOriginal = dibujo.color;
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (pisada || !colision.gameObject.CompareTag("Player"))
            return;

        // Se activa al pisarla desde arriba. Un golpe por debajo no la rompe.
        if (colision.collider.bounds.min.y < suelo.bounds.max.y - 0.2f)
            return;

        pisada = true;
        dibujo.color = colorAviso;
        Invoke(nameof(Derrumbar), tiempoAviso);
    }

    private void Derrumbar()
    {
        suelo.enabled = false;
        dibujo.enabled = false;
        Invoke(nameof(Regenerar), tiempoRegenerar);
    }

    private void Regenerar()
    {
        dibujo.color = colorOriginal;
        dibujo.enabled = true;
        suelo.enabled = true;
        pisada = false;
    }
}
