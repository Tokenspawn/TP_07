using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DatosDelUsuario : MonoBehaviour
{
    public string nombre = "Pepito Alcachofa";
    public int Edad = 33;
    public float Estatura = 1.8f;
    public bool EsONoDonante = true;
    void Start()
    {
        Debug.Log("Mi nombre es "+ nombre +" tengo "+ Edad + " años, mido " + Estatura + " metros de altura y es " + EsONoDonante);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}