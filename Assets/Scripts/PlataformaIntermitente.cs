using UnityEngine;

public class PlataformaIntermitente : MonoBehaviour
{
    [SerializeField] private GameObject superficie;
    [SerializeField] private GameObject prefabSuperficie;
    [SerializeField, Min(0.1f)] private float tiempoVisible = 3.2f;
    [SerializeField, Min(0.1f)] private float tiempoOculta = 1.4f;

    private float horaCambio;

    private void Start()
    {
        horaCambio = Time.time + tiempoVisible;
    }

    private void Update()
    {
        if (Time.time < horaCambio)
            return;

        // El dibujo transparente del fondo indica dónde se regenerará la superficie.
        if (superficie != null)
        {
            Destroy(superficie);
            superficie = null;
            horaCambio = Time.time + tiempoOculta;
        }
        else
        {
            superficie = Instantiate(prefabSuperficie, transform);
            horaCambio = Time.time + tiempoVisible;
        }
    }
}
