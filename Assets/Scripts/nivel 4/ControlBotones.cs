using UnityEngine;
using UnityEngine.Events;

public class ControlBotones : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private int botonesNecesarios = 3;

    [Header("Evento final")]
    [SerializeField] private UnityEvent alCompletar;

    private int botonesActivados = 0;
    private bool completado = false;

    // Este metodo sera llamado por cada boton
    public void RegistrarBoton()
    {
        if (completado)
            return;

        botonesActivados++;

        Debug.Log("Botones activados: " + botonesActivados +
                  " / " + botonesNecesarios);

        // Comprobar si ya se activaron todos
        if (botonesActivados >= botonesNecesarios)
        {
            Completado();
        }
    }

    private void Completado()
    {
        completado = true;

        Debug.Log("Todos los botones han sido activados.");

        // Ejecutar el evento final
        alCompletar.Invoke();
    }

    // Reiniciar el sistema
    public void Reiniciar()
    {
        botonesActivados = 0;
        completado = false;

        Debug.Log("Sistema de botones reiniciado.");
    }
}