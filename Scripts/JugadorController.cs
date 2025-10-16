using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class JugadorController : MonoBehaviour
{
    private Rigidbody rb;
    private int contador;

    public TextMeshProUGUI textoContador;
    public TextMeshProUGUI textoGanar;
    private Timerjuego temporizadorScript;
    public float velocidad;

    public AudioClip sonidoCubo;
    public AudioSource musicaFondo;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        contador = 0;
        SetTextoContador();
        textoGanar.text = "";
    }

    void FixedUpdate()
    {
        float movimientoH = Input.GetAxis("Horizontal");
        float movimientoV = Input.GetAxis("Vertical");

        Vector3 movimiento = new Vector3(movimientoH, 0.0f, movimientoV);
        rb.AddForce(movimiento * velocidad);
    }

    void OnTriggerEnter(Collider other)
    {
        // 🧱 Coleccionables normales
        if (other.gameObject.CompareTag("Coleccionable"))
        {
            other.gameObject.SetActive(false);
            contador++;
            SetTextoContador();

            if (sonidoCubo != null)
                AudioSource.PlayClipAtPoint(sonidoCubo, transform.position);
        }

        // 🔵 Anillos especiales
        if (other.gameObject.CompareTag("Anillo"))
        {
            other.gameObject.SetActive(false);
            contador++;
            SetTextoContador();

            // Apagar música ambiental
            if (musicaFondo != null && musicaFondo.isPlaying)
                musicaFondo.Stop();
        }
    }

    void SetTextoContador()
    {
        textoContador.text = "Contador: " + contador.ToString();

        if (contador >= 12)
        {
            textoGanar.text = "¡Ganaste!";
            Debug.Log("Jugador ha ganado: cargando siguiente nivel...");

            if (temporizadorScript != null)
                temporizadorScript.DetenerTiempoPorVictoria();

            StartCoroutine(CargarSiguienteNivel());
        }
    }

    IEnumerator CargarSiguienteNivel()
    {
        yield return new WaitForSeconds(5f); // ⏱ Espera 5 segundos antes de avanzar

        int nivelActual = SceneManager.GetActiveScene().buildIndex;
        int siguienteNivel = nivelActual + 1;

        // Si hay más niveles configurados en el Build Settings
        if (siguienteNivel < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log($"Cargando siguiente nivel: índice {siguienteNivel}");
            SceneManager.LoadScene(siguienteNivel);
        }
        else
        {
            // Si no hay más, vuelve al menú principal (índice 0)
            Debug.Log("No hay más niveles. Volviendo al menú principal.");
            SceneManager.LoadScene(0);
        }
    }
}
