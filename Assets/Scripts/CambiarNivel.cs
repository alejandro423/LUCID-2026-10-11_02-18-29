using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarNivel : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private string nombreEscena = "Nivel 2";
    [SerializeField] private string mensaje = "";

    private bool cambiando = false;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (cambiando || !otro.CompareTag("Jugador"))
            return;

        cambiando = true;

        if (GameFlow.Instancia != null)
        {
            GameFlow.Instancia.CompletarCapituloActual();
            return;
        }

        TransicionEscena.Cargar(ResolverEscena(nombreEscena), ResolverMensaje());
    }

    private string ResolverMensaje()
    {
        if (!string.IsNullOrEmpty(mensaje))
            return mensaje;

        switch (SceneManager.GetActiveScene().name)
        {
            case "SampleScene":
                return "DESPERTAR COMPLETADO";
            case "Nostalgia":
                return "NOSTALGIA COMPLETADA";
            case "Mecanismos":
                return "MECANISMOS COMPLETADOS";
            case "Nivel 5":
                return "EL SUEÑO TERMINÓ";
            default:
                return "CAPÍTULO COMPLETADO";
        }
    }

    private static string ResolverEscena(string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
            return nombre;

        int total = SceneManager.sceneCountInBuildSettings;

        for (int i = 0; i < total; i++)
        {
            string ruta = SceneUtility.GetScenePathByBuildIndex(i);
            string nombreReal = System.IO.Path.GetFileNameWithoutExtension(ruta);

            if (string.Equals(nombreReal, nombre, StringComparison.OrdinalIgnoreCase))
                return nombreReal;
        }

        return nombre;
    }
}
