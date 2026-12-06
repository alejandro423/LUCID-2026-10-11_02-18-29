using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Construye el menú principal desde GameConfig y ThemeConfig.
/// No hay textos ni botones hardcodeados en la escena.
/// </summary>
public class MenuController : MonoBehaviour
{
    private Canvas canvas;
    private CanvasGroup grupo;
    private GameConfig config;

    private void Start()
    {
        AjustesGuardados.Aplicar();

        config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        if (config == null)
        {
            Debug.LogError("MenuController: falta la configuración. Usá LUCID > 1. Crear o reparar configuración.");
            return;
        }

        canvas = Object.FindFirstObjectByType<Canvas>();

        if (canvas == null)
            canvas = MinimalUI.Canvas(transform, "CanvasMenu", 100);

        Limpiar();
        Construir();
        StartCoroutine(FadeIn());
    }

    private void Limpiar()
    {
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            GameObject hijo = canvas.transform.GetChild(i).gameObject;
            hijo.SetActive(false);
            Destroy(hijo);
        }
    }

    private void Construir()
    {
        ThemeConfig tema = config.tema != null ? config.tema : MinimalUI.Tema;

        Image fondo = MinimalUI.Imagen(canvas.transform, "Fondo", tema.fondo, true);
        MinimalUI.Estirar(fondo.rectTransform);

        Image luna = MinimalUI.Circulo(
            canvas.transform,
            "Luz",
            new Color(tema.acento.r, tema.acento.g, tema.acento.b, 0.10f),
            460f
        );
        MinimalUI.Colocar(
            luna.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-300f, -230f),
            new Vector2(460f, 460f)
        );

        Image anilloExterior = MinimalUI.Anillo(
            canvas.transform,
            "AnilloExterior",
            new Color(tema.acento.r, tema.acento.g, tema.acento.b, 0.07f),
            600f
        );
        MinimalUI.Colocar(
            anilloExterior.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-300f, -230f),
            new Vector2(600f, 600f)
        );

        Image anilloInterior = MinimalUI.Anillo(
            canvas.transform,
            "AnilloInterior",
            new Color(tema.acento.r, tema.acento.g, tema.acento.b, 0.10f),
            520f
        );
        MinimalUI.Colocar(
            anilloInterior.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-300f, -230f),
            new Vector2(520f, 520f)
        );

        MinimalUI.Estrellas(
            canvas.transform,
            38,
            new Color(tema.texto.r, tema.texto.g, tema.texto.b, 0.22f),
            1800f,
            900f,
            731
        );

        MinimalUI.Lineas(
            canvas.transform,
            5,
            new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.18f),
            1700f,
            800f,
            913
        );

        Image linea = MinimalUI.Imagen(
            canvas.transform,
            "Linea",
            new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.35f)
        );
        MinimalUI.Colocar(
            linea.rectTransform,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 92f),
            new Vector2(1920f, 1f)
        );

        TextMeshProUGUI titulo = MinimalUI.Texto(
            canvas.transform,
            "Titulo",
            config.titulo,
            tema.tamanoTitulo,
            tema.texto,
            TextAlignmentOptions.Center
        );
        titulo.characterSpacing = 10f;
        MinimalUI.Colocar(
            titulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 330f),
            new Vector2(1200f, 150f)
        );

        TextMeshProUGUI subtitulo = MinimalUI.Texto(
            canvas.transform,
            "Subtitulo",
            config.subtitulo,
            tema.tamanoSubtitulo,
            tema.textoSecundario,
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            subtitulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 245f),
            new Vector2(1000f, 40f)
        );

        Image divisor = MinimalUI.Imagen(
            canvas.transform,
            "Divisor",
            new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.45f)
        );
        MinimalUI.Colocar(
            divisor.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 210f),
            new Vector2(360f, 1f)
        );

        bool hayPartida = ProgressService.TienePartida;
        int cantidad = hayPartida ? 5 : 4;
        float alto = tema.altoBoton;
        float espacio = tema.espacioBoton;
        float alturaTotal = cantidad * alto + (cantidad - 1) * espacio;
        float altoPanel = alturaTotal + 90f;
        float y = alturaTotal * 0.5f - alto * 0.5f;

        Image panel = MinimalUI.Panel(
            canvas.transform,
            "PanelBotones",
            new Color(tema.panel.r, tema.panel.g, tema.panel.b, 0.94f),
            tema.borde,
            tema.grosorBorde
        );
        MinimalUI.Colocar(
            panel.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -105f),
            new Vector2(500f, altoPanel)
        );

        RectTransform contenido = MinimalUI.Rect(panel.transform, "Contenido");
        MinimalUI.Estirar(contenido);

        Button primero = null;

        if (hayPartida)
        {
            primero = CrearBoton(contenido, config.textoContinuar, y, true, Continuar);
            y -= alto + espacio;
        }

        Button nueva = CrearBoton(
            contenido,
            config.textoNuevaPartida,
            y,
            !hayPartida,
            NuevaPartida
        );

        if (primero == null)
            primero = nueva;

        y -= alto + espacio;

        CrearBoton(contenido, config.textoCapitulos, y, false, Capitulos);
        y -= alto + espacio;

        CrearBoton(contenido, config.textoAjustes, y, false, Ajustes);
        y -= alto + espacio;

        CrearBoton(contenido, config.textoSalir, y, false, Salir);

        TextMeshProUGUI pie = MinimalUI.Texto(
            canvas.transform,
            "Pie",
            config.estudio,
            tema.tamanoPie,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.65f),
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            pie.rectTransform,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 34f),
            new Vector2(700f, 28f)
        );

        TextMeshProUGUI version = MinimalUI.Texto(
            canvas.transform,
            "Version",
            config.version,
            tema.tamanoPie,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.55f),
            TextAlignmentOptions.Right
        );
        MinimalUI.Colocar(
            version.rectTransform,
            new Vector2(1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(-34f, 30f),
            new Vector2(160f, 24f)
        );

        if (EventSystem.current != null && primero != null)
            EventSystem.current.SetSelectedGameObject(primero.gameObject);
    }

    private Button CrearBoton(
        Transform padre,
        string etiqueta,
        float y,
        bool primario,
        UnityAction accion)
    {
        ThemeConfig tema = config.tema != null ? config.tema : MinimalUI.Tema;

        Button boton = MinimalUI.Boton(
            padre,
            "Boton" + etiqueta.Replace(" ", ""),
            etiqueta,
            new Vector2(tema.anchoBoton, tema.altoBoton),
            () =>
            {
                AudioManager.Clic();
                accion();
            },
            primario
        );

        MinimalUI.Colocar(
            boton.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, y),
            new Vector2(tema.anchoBoton, tema.altoBoton)
        );

        return boton;
    }

    private IEnumerator FadeIn()
    {
        grupo = canvas.GetComponent<CanvasGroup>();

        if (grupo == null)
            grupo = canvas.gameObject.AddComponent<CanvasGroup>();

        ThemeConfig tema = config.tema != null ? config.tema : MinimalUI.Tema;
        float duracion = Mathf.Max(0.01f, tema.duracionFade);
        float tiempo = 0f;

        grupo.alpha = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Clamp01(tiempo / duracion);
            yield return null;
        }

        grupo.alpha = 1f;
    }

    // ------------------------------------------------------------
    // Acciones
    // ------------------------------------------------------------

    public void Continuar()
    {
        if (GameFlow.Instancia != null)
            GameFlow.Instancia.Continuar();
    }

    public void NuevaPartida()
    {
        if (GameFlow.Instancia == null)
            return;

        if (ProgressService.TienePartida)
        {
            MostrarConfirmacion();
            return;
        }

        GameFlow.Instancia.NuevaPartida();
    }

    private void MostrarConfirmacion()
    {
        ThemeConfig tema = config.tema != null ? config.tema : MinimalUI.Tema;

        Image bloqueo = MinimalUI.Imagen(
            canvas.transform,
            "ConfirmacionFondo",
            new Color(0f, 0f, 0f, 0.78f),
            true
        );
        MinimalUI.Estirar(bloqueo.rectTransform);

        Image panel = MinimalUI.Panel(
            bloqueo.transform,
            "ConfirmacionPanel",
            tema.panel,
            tema.borde,
            tema.grosorBorde
        );
        MinimalUI.Colocar(
            panel.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(660f, 300f)
        );

        TextMeshProUGUI texto = MinimalUI.Texto(
            panel.transform,
            "Texto",
            config.textoConfirmarNuevaPartida,
            tema.tamanoCuerpo,
            tema.texto,
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            texto.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 45f),
            new Vector2(560f, 110f)
        );

        Button si = MinimalUI.Boton(
            panel.transform,
            "Si",
            "Sí, empezar",
            new Vector2(240f, 56f),
            () =>
            {
                AudioManager.Clic();
                Destroy(bloqueo.gameObject);
                GameFlow.Instancia.NuevaPartida();
            },
            true
        );
        MinimalUI.Colocar(
            si.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-130f, -80f),
            new Vector2(240f, 56f)
        );

        Button no = MinimalUI.Boton(
            panel.transform,
            "No",
            "Cancelar",
            new Vector2(240f, 56f),
            () =>
            {
                AudioManager.Clic();
                Destroy(bloqueo.gameObject);
            },
            false
        );
        MinimalUI.Colocar(
            no.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(130f, -80f),
            new Vector2(240f, 56f)
        );

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(si.gameObject);
    }

    public void Capitulos()
    {
        if (GameFlow.Instancia != null)
            GameFlow.Instancia.IrASeleccion();
    }

    public void Ajustes()
    {
        if (GameFlow.Instancia != null)
            GameFlow.Instancia.IrAAjustes();
    }

    public void Salir()
    {
        AudioManager.Clic();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    /// <summary>Compatibilidad con el botón viejo del menú.</summary>
    public void Jugar()
    {
        if (ProgressService.TienePartida)
            Continuar();
        else
            NuevaPartida();
    }
}
