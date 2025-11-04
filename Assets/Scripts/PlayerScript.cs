using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float velocidad = 0;
    public Rigidbody2D jugador;
    public float horizontal = 0;
    public float fuerzaSalto = 0;
    public int monedas = 0;
    public int regalos = 0;
    public bool tocaSuelo = false;
    public int vidas = 3;
    public bool voltearJugador = false;
    public Transform puntoInicio;
    // Start is called before the first frame update
    void Start()
    {
        puntoInicio = GameObject.Find("puntoInicio").transform;
        jugador = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        velocidad = 0;
        if (Input.GetKey("d") || Input.GetKey("right"))
        {
            avanzarDerecha();
        }
        if (Input.GetKey("a") || Input.GetKey("left"))
        {
            avanzarIzquierda();
        }
        if (Input.GetKeyDown("w") || Input.GetKey("up"))
        {
            Salto();
        }
    }
    public void avanzarDerecha()
    {
        velocidad = 2.0f;
        horizontal = 1.0f;
        jugador.velocity = new Vector2(horizontal * velocidad, jugador.velocity.y);

        if (voltearJugador)
        {
            voltearJugador = !voltearJugador;
            voltear();
        }
    }
    public void avanzarIzquierda()
    {
        velocidad = 3.0f;
        horizontal = -1.0f;
        jugador.velocity = new Vector2(horizontal * velocidad, jugador.velocity.y);
        if (!voltearJugador)
        {
            voltearJugador = !voltearJugador;
            voltear();
        }
    }
    public void Salto()
    {
        if (tocaSuelo)
        {
            tocaSuelo = false;
            fuerzaSalto = 7;
            jugador.AddForce(new Vector2(0, fuerzaSalto), ForceMode2D.Impulse);
        }
    }
    public void voltear()
    {
        Vector3 LaEscala = transform.localScale;
        LaEscala.x *= -1;
        transform.localScale = LaEscala;
    }

    
}
