using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
public class Timerjuego : MonoBehaviour
{
    public float tiempoRestante = 60f;
    [SerializeField] private TextMeshProUGUI TextoTimer;
    [SerializeField] private TextMeshProUGUI TextoGanar; // Para mostrar "¡Perdiste!"
    [SerializeField] private AudioSource musicaFondo; // 🎵 Para detener música

    private bool juegoTerminado = false;

    void Start()
    {
        // Inicializa el texto si está asignado
        if (TextoTimer != null)
            TextoTimer.text = "Tiempo: " + Mathf.Ceil(tiempoRestante).ToString() + "s";
    }

    void Update()
    {
        if (juegoTerminado || TextoTimer == null) return;

        tiempoRestante -= Time.deltaTime;

        TextoTimer.text = "Tiempo: " + Mathf.Ceil(tiempoRestante).ToString() + "s";

        // Cambiar a rojo cuando quedan 10 segundos
        if (tiempoRestante <= 10f)
            TextoTimer.color = Color.red;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            FinDelJuego();
        }
    }

    public void DetenerTiempoPorVictoria()
    {
        juegoTerminado = true;
    }

    void FinDelJuego()
    {
        juegoTerminado = true;

        // Mostrar mensaje de derrota
        if (TextoGanar != null)
            TextoGanar.text = "Perdiste.";

        // Detener música si existe
        if (musicaFondo != null && musicaFondo.isPlaying)
            musicaFondo.Stop();

        // Detener movimiento de todo
        Time.timeScale = 0f;

        Debug.Log("Tiempo terminado. Volviendo al menú en 5 segundos...");

        // Volver al menú después de 5 segundos (usamos tiempo real porque Time.timeScale = 0)
        StartCoroutine(VolverAlMenuDespues(5f));
    }

    IEnumerator VolverAlMenuDespues(float segundos)
    {
        yield return new WaitForSecondsRealtime(segundos);
        Time.timeScale = 1f; // restaurar el tiempo antes de cambiar de escena
        SceneManager.LoadScene("MenuPrincipal");
    }
}
