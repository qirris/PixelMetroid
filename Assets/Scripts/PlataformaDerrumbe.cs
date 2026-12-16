using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaDerrumbe : MonoBehaviour
{
    [SerializeField] private GameObject superficie;
    [SerializeField] private GameObject prefabSuperficie;
    [SerializeField, Min(0.1f)] private float tiempoAviso = 0.75f;
    [SerializeField, Min(0.1f)] private float tiempoRegenerar = 3f;
    [SerializeField] private float alturaParaPisar = 1.58f;
    [SerializeField] private Color colorAviso = Color.red;

    private bool pisada;
    private float horaCambio;

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (pisada || superficie == null || !colision.gameObject.CompareTag("Player"))
            return;

        // La plataforma avisa solo cuando el jugador está encima.
        if (colision.transform.position.y < transform.position.y + alturaParaPisar)
            return;

        superficie.GetComponent<SpriteRenderer>().color = colorAviso;
        pisada = true;
        horaCambio = Time.time + tiempoAviso;
    }

    private void Update()
    {
        if (!pisada || Time.time < horaCambio)
            return;

        if (superficie != null)
        {
            Destroy(superficie);
            superficie = null;
            horaCambio = Time.time + tiempoRegenerar;
        }
        else
        {
            superficie = Instantiate(prefabSuperficie, transform);
            pisada = false;
        }
    }
}
