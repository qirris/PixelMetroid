using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlMenu : MonoBehaviour
{

    public void Jugar()
    {
        SceneManager.LoadScene("Nivel1");
    }

    public void VerCreditos()
    {
        SceneManager.LoadScene("Creditos");
    }

    public void volverAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void Salir()
    {
#if UNITY_EDITOR
        // El boton detiene el modo Play cuando probamos el juego en Unity.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }


}
