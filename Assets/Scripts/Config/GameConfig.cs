using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Única fuente de verdad del juego: identidad, textos, tema, capítulos y escenas.
/// El menú y la selección de capítulos se construyen solos desde este asset.
/// Se edita desde LUCID > Panel de control.
/// </summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "LUCID/Configuración del juego")]
public class GameConfig : ScriptableObject
{
    [Header("Identidad")]
    public string titulo = "LUCID";
    public string subtitulo = "un sueño que no querés dejar";
    public string version = "v1.0";
    public string estudio = "LUCID · 2026";

    [TextArea(2, 4)]
    public string avisoContenido = "Este juego trata sobre depresión, aislamiento y la dificultad de despertar. No muestra autolesiones. Si necesitás ayuda, hablá con alguien de confianza.";

    [Header("Textos del menú")]
    public string textoContinuar = "Continuar";
    public string textoNuevaPartida = "Nueva partida";
    public string textoCapitulos = "Capítulos";
    public string textoAjustes = "Ajustes";
    public string textoSalir = "Salir";

    [TextArea(2, 3)]
    public string textoConfirmarNuevaPartida = "Ya hay una partida en curso. ¿Empezar de nuevo?";

    [Header("Selección de capítulos")]
    public string tituloSeleccion = "Elegí un capítulo";
    public string subtituloSeleccion = "cada puerta es una parte de vos";

    [Header("Pantallas")]
    public string tituloAjustes = "Ajustes";
    public string subtituloAjustes = "sonido y pantalla";

    public string tituloPausa = "Pausa";
    public string subtituloPausa = "el sueño puede esperar";
    public string textoReanudar = "Reanudar";
    public string textoReiniciar = "Reiniciar";
    public string textoElegirNivel = "Elegir nivel";
    public string textoMenu = "Menú";
    public string textoSalirJuego = "Salir del juego";

    public string tituloGameOver = "El sueño te absorbió";
    public string subtituloGameOver = "no todo sueño se puede despertar";
    public string textoReintentar = "Reintentar";

    [Header("Tema")]
    public ThemeConfig tema;

    [Header("Capítulos")]
    public List<ChapterDefinition> capitulos = new List<ChapterDefinition>();

    [Header("Escenas del sistema")]
    public string escenaMenu = "Menu";
    public string escenaSeleccion = "SeleccionNivel";
    public string escenaAjustes = "Ajustes";
    public string escenaGameOver = "GameOver";

    [Tooltip("Opcional. Si está vacío, Nueva partida arranca en el primer capítulo.")]
    public string escenaPrologo = "";

    [Tooltip("Opcional. Si está vacío, el final vuelve al menú.")]
    public string escenaEpilogo = "";

    public ChapterDefinition PrimerCapitulo
    {
        get { return capitulos != null && capitulos.Count > 0 ? capitulos[0] : null; }
    }

    public ChapterDefinition CapituloPorId(string id)
    {
        if (capitulos == null || string.IsNullOrEmpty(id))
            return null;

        for (int i = 0; i < capitulos.Count; i++)
        {
            if (capitulos[i] != null && capitulos[i].id == id)
                return capitulos[i];
        }

        return null;
    }

    public ChapterDefinition CapituloPorEscena(string escena)
    {
        if (capitulos == null || string.IsNullOrEmpty(escena))
            return null;

        for (int i = 0; i < capitulos.Count; i++)
        {
            if (capitulos[i] != null &&
                string.Equals(capitulos[i].escena, escena, StringComparison.OrdinalIgnoreCase))
                return capitulos[i];
        }

        return null;
    }

    public int IndiceDe(ChapterDefinition capitulo)
    {
        if (capitulos == null || capitulo == null)
            return -1;

        return capitulos.IndexOf(capitulo);
    }

    public ChapterDefinition SiguienteDe(ChapterDefinition actual)
    {
        if (actual == null || capitulos == null)
            return null;

        if (actual.siguiente != null && capitulos.Contains(actual.siguiente))
            return actual.siguiente;

        int indice = IndiceDe(actual);
        if (indice >= 0 && indice + 1 < capitulos.Count)
            return capitulos[indice + 1];

        return null;
    }
}
