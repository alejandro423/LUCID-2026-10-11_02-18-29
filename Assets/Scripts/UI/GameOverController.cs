using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    private GameConfig config;
    private ThemeConfig tema;
    private ChapterDefinition capitulo;
    private string nivelGuardado;

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        tema = config != null && config.tema != null ? config.tema : MinimalUI.Tema;
        capitulo = config != null ? ProgressService.CapituloActual(config) : null;

        nivelGuardado = capitulo != null
            ? capitulo.escena
            : PlayerPrefs.GetString("ultimoNivel", "SeleccionNivel");

        if (string.IsNullOrEmpty(nivelGuardado) || nivelGuardado == "GameOver")
            nivelGuardado = "SeleccionNivel";

        ConstruirUI();
    }

    private void ConstruirUI()
    {
        Canvas canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
            canvas = Object.FindFirstObjectByType<Canvas>();

        if (canvas == null)
            canvas = MinimalUI.Canvas(transform, "CanvasGameOver", 100);

        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            GameObject hijo = canvas.transform.GetChild(i).gameObject;

            if (hijo == gameObject)
                continue;

            hijo.SetActive(false);
            Destroy(hijo);
        }

        Image fondo = MinimalUI.Imagen(canvas.transform, "Fondo", tema.fondo, true);
        MinimalUI.Estirar(fondo.rectTransform);

        Image luz = MinimalUI.Circulo(
            canvas.transform,
            "Luz",
            new Color(tema.peligro.r, tema.peligro.g, tema.peligro.b, 0.07f),
            360f
        );
        MinimalUI.Colocar(
            luz.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-220f, -180f),
            new Vector2(360f, 360f)
        );

        Image anillo = MinimalUI.Anillo(
            canvas.transform,
            "Anillo",
            new Color(tema.peligro.r, tema.peligro.g, tema.peligro.b, 0.09f),
            460f
        );
        MinimalUI.Colocar(
            anillo.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-220f, -180f),
            new Vector2(460f, 460f)
        );

        MinimalUI.Estrellas(
            canvas.transform,
            42,
            new Color(tema.texto.r, tema.texto.g, tema.texto.b, 0.20f),
            1800f,
            900f,
            803
        );

        MinimalUI.Lineas(
            canvas.transform,
            5,
            new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.16f),
            1700f,
            800f,
            509
        );

        TextMeshProUGUI titulo = MinimalUI.Texto(
            canvas.transform,
            "Titulo",
            config != null ? config.tituloGameOver : "El sueño te absorbió",
            62f,
            tema.peligro,
            TextAlignmentOptions.Center
        );
        titulo.characterSpacing = 2f;
        MinimalUI.Colocar(
            titulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 235f),
            new Vector2(1300f, 100f)
        );

        TextMeshProUGUI subtitulo = MinimalUI.Texto(
            canvas.transform,
            "Subtitulo",
            config != null ? config.subtituloGameOver : "no todo sueño se puede despertar",
            tema.tamanoSubtitulo,
            tema.textoSecundario,
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            subtitulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 175f),
            new Vector2(1000f, 40f)
        );

        string nombreCapitulo = capitulo != null
            ? capitulo.titulo
            : NombreNivel(nivelGuardado);

        TextMeshProUGUI nivel = MinimalUI.Texto(
            canvas.transform,
            "Capitulo",
            nombreCapitulo,
            26f,
            tema.acento,
            TextAlignmentOptions.Center
        );
        nivel.characterSpacing = 4f;
        MinimalUI.Colocar(
            nivel.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 115f),
            new Vector2(900f, 34f)
        );

        CrearBoton(
            canvas.transform,
            "BotonReintentar",
            config != null ? config.textoReintentar : "Reintentar",
            28f,
            true,
            Reintentar
        );

        CrearBoton(
            canvas.transform,
            "BotonSeleccion",
            config != null ? config.textoElegirNivel : "Elegir nivel",
            -48f,
            false,
            IrASeleccion
        );

        CrearBoton(
            canvas.transform,
            "BotonMenu",
            config != null ? config.textoMenu : "Menú",
            -124f,
            false,
            IrAlMenu
        );

        TextMeshProUGUI pie = MinimalUI.Texto(
            canvas.transform,
            "Pie",
            config != null ? config.estudio : "LUCID",
            tema.tamanoPie,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.55f),
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            pie.rectTransform,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 34f),
            new Vector2(700f, 24f)
        );
    }

    private void CrearBoton(
        Transform padre,
        string nombre,
        string etiqueta,
        float y,
        bool primario,
        UnityEngine.Events.UnityAction accion)
    {
        Button boton = MinimalUI.Boton(
            padre,
            nombre,
            etiqueta,
            new Vector2(380f, 60f),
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
            new Vector2(380f, 60f)
        );
    }

    public void Reintentar()
    {
        if (capitulo != null && GameFlow.Instancia != null)
        {
            GameFlow.Instancia.CargarCapitulo(capitulo, false);
            return;
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(nivelGuardado);
    }

    public void IrASeleccion()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (GameFlow.Instancia != null)
            GameFlow.Instancia.IrASeleccion();
        else
            SceneManager.LoadScene("SeleccionNivel");
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (GameFlow.Instancia != null)
            GameFlow.Instancia.IrAlMenu();
        else
            SceneManager.LoadScene("Menu");
    }

    private string NombreNivel(string escena)
    {
        switch (escena)
        {
            case "SampleScene": return "Despertar";
            case "Pulso": return "Pulso";
            case "Nostalgia": return "Nostalgia";
            case "Insomnio": return "Insomnio";
            case "Mecanismos": return "Mecanismos";
            case "Nivel 5": return "El Ojo";
            case "SeleccionNivel": return "SELECCIÓN DE CAPÍTULOS";
            default: return escena.ToUpperInvariant();
        }
    }
}
