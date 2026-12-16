using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ZonaEmboscada : MonoBehaviour
{
    [SerializeField] private ControlEnemigo movimientoEnemigo;
    [SerializeField] private SpriteRenderer dibujoEnemigo;
    [SerializeField] private Collider2D colisionEnemigo;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (!colision.CompareTag("Player"))
            return;

        if (movimientoEnemigo == null || dibujoEnemigo == null || colisionEnemigo == null)
            return;

        // Estos componentes empiezan desmarcados en el Inspector.
        dibujoEnemigo.enabled = true;
        colisionEnemigo.enabled = true;
        movimientoEnemigo.enabled = true;
        GetComponent<BoxCollider2D>().enabled = false;
    }
}
