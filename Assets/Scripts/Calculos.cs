using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos : MonoBehaviour
{
    public int num1 = 18;
    public int num2 = 15;
    public int resultado;

    void Start()
    {
        resultado = num1 + num2;
        Debug.Log("El resultado es " + resultado);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}