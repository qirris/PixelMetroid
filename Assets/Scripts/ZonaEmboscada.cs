using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ZonaEmboscada : MonoBehaviour
{
    [SerializeField] private GameObject prefabEnemigo;
    [SerializeField] private Transform puntoAparicion;
    private bool activada;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (activada || !colision.CompareTag("Player") || prefabEnemigo == null || puntoAparicion == null)
            return;

        // Al pasar el jugador aparece una copia del enemigo en el punto marcado.
        activada = true;
        Instantiate(prefabEnemigo, puntoAparicion.position, puntoAparicion.rotation);
        Destroy(gameObject);
    }
}
