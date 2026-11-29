
using UnityEngine;

public class ImanNostalgia : MonoBehaviour
{
    [Header("Atraccion")]
    [SerializeField] private float radioAtraccion = 5f;

    [SerializeField] private float fuerzaAtraccion = 15f;

    [SerializeField] private float fuerzaMaxima = 25f;


    [Header("Resistencia al vuelo")]
    [SerializeField] private bool reducirVuelo = true;

    [SerializeField] private float resistenciaVuelo = 8f;

    [SerializeField] private float resistenciaMaxima = 20f;


    [Header("Control")]
    [SerializeField] private bool atraerJugador = true;

    [SerializeField] private bool mostrarRadio = true;


    [Header("Jugador")]
    [SerializeField] private string etiquetaJugador = "Jugador";


    private Transform jugador;

    private Rigidbody2D rbJugador;


    private void Start()
    {
        // Buscar al jugador
        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag(etiquetaJugador);


        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;

            rbJugador =
                objetoJugador.GetComponent<Rigidbody2D>();
        }
        else
        {
            Debug.LogWarning(
                "ImanNostalgia: No se encontro un objeto con tag Jugador."
            );
        }


        if (rbJugador == null && jugador != null)
        {
            Debug.LogWarning(
                "ImanNostalgia: El jugador no tiene Rigidbody2D."
            );
        }
    }


    private void FixedUpdate()
    {
        if (!atraerJugador)
            return;


        if (jugador == null || rbJugador == null)
            return;


        // Distancia entre el jugador y el iman
        Vector2 posicionIman = transform.position;

        Vector2 posicionJugador = rbJugador.position;


        Vector2 direccion =
            posicionIman - posicionJugador;


        float distancia = direccion.magnitude;


        // Comprobar si esta dentro del radio
        if (distancia > radioAtraccion)
            return;


        // Evitar errores cuando estan
        // practicamente en la misma posicion
        if (distancia < 0.05f)
            return;


        // Direccion hacia el iman
        direccion.Normalize();


        // =====================================
        // ATRACCION
        // =====================================

        // Cuanto mas cerca, mayor atraccion
        float intensidad = 1f -
            (distancia / radioAtraccion);


        intensidad = Mathf.Clamp01(intensidad);


        // Fuerza de atraccion
        float fuerza = fuerzaAtraccion *
            intensidad;


        fuerza = Mathf.Clamp(
            fuerza,
            0f,
            fuerzaMaxima
        );


        // Aplicar fuerza hacia el iman
        rbJugador.AddForce(
            direccion * fuerza,
            ForceMode2D.Force
        );


        // =====================================
        // RESISTENCIA AL VUELO
        // =====================================

        if (!reducirVuelo)
            return;


        // Velocidad actual del jugador
        Vector2 velocidad =
            rbJugador.linearVelocity;


        // Comprobar cuanto se mueve
        // en direccion contraria al iman.
        float velocidadAlejandose =
            Vector2.Dot(velocidad, -direccion);


        // Si se aleja del iman,
        // aplicar resistencia.
        if (velocidadAlejandose > 0f)
        {
            float resistencia =
                velocidadAlejandose *
                resistenciaVuelo *
                intensidad;


            resistencia = Mathf.Clamp(
                resistencia,
                0f,
                resistenciaMaxima
            );


            // Fuerza contraria al movimiento
            rbJugador.AddForce(
                direccion * resistencia,
                ForceMode2D.Force
            );
        }
    }


    private void OnDrawGizmosSelected()
    {
        if (!mostrarRadio)
            return;


        Gizmos.color = Color.cyan;


        Gizmos.DrawWireSphere(
            transform.position,
            radioAtraccion
        );
    }
}
