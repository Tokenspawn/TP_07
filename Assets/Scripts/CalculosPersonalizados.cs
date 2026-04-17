using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
    public float numero1 = 15.1f;
    public float numero2 = 18.3f;
    public float respuesta;

    void Start()
    {
        respuesta = numero1 + numero2;
        Debug.Log("El resultado de la suma entre " + numero1 + " y " + numero2 + " es: " + respuesta);

        respuesta = numero1 - numero2;
        Debug.Log("El resultado de la resta entre " + numero1 + " y " + numero2 + " es: " + respuesta);

        respuesta = numero1 * numero2;
        Debug.Log("El resultado de la multiplicación entre " + numero1 + " y " + numero2 + " es: " + respuesta);

        respuesta = numero1 / numero2;
        Debug.Log("El resultado de la división entre " + numero1 + " y " + numero2 + " es: " + respuesta);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}