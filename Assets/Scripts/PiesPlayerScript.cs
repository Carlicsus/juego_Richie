using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PiesPlayerScript : MonoBehaviour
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
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ("plataforma"))
        {
            jugador.tocaSuelo = true;
        }
        if (collision.tag == "calacas")
        {
            jugador.vidas--;
            jugador.transform.position = new Vector3(jugador.puntoInicio.position.x,jugador.puntoInicio.position.y,jugador.puntoInicio.position.z);
            Debug.Log("Vidas: " + jugador.vidas);

        }
    }
}
