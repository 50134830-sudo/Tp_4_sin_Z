using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ej3_SelectorDeEdad : MonoBehaviour
{
    public int num1;
    // Start is called before the first frame update
    void Start()
    {
        if (num1 > 1900 && num1 < 2027) {
            Debug.Log ("Gracias");
        }
        else {
            Debug.Log ("Fecha no valida");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
