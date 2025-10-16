using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    public Vector3 puntoA;
    public Vector3 puntoB;
    public float velocidad = 2f;

    private bool haciaB = true;

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            haciaB ? puntoB : puntoA,
            velocidad * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, puntoB) < 0.1f)
            haciaB = false;
        else if (Vector3.Distance(transform.position, puntoA) < 0.1f)
            haciaB = true;
    }
}
