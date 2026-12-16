using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaMovil : MonoBehaviour
{
    [SerializeField] private Transform puntoA;
    [SerializeField] private Transform puntoIntermedio;
    [SerializeField] private Transform puntoB;
    [SerializeField, Min(0f)] private float velocidad = 2f;
    [SerializeField, Min(0f)] private float segundosParada = 1.3f;

    private Rigidbody2D fisica;
    private Transform destino;
    private bool haciaB = true;
    private float horaSalida;

    public Vector2 Velocidad { get; private set; }

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (puntoA == null || puntoB == null)
        {
            Debug.LogError("Asigna el punto A y el punto B a la plataforma móvil", this);
            return;
        }

        fisica.position = puntoA.position;
        destino = puntoIntermedio != null ? puntoIntermedio : puntoB;
        horaSalida = Time.time + segundosParada;
    }

    private void FixedUpdate()
    {
        if (destino == null || Time.time < horaSalida)
            return;

        if (Vector2.Distance(fisica.position, destino.position) < 0.001f)
        {
            // Después de la parada intermedia, continúa en el mismo sentido.
            if (destino == puntoIntermedio)
                destino = haciaB ? puntoB : puntoA;
            else
            {
                haciaB = destino == puntoA;
                destino = puntoIntermedio != null ? puntoIntermedio : (haciaB ? puntoB : puntoA);
            }

            Velocidad = Vector2.zero;
            horaSalida = Time.time + segundosParada;
            return;
        }

        Vector2 siguiente = Vector2.MoveTowards(fisica.position, destino.position, velocidad * Time.fixedDeltaTime);
        Velocidad = (siguiente - fisica.position) / Time.fixedDeltaTime;
        fisica.MovePosition(siguiente);
    }

    private void OnDrawGizmos()
    {
        if (puntoA == null || puntoB == null)
            return;

        Gizmos.color = Color.yellow;
        if (puntoIntermedio == null)
        {
            Gizmos.DrawLine(puntoA.position, puntoB.position);
            return;
        }

        Gizmos.DrawLine(puntoA.position, puntoIntermedio.position);
        Gizmos.DrawLine(puntoIntermedio.position, puntoB.position);
    }
}
