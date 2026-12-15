using UnityEngine;

public class ControlDatosJuego : MonoBehaviour
{
    public static ControlDatosJuego Instancia
    { get;  private set; }

    private int puntuacion;
    private bool haGanado;

    public int Puntuacion => puntuacion;
    public bool HaGanado => haGanado;
    public bool TieneResultado { get; private set; }
    public bool TiempoAgotado { get; private set; }

    private void Awake()
    {
        if(Instancia!=null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ReiniciarPartida()
    {
        puntuacion = 0;
        haGanado = false;
        TieneResultado = false;
        TiempoAgotado = false;
    }

    public void GuardarResultado(bool gano, int puntos, bool tiempoAgotado = false)
    {
        haGanado = gano;
        puntuacion = gano ? puntos : 0;
        TiempoAgotado = tiempoAgotado;
        TieneResultado = true;
    }
}
