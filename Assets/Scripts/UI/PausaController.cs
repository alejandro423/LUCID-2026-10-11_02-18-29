using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PausaController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button botonReanudar;
    [SerializeField] private Button botonReiniciar;
    [SerializeField] private Button botonSeleccion;
    [SerializeField] private Button botonMenu;

    private bool pausado;
    private ThemeConfig tema;
    private GameConfig config;

    private void Start()
    {
        ConstruirPanel();

        if (panel != null)
            panel.SetActive(false);

        if (botonReanudar != null)
            botonReanudar.onClick.AddListener(Reanudar);
        if (botonReiniciar != null)
            botonReiniciar.onClick.AddListener(ReiniciarNivel);
        if (botonSeleccion != null)
            botonSeleccion.onClick.AddListener(IrASeleccion);
        if (botonMenu != null)
            botonMenu.onClick.AddListener(IrAlMenu);

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void ConstruirPanel()
    {
        config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        tema = config != null && config.tema != null ? config.tema : MinimalUI.Tema;

        Transform viejo = transform.Find("Panel");

        if (viejo != null)
        {
            viejo.gameObject.SetActive(false);
            Destroy(viejo.gameObject);
        }

        Image fondo = MinimalUI.Imagen(
            transform,
            "Panel",
            new Color(0.01f, 0.012f, 0.018f, 0.74f),
            true
        );

        MinimalUI.Estirar(fondo.rectTransform);
        panel = fondo.gameObject;

        Image tarjeta = MinimalUI.Panel(
            fondo.transform,
            "Tarjeta",
            new Color(tema.panel.r, tema.panel.g, tema.panel.b, 0.97f),
            tema.borde,
            tema.grosorBorde
        );

        MinimalUI.Colocar(
            tarjeta.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(560f, 540f)
        );

        var titulo = MinimalUI.Texto(
            tarjeta.transform,
            "Titulo",
            config != null ? config.tituloPausa : "Pausa",
            48f,
            tema.texto,
            TMPro.TextAlignmentOptions.Center
        );
        titulo.characterSpacing = 2f;
        MinimalUI.Colocar(
            titulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 190f),
            new Vector2(480f, 70f)
        );

        var subtitulo = MinimalUI.Texto(
            tarjeta.transform,
            "Subtitulo",
            config != null ? config.subtituloPausa : "el sueño puede esperar",
            20f,
            tema.textoSecundario,
            TMPro.TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            subtitulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 140f),
            new Vector2(480f, 30f)
        );

        botonReanudar = CrearBoton(
            tarjeta.transform,
            "BotonReanudar",
            config != null ? config.textoReanudar : "Reanudar",
            70f,
            true
        );

        botonReiniciar = CrearBoton(
            tarjeta.transform,
            "BotonReiniciar",
            config != null ? config.textoReiniciar : "Reiniciar",
            -5f,
            false
        );

        botonSeleccion = CrearBoton(
            tarjeta.transform,
            "BotonSeleccion",
            config != null ? config.textoElegirNivel : "Elegir nivel",
            -80f,
            false
        );

        botonMenu = CrearBoton(
            tarjeta.transform,
            "BotonMenu",
            config != null ? config.textoMenu : "Menú",
            -155f,
            false
        );

        var pista = MinimalUI.Texto(
            tarjeta.transform,
            "Pista",
            "Esc · reanudar",
            13f,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.6f),
            TMPro.TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            pista.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -230f),
            new Vector2(400f, 24f)
        );
    }

    private Button CrearBoton(Transform padre, string nombre, string etiqueta, float y, bool primario)
    {
        Button boton = MinimalUI.Boton(
            padre,
            nombre,
            etiqueta,
            new Vector2(420f, 58f),
            null,
            primario
        );

        MinimalUI.Colocar(
            boton.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, y),
            new Vector2(420f, 58f)
        );

        return boton;
    }

    private void Update()
    {
        if (StoryPanelUI.Activo || GameFlow.MostrandoFinDeNivel)
            return;

        var keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
            AlternarPausa();
    }

    private void AlternarPausa()
    {
        if (pausado)
            Reanudar();
        else
            Pausar();
    }

    public void Pausar()
    {
        pausado = true;

        if (panel != null)
            panel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (EventSystem.current != null && botonReanudar != null)
            EventSystem.current.SetSelectedGameObject(botonReanudar.gameObject);
    }

    public void Reanudar()
    {
        pausado = false;

        if (panel != null)
            panel.SetActive(false);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (GameFlow.Instancia != null)
            GameFlow.Instancia.ReiniciarCapitulo();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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

    private void OnDestroy()
    {
        if (pausado)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}
