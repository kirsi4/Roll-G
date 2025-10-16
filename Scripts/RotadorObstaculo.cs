using UnityEngine;

public class RotadorObstaculo : MonoBehaviour
{
    public Vector3 velocidadRotacion = new Vector3(0, 150, 0);

    void Update()
    {
        transform.Rotate(velocidadRotacion * Time.deltaTime);
    }
}
