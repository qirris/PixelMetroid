using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ZonaEmboscada : MonoBehaviour
{
    [SerializeField] private GameObject enemigo;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (!colision.CompareTag("Player") || enemigo == null)
            return;

        // El enemigo empieza desactivado y entra en escena al acercarse el jugador.
        enemigo.SetActive(true);
        GetComponent<BoxCollider2D>().enabled = false;
    }
}
