using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemigoSeguidor : MonoBehaviour
{
    public Transform jugador;
    public float velocidad = 3f;
    public bool reiniciarAlAtrapar = true;

    void Update()
    {
        if (jugador == null) return;

        // Movimiento hacia el jugador
        transform.position = Vector3.MoveTowards(
            transform.position,
            jugador.position,
            velocidad * Time.deltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (reiniciarAlAtrapar)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
