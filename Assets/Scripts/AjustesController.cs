using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pantalla de ajustes construida con el tema procedural del menú.
/// Volumen, pantalla completa y resolución.
/// </summary>
public class AjustesController : MonoBehaviour
{
    [Header("Audio")]
    public Slider volumenSlider;
    public TMP_Text volumenPorcentaje;

    [Header("Video")]
    public Toggle pantallaCompletaToggle;
    public TMP_Text resolucionTexto;
    public Button resolucionAnterior;
    public Button resolucionSiguiente;

    [Header("Navegación")]
    public Button volverBoton;

    private readonly List<Vector2Int> resoluciones = new List<Vector2Int>();
    private int resolucionIndice;
    private Canvas canvas;
    private ThemeConfig tema;
    private GameConfig config;

    private void Start()
    {
        AjustesGuardados.Aplicar();
        ConstruirUI();
        CargarResoluciones();
        ConfigurarVolumen();
        ConfigurarPantallaCompleta();
        ConfigurarResolucion();

        if (volverBoton != null)
            volverBoton.onClick.AddListener(Volver);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Volver();
    }

    // ------------------------------------------------------------
    // UI procedural
    // ------------------------------------------------------------

    private void ConstruirUI()
    {
        config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        tema = config != null && config.tema != null ? config.tema : MinimalUI.Tema;

        canvas = Object.FindFirstObjectByType<Canvas>();

        if (canvas == null)
            canvas = MinimalUI.Canvas(transform, "CanvasAjustes", 100);

        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            GameObject hijo = canvas.transform.GetChild(i).gameObject;
            hijo.SetActive(false);
            Destroy(hijo);
        }

        Image fondo = MinimalUI.Imagen(canvas.transform, "Fondo", tema.fondo, true);
        MinimalUI.Estirar(fondo.rectTransform);

