using UnityEngine;
using UnityEngine.Events;

public class BotonContacto : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private string etiquetaJugador = "Jugador";
    [SerializeField] private bool activarUnaSolaVez = true;

    [Header("Evento de activacion")]
    [SerializeField] private UnityEvent alActivarse;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Color colorNormal = Color.white;
    [SerializeField] private Color colorActivado = Color.green;

    private bool activado = false;

    private void Awake()
    {
        if (sprite == null)
            sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.color = colorNormal;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Comprobar si el objeto que toca el boton es el jugador
        if (!other.CompareTag(etiquetaJugador))
            return;

        // Si ya fue activado y solo puede activarse una vez
        if (activarUnaSolaVez && activado)
            return;

        Activar();
    }

    public void Activar()
    {
        if (activarUnaSolaVez && activado)
            return;

        activado = true;

        Debug.Log("Boton activado: " + gameObject.name);

        // Cambiar su color visual
        if (sprite != null)
            sprite.color = colorActivado;

        // Ejecutar los eventos configurados en el Inspector
        alActivarse.Invoke();
    }

    public void Desactivar()
    {
        activado = false;

        if (sprite != null)
            sprite.color = colorNormal;
    }
}