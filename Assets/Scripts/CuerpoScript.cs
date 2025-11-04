using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuerpoScript : MonoBehaviour
{

    public PlayerScript jugador;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D c1)
    {
        if (c1.tag == "moneda")
        {
            jugador.monedas++;
            Debug.Log("Monedas: " + jugador.monedas);
        }
        if (c1.tag == "regalo")
        {
            jugador.regalos++;
            Debug.Log("Regalos: " + jugador.regalos);
        }
        if (c1.tag == "enemigo")
        {
            jugador.vidas --;
            jugador.transform.position = new Vector3(jugador.puntoInicio.position.x,jugador.puntoInicio.position.y,jugador.puntoInicio.position.z);
            Debug.Log("Vidas: " + jugador.vidas);
        }
    }
}
