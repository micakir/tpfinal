using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{

    // encontrar todos los objetos con tag "pared"
    // agregar objetos a un array paredes
    // al iniciar la escena se tienen que desactivar todos los objetos del array

    //agregar a un array de tipo Pared todos los elementos de la escena que tengan ese script
    //asignar a la propiedad del script que definieron un valor aleatorio entre un minimo y un maximo cualquiera
    //agregar elemenos a los arrays debe hacerse antes de desactivarlos

    public GameObject[] paredes;
    public ParedesScript[] scriptpared;

    // Start is called before the first frame update
    void Start()
    {
        paredes = GameObject.FindGameObjectsWithTag("Pared");
        scriptpared = FindObjectsOfType<ParedesScript>();
        
        for (int i=0; i<scriptpared.Length; i++)
        {
            scriptpared[i].belleza = Random.Range(1,11);
        }
        
        for (int i=0; i<paredes.Length; i++)
        {
           paredes[i].SetActive(false);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
