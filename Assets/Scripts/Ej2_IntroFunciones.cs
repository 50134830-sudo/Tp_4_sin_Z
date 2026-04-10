using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ej2_IntroFunciones : MonoBehaviour
{
    public string mensajeDeVinevenida;
    // Start is called before the first frame update
    void Start()
    {
        if (mensajeDeVinevenida == "TIC2026") {
            Debug.Log ("Vienvendo");
        }
        else {
            Debug.Log ("No Valido");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
