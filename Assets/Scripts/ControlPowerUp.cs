using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private int cantidad = 2;
    [SerializeField] private AudioClip recogerSonido;
    // Start is called once before the first execution of Update after the MonoBehaviour

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (!gameObject.activeSelf || !collision.CompareTag("Player")) return;

        
        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            bool esUltimo = GameObject.FindGameObjectsWithTag("PowerUp").Length == 1;

            // Deja de contar en el HUD aunque Unity lo destruya al terminar el fotograma.
            gameObject.SetActive(false);
            jugador.IncrementarPuntos(cantidad);

            // DatosJuego se conserva al pasar a FinNivel, así el último sonido puede terminar de oírse.
            ControlDatosJuego datosJuego = ControlDatosJuego.Instancia;
            AudioSource audioRecogida = datosJuego != null ? datosJuego.GetComponent<AudioSource>() : null;
            if (audioRecogida == null)
                audioRecogida = jugador.GetComponent<AudioSource>();

            if (recogerSonido != null && audioRecogida != null)
                audioRecogida.PlayOneShot(recogerSonido);
            Destroy(gameObject);

            if (esUltimo)
                jugador.Victoria();
        }
        else
        {
            Debug.LogError("El objeto Player necesita un componente movimiento jugador");
        }
    }
}
