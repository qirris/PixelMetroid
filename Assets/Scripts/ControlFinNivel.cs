using TMPro;
using UnityEngine;

public class ControlFinNivel : MonoBehaviour
{
    [SerializeField] private TMP_Text mensajeFinal;

    private void Start()
    {
        // El resultado se guarda en DatosJuego al terminar el nivel.
        ControlDatosJuego datos = ControlDatosJuego.Instancia;
        if (datos == null || !datos.TieneResultado)
        {
            mensajeFinal.text = "Resultado final";
            return;
        }

        if (datos.HaGanado)
        {
            mensajeFinal.text = "¡Has ganado!\nPuntuación: " + datos.Puntuacion;
            return;
        }

        mensajeFinal.text = datos.TiempoAgotado
            ? "Has perdido\nSe acabó el tiempo."
            : "Has perdido\nTe has quedado sin vidas.";
    }
}
