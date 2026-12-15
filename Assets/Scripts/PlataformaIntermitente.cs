using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PlataformaIntermitente : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float tiempoVisible = 3.2f;
    [SerializeField, Min(0.1f)] private float tiempoOculta = 1.4f;

    private BoxCollider2D suelo;
    private SpriteRenderer dibujo;
    private Color colorVisible;

    private void Awake()
    {
        suelo = GetComponent<BoxCollider2D>();
        dibujo = GetComponent<SpriteRenderer>();
        colorVisible = dibujo.color;
    }

    private void Start()
    {
        Invoke(nameof(Ocultar), tiempoVisible);
    }

    private void Ocultar()
    {
        // El contorno tenue avisa de dónde reaparecerá la plataforma.
        suelo.enabled = false;
        dibujo.color = new Color(colorVisible.r, colorVisible.g, colorVisible.b, 0.18f);
        Invoke(nameof(Mostrar), tiempoOculta);
    }

    private void Mostrar()
    {
        suelo.enabled = true;
        dibujo.color = colorVisible;
        Invoke(nameof(Ocultar), tiempoVisible);
    }
}
