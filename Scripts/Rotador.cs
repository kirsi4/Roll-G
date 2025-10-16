using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Rotador : MonoBehaviour
{
    // Se ejecuta al iniciar el juego
    void Start()
    {
    }

    // Se ejecuta una vez por frame
    void Update()
    {
        // Rota el objeto en los ejes X, Y y Z a diferentes velocidades
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }
}
