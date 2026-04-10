using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ej1_PsitivoONegativo : MonoBehaviour

{
    public int num1;
    // Start is called before the first frame update
    void Start()
    {
        if (num1 > 0){
            Debug.Log ("Es positivo");
        }
        else if (num1 < 0){
            Debug.Log ("Es negativo");
        }
        else {
            Debug.Log ("Es 0");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