        Image luz = MinimalUI.Circulo(
            canvas.transform,
            "Luz",
            new Color(tema.acento.r, tema.acento.g, tema.acento.b, 0.08f),
            240f
        );
        MinimalUI.Colocar(
            luz.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-180f, -140f),
            new Vector2(240f, 240f)
        );

        Image anillo = MinimalUI.Anillo(
            canvas.transform,
            "Anillo",
            new Color(tema.acento.r, tema.acento.g, tema.acento.b, 0.08f),
            320f
        );
        MinimalUI.Colocar(
            anillo.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-180f, -140f),
            new Vector2(320f, 320f)
        );

        MinimalUI.Estrellas(
            canvas.transform,
            36,
            new Color(tema.texto.r, tema.texto.g, tema.texto.b, 0.18f),
            1800f,
            900f,
            619
        );

        MinimalUI.Lineas(
            canvas.transform,
            4,
            new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.16f),
            1700f,
            800f,
            227
        );

        TextMeshProUGUI titulo = MinimalUI.Texto(
            canvas.transform,
            "Titulo",
            config != null ? config.tituloAjustes : "Ajustes",
            tema.tamanoTituloSeleccion,
            tema.texto,
            TextAlignmentOptions.Center
        );
        titulo.characterSpacing = 2f;
        MinimalUI.Colocar(
            titulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 330f),
            new Vector2(1000f, 80f)
        );

        TextMeshProUGUI subtitulo = MinimalUI.Texto(
            canvas.transform,
            "Subtitulo",
            config != null ? config.subtituloAjustes : "sonido y pantalla",
            tema.tamanoSubtitulo,
            tema.textoSecundario,
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            subtitulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 280f),
            new Vector2(1000f, 40f)
        );

        Image panel = MinimalUI.Panel(
            canvas.transform,
            "PanelAjustes",
            new Color(tema.panel.r, tema.panel.g, tema.panel.b, 0.96f),
            tema.borde,
            tema.grosorBorde
        );
        MinimalUI.Colocar(
            panel.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -55f),
            new Vector2(1000f, 560f)
        );

        TextMeshProUGUI etiquetaVolumen = MinimalUI.Texto(
            panel.transform,
            "EtiquetaVolumen",
            "Volumen",
            tema.tamanoCuerpo,
            tema.texto,
            TextAlignmentOptions.Left
        );
        MinimalUI.Colocar(
            etiquetaVolumen.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 0.5f),
            new Vector2(-430f, 150f),
            new Vector2(260f, 30f)
        );

        volumenSlider = CrearSlider(panel.transform, new Vector2(40f, 150f), new Vector2(420f, 32f));

        volumenPorcentaje = MinimalUI.Texto(
            panel.transform,
            "Porcentaje",
            "100%",
            tema.tamanoCuerpo,
            tema.acento,
            TextAlignmentOptions.Right
        );
        MinimalUI.Colocar(
            volumenPorcentaje.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(440f, 150f),
            new Vector2(120f, 30f)
        );

        Image divisor1 = MinimalUI.Imagen(panel.transform, "Divisor1", new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.4f));
        MinimalUI.Colocar(
            divisor1.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 95f),
            new Vector2(900f, 1f)
        );

        TextMeshProUGUI etiquetaPantalla = MinimalUI.Texto(
            panel.transform,
            "EtiquetaPantalla",
            "Pantalla completa",
            tema.tamanoCuerpo,
            tema.texto,
            TextAlignmentOptions.Left
        );
        MinimalUI.Colocar(
            etiquetaPantalla.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 0.5f),
            new Vector2(-430f, 25f),
            new Vector2(320f, 30f)
        );

        pantallaCompletaToggle = CrearToggle(panel.transform, new Vector2(340f, 25f), new Vector2(84f, 32f));

        Image divisor2 = MinimalUI.Imagen(panel.transform, "Divisor2", new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.4f));
        MinimalUI.Colocar(
            divisor2.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -40f),
            new Vector2(900f, 1f)
        );

        TextMeshProUGUI etiquetaResolucion = MinimalUI.Texto(
            panel.transform,
            "EtiquetaResolucion",
            "Resolución",
            tema.tamanoCuerpo,
            tema.texto,
            TextAlignmentOptions.Left
        );
        MinimalUI.Colocar(
            etiquetaResolucion.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 0.5f),
            new Vector2(-430f, -105f),
            new Vector2(300f, 30f)
        );

        resolucionAnterior = MinimalUI.Boton(
            panel.transform,
            "ResolucionAnterior",
            "<",
            new Vector2(44f, 44f),
            null,
            false
        );
        MinimalUI.Colocar(
            resolucionAnterior.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(10f, -105f),
            new Vector2(44f, 44f)
        );

        resolucionTexto = MinimalUI.Texto(
            panel.transform,
            "ResolucionTexto",
            "1920 × 1080",
            tema.tamanoCuerpo,
            tema.texto,
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            resolucionTexto.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(145f, -105f),
            new Vector2(220f, 30f)
        );

        resolucionSiguiente = MinimalUI.Boton(
            panel.transform,
            "ResolucionSiguiente",
            ">",
            new Vector2(44f, 44f),
            null,
            false
        );
        MinimalUI.Colocar(
            resolucionSiguiente.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(280f, -105f),
            new Vector2(44f, 44f)
        );

        volverBoton = MinimalUI.Boton(
            panel.transform,
            "Volver",
            "Volver",
            new Vector2(220f, 56f),
            null,
            false
        );
        MinimalUI.Colocar(
            volverBoton.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -215f),
            new Vector2(220f, 56f)
        );

        TextMeshProUGUI pie = MinimalUI.Texto(
            canvas.transform,
            "Pie",
            "Esc · volver",
            tema.tamanoPie,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.6f),
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            pie.rectTransform,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 34f),
            new Vector2(400f, 24f)
        );
    }

    private Slider CrearSlider(Transform padre, Vector2 posicion, Vector2 tamano)
    {
        GameObject objeto = new GameObject("SliderVolumen", typeof(RectTransform), typeof(Slider));
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.GetComponent<RectTransform>();
        MinimalUI.Colocar(
            rect,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            posicion,
            tamano
        );

        Slider slider = objeto.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.wholeNumbers = false;
        slider.direction = Slider.Direction.LeftToRight;

        Image track = MinimalUI.Imagen(objeto.transform, "Track", tema.fondoSecundario);
        track.raycastTarget = true;
        MinimalUI.Colocar(
            track.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(tamano.x, 8f)
        );

        RectTransform fillArea = MinimalUI.Rect(objeto.transform, "FillArea");
        fillArea.anchorMin = new Vector2(0f, 0.5f);
        fillArea.anchorMax = new Vector2(1f, 0.5f);
        fillArea.pivot = new Vector2(0.5f, 0.5f);
        fillArea.anchoredPosition = Vector2.zero;
        fillArea.sizeDelta = new Vector2(0f, 8f);

        Image fill = MinimalUI.Imagen(fillArea, "Fill", tema.acento);
        MinimalUI.Estirar(fill.rectTransform);
        slider.fillRect = fill.rectTransform;

        RectTransform handleArea = MinimalUI.Rect(objeto.transform, "HandleArea");
        MinimalUI.Estirar(handleArea);

        Image handle = MinimalUI.Circulo(handleArea, "Handle", tema.acento, 26f);
        MinimalUI.Colocar(
            handle.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(26f, 26f)
        );

        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;

        return slider;
    }

    private Toggle CrearToggle(Transform padre, Vector2 posicion, Vector2 tamano)
    {
        Image track = MinimalUI.Panel(
            padre,
            "TogglePantalla",
            tema.fondoSecundario,
            tema.borde,
            tema.grosorBorde
        );

        track.raycastTarget = true;

        MinimalUI.Colocar(
            track.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            posicion,
            tamano
        );

        Toggle toggle = track.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = track;
        toggle.transition = Selectable.Transition.ColorTint;

        Image knob = MinimalUI.Circulo(track.transform, "Knob", tema.acento, 22f);
        knob.raycastTarget = false;

        bool encendido = AjustesGuardados.PantallaCompleta;
        knob.rectTransform.anchoredPosition = new Vector2(encendido ? 24f : -24f, 0f);
        track.color = encendido ? tema.acentoSuave : tema.fondoSecundario;

        toggle.onValueChanged.AddListener(valor =>
        {
            knob.rectTransform.anchoredPosition = new Vector2(valor ? 24f : -24f, 0f);
            track.color = valor ? tema.acentoSuave : tema.fondoSecundario;
        });

        return toggle;
    }

    // ------------------------------------------------------------
    // Audio
    // ------------------------------------------------------------

    private void ConfigurarVolumen()
    {
        float volumen = AjustesGuardados.Volumen;

        volumenSlider.SetValueWithoutNotify(volumen);
        volumenSlider.onValueChanged.AddListener(OnVolumenCambiado);

        ActualizarTextoVolumen(volumen);
    }

    private void OnVolumenCambiado(float valor)
    {
        AudioListener.volume = valor;
        AjustesGuardados.GuardarVolumen(valor);
        ActualizarTextoVolumen(valor);
    }

    private void ActualizarTextoVolumen(float valor)
    {
        if (volumenPorcentaje != null)
            volumenPorcentaje.text = Mathf.RoundToInt(valor * 100f) + "%";
    }

    // ------------------------------------------------------------
    // Pantalla completa
    // ------------------------------------------------------------

    private void ConfigurarPantallaCompleta()
    {
        pantallaCompletaToggle.SetIsOnWithoutNotify(AjustesGuardados.PantallaCompleta);
        pantallaCompletaToggle.onValueChanged.AddListener(OnPantallaCompletaCambiada);
    }

    private void OnPantallaCompletaCambiada(bool activa)
    {
        Screen.fullScreen = activa;
        AjustesGuardados.GuardarPantallaCompleta(activa);
    }

    // ------------------------------------------------------------
    // Resolución
    // ------------------------------------------------------------

    private void ConfigurarResolucion()
    {
        resolucionIndice = IndiceInicialResolucion();
        ActualizarTextoResolucion();

        if (resolucionAnterior != null)
            resolucionAnterior.onClick.AddListener(() => CambiarResolucion(-1));

        if (resolucionSiguiente != null)
            resolucionSiguiente.onClick.AddListener(() => CambiarResolucion(1));
    }

    private void CargarResoluciones()
    {
        resoluciones.Clear();

        HashSet<long> vistas = new HashSet<long>();

        foreach (Resolution resolucion in Screen.resolutions)
        {
            if (resolucion.width < 1024 || resolucion.height < 600)
                continue;

            long clave = ((long)resolucion.width << 32) | (uint)resolucion.height;
            if (!vistas.Add(clave))
                continue;

            resoluciones.Add(new Vector2Int(resolucion.width, resolucion.height));
        }

        if (resoluciones.Count < 2)
        {
            Vector2Int[] comunes =
            {
                new Vector2Int(1280, 720),
                new Vector2Int(1600, 900),
                new Vector2Int(1920, 1080),
                new Vector2Int(2560, 1440)
            };

            foreach (Vector2Int comun in comunes)
            {
                if (!resoluciones.Contains(comun))
                    resoluciones.Add(comun);
            }
        }

        Vector2Int actual = new Vector2Int(Screen.width, Screen.height);
        if (actual.x >= 800 && actual.y >= 480 && !resoluciones.Contains(actual))
            resoluciones.Add(actual);

        resoluciones.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
    }

    private int IndiceInicialResolucion()
    {
        int ancho;
        int alto;
        if (AjustesGuardados.LeerResolucion(out ancho, out alto))
        {
            int guardado = resoluciones.FindIndex(r => r.x == ancho && r.y == alto);
            if (guardado >= 0)
                return guardado;
        }

        int actual = resoluciones.FindIndex(r => r.x == Screen.width && r.y == Screen.height);
        return actual >= 0 ? actual : resoluciones.Count - 1;
    }

    private void CambiarResolucion(int paso)
    {
        if (resoluciones.Count <= 1)
            return;

        resolucionIndice = (resolucionIndice + paso + resoluciones.Count) % resoluciones.Count;
        ActualizarTextoResolucion();

        Vector2Int resolucion = resoluciones[resolucionIndice];
        Screen.SetResolution(resolucion.x, resolucion.y, Screen.fullScreen);
        AjustesGuardados.GuardarResolucion(resolucion.x, resolucion.y);
    }

    private void ActualizarTextoResolucion()
    {
        if (resolucionTexto == null || resoluciones.Count == 0)
            return;

        Vector2Int resolucion = resoluciones[resolucionIndice];
        resolucionTexto.text = resolucion.x + " × " + resolucion.y;
    }

    public void Volver()
    {
        PlayerPrefs.Save();

        if (GameFlow.Instancia != null)
            GameFlow.Instancia.IrAlMenu();
        else
            SceneManager.LoadScene("Menu");
    }
}
