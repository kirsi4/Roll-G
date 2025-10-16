using UnityEngine;

public class PlataformaSaltarina : MonoBehaviour
{
    public float fuerzaSalto = 10f; // qué tan fuerte impulsa

    void OnCollisionEnter(Collision collision)
    {
        // Verifica si el objeto que cayó es el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Aplica una fuerza hacia arriba
                rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            }
        }
    }
}
