using UnityEngine;
using UnityEngine.SceneManagement;

public class OpcionesMenu : MonoBehaviour
{
    public void Volver()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}
