using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    // Cargar la escena del juego
    public void Jugar()
    {
        SceneManager.LoadScene("Scenejuego");
    }

    // Cargar la escena de opciones
    public void Opciones()
    {
        SceneManager.LoadScene("Opciones");
    }

    // Salir del juego (funciona en compilado, no en editor)
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
