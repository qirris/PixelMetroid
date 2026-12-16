using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private int cantidad = 2;
    [SerializeField] private AudioClip recogerSonido;
    private bool recogido;

    private void OnTriggerEnter2D(Collider2D colision)
    {
        if (recogido || !colision.CompareTag("Player"))
            return;

        if (colision.TryGetComponent(out MovimientoJugador jugador))
        {
            // Una variable evita contar el mismo objeto dos veces antes de destruirlo.
            recogido = true;
            ControlDatosJuego datosJuego = ControlDatosJuego.Instancia;
            AudioSource audioRecogida = datosJuego != null ? datosJuego.GetComponent<AudioSource>() : null;
            if (audioRecogida == null)
                audioRecogida = jugador.GetComponent<AudioSource>();

            if (recogerSonido != null && audioRecogida != null)
                audioRecogida.PlayOneShot(recogerSonido);

            Destroy(gameObject);
            jugador.RecogerPowerUp(cantidad);
        }
    }
}
