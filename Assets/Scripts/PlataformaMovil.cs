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
    private Transform[] paradas;
    private int paradaSiguiente = 1;
    private int sentido = 1;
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
            enabled = false;
            return;
        }

        // Si hay parada intermedia, el ascensor para en ella al subir y al bajar.
        paradas = puntoIntermedio == null
            ? new[] { puntoA, puntoB }
            : new[] { puntoA, puntoIntermedio, puntoB };
        fisica.position = puntoA.position;
        horaSalida = Time.time + segundosParada;
    }

    private void FixedUpdate()
    {
        if (Time.time < horaSalida)
            return;

        Vector2 destino = paradas[paradaSiguiente].position;
        if (Vector2.Distance(fisica.position, destino) < 0.001f)
        {
            // Al llegar a un extremo, recorre las mismas paradas en sentido contrario.
            if (paradaSiguiente == 0 || paradaSiguiente == paradas.Length - 1)
                sentido = -sentido;

            paradaSiguiente += sentido;
            Velocidad = Vector2.zero;
            horaSalida = Time.time + segundosParada;
            return;
        }

        Vector2 siguiente = Vector2.MoveTowards(fisica.position, destino, velocidad * Time.fixedDeltaTime);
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
