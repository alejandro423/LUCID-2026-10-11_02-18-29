using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Única puerta de entrada y salida entre escenas. Los niveles no saben
/// a qué escena van: preguntan por el capítulo siguiente en GameConfig.
/// </summary>
public class GameFlow : MonoBehaviour
{
    public static GameFlow Instancia { get; private set; }

    public static bool MostrandoFinDeNivel { get; private set; }

    public GameConfig Config { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Crear()
    {
        if (Instancia != null)
            return;

        GameObject objeto = new GameObject("GameFlow");
        DontDestroyOnLoad(objeto);
        objeto.AddComponent<GameFlow>();
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        RecargarConfig();
        ProgressService.Cargar();
    }

    public void RecargarConfig()
    {
        Config = Resources.Load<GameConfig>("Config/GameConfig");

        if (Config == null)
            Debug.LogError("GameFlow: falta Assets/Resources/Config/GameConfig.asset. Usá LUCID > 1. Crear o reparar configuración.");
    }

    // ------------------------------------------------------------
    // Flujo principal
    // ------------------------------------------------------------

    public void NuevaPartida()
    {
        if (Config == null)
            return;

        ReiniciarTiempo();
        ProgressService.NuevaPartida(Config);

        if (!string.IsNullOrEmpty(Config.escenaPrologo))
        {
            StartCoroutine(CargarConFundido(Config.escenaPrologo, "PRÓLOGO", "antes de abrir los ojos"));
            return;
        }

        ChapterDefinition primero = Config.PrimerCapitulo;
        if (primero != null)
            CargarCapitulo(primero, true);
    }

    public void Continuar()
    {
        if (Config == null)
            return;

        ReiniciarTiempo();
        ChapterDefinition capitulo = ProgressService.CapituloActual(Config);

        if (capitulo == null)
        {
            NuevaPartida();
            return;
        }

        CargarCapitulo(capitulo, false);
    }

    public void CargarCapitulo(ChapterDefinition capitulo, bool mostrarIntro)
    {
        if (Config == null)
            return;

        if (capitulo == null || string.IsNullOrEmpty(capitulo.escena))
        {
            Debug.LogError("GameFlow: el capítulo no tiene escena asignada. Revisá el Panel de control.");
            return;
        }

        ReiniciarTiempo();

        ProgressService.Datos.capituloActualId = capitulo.id;
        ProgressService.Datos.escenaCheckpoint = "";
        ProgressService.Guardar();

        if (mostrarIntro && !string.IsNullOrEmpty(capitulo.textoIntro))
            StartCoroutine(CargarConTarjeta(capitulo));
        else
            StartCoroutine(CargarConFundido(
                capitulo.escena,
                "CAPÍTULO " + capitulo.numero.ToString("00"),
                capitulo.titulo
            ));
    }

    public void CompletarCapituloActual()
    {
        if (Config == null)
            return;

        string escenaActual = SceneManager.GetActiveScene().name;
        ChapterDefinition capitulo = Config.CapituloPorEscena(escenaActual);

        if (capitulo == null)
        {
            Debug.LogWarning("GameFlow: la escena '" + escenaActual + "' no está asociada a ningún capítulo.");
            IrASeleccion();
            return;
        }

        ProgressService.MarcarCompletado(capitulo, Config);
        StartCoroutine(CompletarConTarjeta(capitulo));
    }

    private IEnumerator CargarConTarjeta(ChapterDefinition capitulo)
    {
        ReiniciarTiempo();

        if (capitulo.historiaIntro != null &&
            capitulo.historiaIntro.beats != null &&
            capitulo.historiaIntro.beats.Count > 0)
        {
            yield return Historia(
                capitulo.historiaIntro,
                "CAPÍTULO " + capitulo.numero.ToString("00"),
                capitulo.titulo,
                true,
                capitulo
            );
        }
        else
        {
            yield return Tarjeta(
                "CAPÍTULO " + capitulo.numero.ToString("00"),
                capitulo.titulo,
                capitulo.textoIntro,
                4f
            );
        }

        ReiniciarTiempo();
        yield return CargarConFundido(capitulo.escena, "", "");
    }

    private IEnumerator CompletarConTarjeta(ChapterDefinition capitulo)
    {
        AudioManager.Victoria();

        if (capitulo.historiaOutro != null &&
            capitulo.historiaOutro.beats != null &&
            capitulo.historiaOutro.beats.Count > 0)
        {
            yield return Historia(
                capitulo.historiaOutro,
                "CAPÍTULO COMPLETADO",
                capitulo.titulo,
                true,
                capitulo
            );
        }
        else
        {
            string texto = string.IsNullOrEmpty(capitulo.textoOutro)
                ? "El sueño sigue."
                : capitulo.textoOutro;

            yield return Tarjeta("CAPÍTULO COMPLETADO", capitulo.titulo, texto, 4f);
        }

        ReiniciarTiempo();
        yield return FinDeNivel(capitulo);
    }

    // ------------------------------------------------------------
    // Navegación
    // ------------------------------------------------------------

    public void IrAlMenu()
    {
        IniciarCarga(Config != null ? Config.escenaMenu : "Menu", "LUCID", "volver al inicio");
    }

    public void IrASeleccion()
    {
        IniciarCarga(Config != null ? Config.escenaSeleccion : "SeleccionNivel", "CAPÍTULOS", "elegí una puerta");
    }

    public void IrAAjustes()
    {
        IniciarCarga(Config != null ? Config.escenaAjustes : "Ajustes", "AJUSTES", "sonido y pantalla");
    }

    public void IrAGameOver()
    {
        ProgressService.Datos.escenaCheckpoint = SceneManager.GetActiveScene().name;
        ProgressService.Guardar();
        IniciarCarga(Config != null ? Config.escenaGameOver : "GameOver", "GAME OVER", "el sueño te absorbió");
    }

    public void ReiniciarCapitulo()
    {
        IniciarCarga(SceneManager.GetActiveScene().name, "REINICIAR", "");
    }

    private void IniciarCarga(string nombre, string kicker = "", string titulo = "")
    {
        if (string.IsNullOrEmpty(nombre))
            return;

        StartCoroutine(CargarConFundido(nombre, kicker, titulo));
    }

    private IEnumerator CargarConFundido(string escena, string kicker, string titulo)
    {
        if (string.IsNullOrEmpty(escena))
            yield break;

        ThemeConfig tema = MinimalUI.Tema;

        Canvas canvas = MinimalUI.Canvas(transform, "TransicionNivel", 29500);
        CanvasGroup grupo = canvas.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = true;

        Image fondo = MinimalUI.Imagen(
            canvas.transform,
            "Fondo",
            new Color(tema.fondo.r, tema.fondo.g, tema.fondo.b, 1f),
            true
        );

        MinimalUI.Estirar(fondo.rectTransform);

        if (!string.IsNullOrEmpty(titulo))
        {
            TextMeshProUGUI textoKicker = MinimalUI.Texto(
                canvas.transform,
                "Kicker",
                kicker,
                20f,
                tema.acento,
                TextAlignmentOptions.Center
            );
            textoKicker.characterSpacing = 5f;
            MinimalUI.Colocar(
                textoKicker.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 90f),
                new Vector2(1000f, 30f)
            );

            TextMeshProUGUI textoTitulo = MinimalUI.Texto(
                canvas.transform,
                "Titulo",
                titulo,
                54f,
                tema.texto,
                TextAlignmentOptions.Center
            );
            textoTitulo.characterSpacing = 2f;
            MinimalUI.Colocar(
                textoTitulo.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 20f),
                new Vector2(1200f, 90f)
            );

            Image linea = MinimalUI.Imagen(
                canvas.transform,
                "Linea",
                new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.5f)
            );
            MinimalUI.Colocar(
                linea.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -45f),
                new Vector2(360f, 1f)
            );
        }

        Time.timeScale = 0f;
        AudioListener.pause = false;

        float inicio = Time.unscaledTime;

        while (Time.unscaledTime - inicio < 0.3f)
        {
            if (grupo == null)
                yield break;

            grupo.alpha = Mathf.Clamp01((Time.unscaledTime - inicio) / 0.3f);
            yield return null;
        }

        if (grupo != null)
            grupo.alpha = 1f;

        AsyncOperation carga = SceneManager.LoadSceneAsync(escena);

        if (carga == null)
        {
            Debug.LogError("GameFlow: no se pudo cargar la escena '" + escena + "'. Revisá Build Settings.");
            Time.timeScale = 1f;
            Destroy(canvas.gameObject);
            yield break;
        }

        while (!carga.isDone)
            yield return null;

        yield return null;

        float salida = Time.unscaledTime;

        while (Time.unscaledTime - salida < 0.35f)
        {
            if (grupo == null)
                break;

            grupo.alpha = 1f - Mathf.Clamp01((Time.unscaledTime - salida) / 0.35f);
            yield return null;
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (canvas != null)
            Destroy(canvas.gameObject);
    }

    private static void ReiniciarTiempo()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    // ------------------------------------------------------------
    // Tarjeta de capítulo (intro / outro)
    // ------------------------------------------------------------

    private IEnumerator Tarjeta(string kicker, string titulo, string cuerpo, float duracion)
    {
        ThemeConfig tema = MinimalUI.Tema;

        Canvas canvas = MinimalUI.Canvas(transform, "TarjetaCapitulo", 30000);
        CanvasGroup grupo = canvas.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = true;

        Image fondo = MinimalUI.Imagen(canvas.transform, "Fondo", new Color(0.015f, 0.018f, 0.025f, 1f), true);
        MinimalUI.Estirar(fondo.rectTransform);

        Image lineaArriba = MinimalUI.Imagen(canvas.transform, "LineaArriba", new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.55f));
        MinimalUI.Colocar(lineaArriba.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(900f, 1f));

        Image lineaAbajo = MinimalUI.Imagen(canvas.transform, "LineaAbajo", new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.55f));
        MinimalUI.Colocar(lineaAbajo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -250f), new Vector2(900f, 1f));

        TextMeshProUGUI textoKicker = MinimalUI.Texto(
            canvas.transform,
            "Kicker",
            kicker,
            22f,
            tema.acento,
            TextAlignmentOptions.Center
        );
        textoKicker.characterSpacing = 6f;
        MinimalUI.Colocar(textoKicker.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 160f), new Vector2(900f, 40f));

        TextMeshProUGUI textoTitulo = MinimalUI.Texto(
            canvas.transform,
            "Titulo",
            titulo,
            64f,
            tema.texto,
            TextAlignmentOptions.Center
        );
        textoTitulo.characterSpacing = 2f;
        MinimalUI.Colocar(textoTitulo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 75f), new Vector2(1200f, 100f));

        TextMeshProUGUI textoCuerpo = MinimalUI.Texto(
            canvas.transform,
            "Cuerpo",
            cuerpo,
            22f,
            new Color(tema.texto.r, tema.texto.g, tema.texto.b, 0.86f),
            TextAlignmentOptions.Center
        );
        textoCuerpo.enableWordWrapping = true;
        MinimalUI.Colocar(textoCuerpo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(900f, 180f));

        TextMeshProUGUI textoPista = MinimalUI.Texto(
            canvas.transform,
            "Pista",
            "Presioná una tecla para continuar",
            tema.tamanoPie,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.7f),
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(textoPista.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -320f), new Vector2(900f, 30f));

        float tiempoAnterior = Time.timeScale;
        Time.timeScale = 0f;

        float inicio = Time.unscaledTime;

        while (Time.unscaledTime - inicio < 0.3f)
        {
            if (grupo == null)
            {
                Time.timeScale = tiempoAnterior;
                yield break;
            }

            grupo.alpha = Mathf.Clamp01((Time.unscaledTime - inicio) / 0.3f);
            yield return null;
        }

        if (grupo != null)
            grupo.alpha = 1f;

        while (Time.unscaledTime - inicio < duracion)
        {
            if (grupo == null)
            {
                Time.timeScale = tiempoAnterior;
                yield break;
            }

            if (Time.unscaledTime - inicio > 0.7f && HayEntrada())
                break;

            yield return null;
        }

        float salida = Time.unscaledTime;

        while (Time.unscaledTime - salida < 0.3f)
        {
            if (grupo == null)
            {
                Time.timeScale = tiempoAnterior;
                yield break;
            }

            grupo.alpha = 1f - Mathf.Clamp01((Time.unscaledTime - salida) / 0.3f);
            yield return null;
        }

        Time.timeScale = tiempoAnterior;

        if (canvas != null)
            Destroy(canvas.gameObject);
    }

    private IEnumerator Historia(
        StorySequence secuencia,
        string kicker,
        string titulo,
        bool fondoNegro,
        ChapterDefinition capitulo)
    {
        bool terminado = false;

        StoryPanelUI panel = StoryPanelUI.Mostrar(
            secuencia,
            kicker,
            titulo,
            fondoNegro,
            capitulo,
            () => terminado = true
        );

        if (panel == null)
            yield break;

        while (!terminado)
            yield return null;
    }

    // ------------------------------------------------------------
    // Fin de nivel
    // ------------------------------------------------------------

    private IEnumerator FinDeNivel(ChapterDefinition capitulo)
    {
        MostrandoFinDeNivel = true;

        int eleccion = 0;
        ChapterDefinition siguiente = Config.SiguienteDe(capitulo);
        ThemeConfig tema = MinimalUI.Tema;

        Canvas canvas = MinimalUI.Canvas(transform, "FinDeNivel", 29500);
        CanvasGroup grupo = canvas.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = true;

        Image fondo = MinimalUI.Imagen(
            canvas.transform,
            "Fondo",
            new Color(0.01f, 0.012f, 0.018f, 0.92f),
            true
        );

        MinimalUI.Estirar(fondo.rectTransform);

        Image tarjeta = MinimalUI.Panel(
            canvas.transform,
            "TarjetaFin",
            new Color(tema.panel.r, tema.panel.g, tema.panel.b, 0.98f),
            tema.borde,
            tema.grosorBorde
        );

        MinimalUI.Colocar(
            tarjeta.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(780f, 520f)
        );

        TextMeshProUGUI kicker = MinimalUI.Texto(
            tarjeta.transform,
            "Kicker",
            "CAPÍTULO COMPLETADO",
            20f,
            tema.acento,
            TextAlignmentOptions.Center
        );
        kicker.characterSpacing = 5f;
        MinimalUI.Colocar(
            kicker.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 195f),
            new Vector2(700f, 30f)
        );

        TextMeshProUGUI titulo = MinimalUI.Texto(
            tarjeta.transform,
            "Titulo",
            capitulo.titulo,
            46f,
            tema.texto,
            TextAlignmentOptions.Center
        );
        titulo.characterSpacing = 2f;
        MinimalUI.Colocar(
            titulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 125f),
            new Vector2(700f, 70f)
        );

        TextMeshProUGUI sub = MinimalUI.Texto(
            tarjeta.transform,
            "Sub",
            "El progreso quedó guardado.",
            18f,
            tema.textoSecundario,
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            sub.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 72f),
            new Vector2(700f, 28f)
        );

        string textoContinuar = siguiente != null
            ? (Config != null ? Config.textoContinuar : "Continuar")
            : "Volver al menú";

        Button continuar = MinimalUI.Boton(
            tarjeta.transform,
            "BotonContinuar",
            textoContinuar,
            new Vector2(420f, 54f),
            () => eleccion = 1,
            true
        );
        MinimalUI.Colocar(
            continuar.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 0f),
            new Vector2(420f, 54f)
        );

        Button menu = MinimalUI.Boton(
            tarjeta.transform,
            "BotonMenuFin",
            Config != null ? Config.textoMenu : "Menú",
            new Vector2(420f, 54f),
            () => eleccion = 2,
            false
        );
        MinimalUI.Colocar(
            menu.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -72f),
            new Vector2(420f, 54f)
        );

        Button salir = MinimalUI.Boton(
            tarjeta.transform,
            "BotonSalirJuego",
            Config != null ? Config.textoSalirJuego : "Salir del juego",
            new Vector2(420f, 54f),
            () => eleccion = 3,
            false
        );
        MinimalUI.Colocar(
            salir.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -144f),
            new Vector2(420f, 54f)
        );

        TextMeshProUGUI pista = MinimalUI.Texto(
            tarjeta.transform,
            "Pista",
            "El siguiente capítulo arranca con una transición.",
            13f,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.55f),
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            pista.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -218f),
            new Vector2(700f, 24f)
        );

        Time.timeScale = 0f;
        AudioListener.pause = false;

        float inicio = Time.unscaledTime;

        while (Time.unscaledTime - inicio < 0.25f)
        {
            if (grupo == null)
                break;

            grupo.alpha = Mathf.Clamp01((Time.unscaledTime - inicio) / 0.25f);
            yield return null;
        }

        if (grupo != null)
            grupo.alpha = 1f;

        while (eleccion == 0)
            yield return null;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (canvas != null)
            Destroy(canvas.gameObject);

        MostrandoFinDeNivel = false;

        if (eleccion == 3)
        {
            SalirDelJuego();
            yield break;
        }

        if (eleccion == 2)
        {
            IrAlMenu();
            yield break;
        }

        if (siguiente != null && !string.IsNullOrEmpty(siguiente.escena))
        {
            ProgressService.Datos.capituloActualId = siguiente.id;
            ProgressService.Guardar();

            yield return CargarConFundido(
                siguiente.escena,
                "CAPÍTULO " + siguiente.numero.ToString("00"),
                siguiente.titulo
            );

            yield break;
        }

        if (Config != null && !string.IsNullOrEmpty(Config.escenaEpilogo))
        {
            yield return CargarConFundido(Config.escenaEpilogo, "EPÍLOGO", "después");
            yield break;
        }

        yield return CargarConFundido(
            Config != null ? Config.escenaMenu : "Menu",
            "LUCID",
            "volver al inicio"
        );
    }

    public static void SalirDelJuego()
    {
        AudioManager.Clic();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private static bool HayEntrada()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            return true;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        return false;
    }
}
