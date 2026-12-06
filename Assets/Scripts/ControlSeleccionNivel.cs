using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Construye la selección de capítulos desde GameConfig.
/// El estado bloqueado/completado sale de ProgressService.
/// </summary>
public class ControlSeleccionNivel : MonoBehaviour
{
    private Canvas canvas;
    private CanvasGroup grupo;
    private GameConfig config;
    private bool volviendo;

    private void Start()
    {
        config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        if (config == null)
        {
            Debug.LogError("ControlSeleccionNivel: falta la configuración. Usá LUCID > 1. Crear o reparar configuración.");
            return;
        }

        canvas = Object.FindFirstObjectByType<Canvas>();

        if (canvas == null)
            canvas = MinimalUI.Canvas(transform, "CanvasSeleccion", 100);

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

        Image luz = MinimalUI.Circulo(
            canvas.transform,
            "Luz",
            new Color(tema.acento.r, tema.acento.g, tema.acento.b, 0.08f),
            260f
        );
        MinimalUI.Colocar(
            luz.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-200f, -150f),
            new Vector2(260f, 260f)
        );

        Image anillo = MinimalUI.Anillo(
            canvas.transform,
            "Anillo",
            new Color(tema.acento.r, tema.acento.g, tema.acento.b, 0.08f),
            340f
        );
        MinimalUI.Colocar(
            anillo.rectTransform,
            new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-200f, -150f),
            new Vector2(340f, 340f)
        );

        MinimalUI.Estrellas(
            canvas.transform,
            42,
            new Color(tema.texto.r, tema.texto.g, tema.texto.b, 0.18f),
            1800f,
            900f,
            517
        );

        MinimalUI.Lineas(
            canvas.transform,
            4,
            new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.15f),
            1700f,
            800f,
            319
        );

        TextMeshProUGUI marca = MinimalUI.Texto(
            canvas.transform,
            "Marca",
            config.titulo,
            24f,
            new Color(tema.texto.r, tema.texto.g, tema.texto.b, 0.85f),
            TextAlignmentOptions.Left
        );
        marca.characterSpacing = 6f;
        MinimalUI.Colocar(
            marca.rectTransform,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(58f, -44f),
            new Vector2(300f, 32f)
        );

        TextMeshProUGUI titulo = MinimalUI.Texto(
            canvas.transform,
            "Titulo",
            config.tituloSeleccion,
            tema.tamanoTituloSeleccion,
            tema.texto,
            TextAlignmentOptions.Center
        );
        titulo.characterSpacing = 2f;
        MinimalUI.Colocar(
            titulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 350f),
            new Vector2(1200f, 80f)
        );

        TextMeshProUGUI subtitulo = MinimalUI.Texto(
            canvas.transform,
            "Subtitulo",
            config.subtituloSeleccion,
            tema.tamanoSubtitulo,
            tema.textoSecundario,
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            subtitulo.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 300f),
            new Vector2(1000f, 40f)
        );

        Button primero = null;

        float ancho = tema.anchoTarjeta;
        float alto = tema.altoTarjeta;
        float espacio = tema.espacioTarjeta;
        float pasoX = ancho + espacio;
        float pasoY = alto + espacio;

        int totalCapitulos = config.capitulos.Count;
        int columnas = totalCapitulos <= 4 ? 2 : 3;
        int filas = Mathf.CeilToInt(totalCapitulos / (float)columnas);
        float centroGrillaY = 20f;

        for (int i = 0; i < totalCapitulos; i++)
        {
            ChapterDefinition capitulo = config.capitulos[i];

            if (capitulo == null)
                continue;

            bool desbloqueado = ProgressService.EstaDesbloqueado(capitulo, config);
            bool completado = ProgressService.EstaCompletado(capitulo.id);

            int columna = i % columnas;
            int fila = i / columnas;
            int enEstaFila = Mathf.Min(columnas, totalCapitulos - fila * columnas);

            float x = (columna - (enEstaFila - 1) * 0.5f) * pasoX;
            float y = centroGrillaY + ((filas - 1) * 0.5f - fila) * pasoY;

            Color colorFondo = desbloqueado
                ? tema.panel
                : Color.Lerp(tema.panel, tema.fondo, 0.45f);

            Color colorBorde = desbloqueado
                ? new Color(capitulo.colorAcento.r, capitulo.colorAcento.g, capitulo.colorAcento.b, 0.75f)
                : new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.45f);

            Image tarjeta = MinimalUI.Panel(
                canvas.transform,
                "Capitulo" + (i + 1),
                colorFondo,
                colorBorde,
                tema.grosorBorde
            );

            MinimalUI.Colocar(
                tarjeta.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(x, y),
                new Vector2(ancho, alto)
            );

            Button boton = tarjeta.gameObject.AddComponent<Button>();
            boton.targetGraphic = tarjeta;
            boton.transition = Selectable.Transition.ColorTint;
            boton.interactable = desbloqueado;

            ColorBlock colores = boton.colors;
            colores.normalColor = Color.white;
            colores.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colores.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colores.selectedColor = colores.highlightedColor;
            colores.disabledColor = new Color(0.7f, 0.7f, 0.7f, 1f);
            colores.colorMultiplier = 1f;
            colores.fadeDuration = 0.08f;
            boton.colors = colores;

            if (desbloqueado)
            {
                ChapterDefinition capituloActual = capitulo;

                boton.onClick.AddListener(() =>
                {
                    AudioManager.Clic();
                    GameFlow.Instancia.CargarCapitulo(capituloActual, true);
                });

                if (primero == null)
                    primero = boton;
            }

            Color colorMotivo = desbloqueado
                ? capitulo.colorAcento
                : new Color(capitulo.colorAcento.r, capitulo.colorAcento.g, capitulo.colorAcento.b, 0.3f);

            RectTransform motivo = MinimalUI.Motivo(
                tarjeta.transform,
                capitulo.motivo,
                colorMotivo,
                64f
            );

            MinimalUI.Colocar(
                motivo,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, alto * 0.27f),
                new Vector2(64f, 64f)
            );

            TextMeshProUGUI numero = MinimalUI.Texto(
                tarjeta.transform,
                "Numero",
                capitulo.numero.ToString("00"),
                18f,
                desbloqueado ? tema.textoSecundario : new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.5f),
                TextAlignmentOptions.Left
            );
            MinimalUI.Colocar(
                numero.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -16f),
                new Vector2(60f, 24f)
            );

            TextMeshProUGUI nombre = MinimalUI.Texto(
                tarjeta.transform,
                "Nombre",
                capitulo.titulo,
                tema.tamanoTituloTarjeta,
                desbloqueado ? tema.texto : tema.textoSecundario,
                TextAlignmentOptions.Center
            );
            MinimalUI.Colocar(
                nombre.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, alto * 0.09f),
                new Vector2(ancho - 40f, 34f)
            );

            string descripcion = !string.IsNullOrEmpty(capitulo.descripcion)
                ? capitulo.descripcion
                : capitulo.subtitulo;

            TextMeshProUGUI detalle = MinimalUI.Texto(
                tarjeta.transform,
                "Descripcion",
                string.IsNullOrEmpty(descripcion) ? "—" : descripcion,
                tema.tamanoDescripcionTarjeta,
                desbloqueado ? tema.textoSecundario : new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.55f),
                TextAlignmentOptions.Center
            );
            MinimalUI.Colocar(
                detalle.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -alto * 0.13f),
                new Vector2(ancho - 40f, 58f)
            );

            Image linea = MinimalUI.Imagen(
                tarjeta.transform,
                "Linea",
                new Color(tema.borde.r, tema.borde.g, tema.borde.b, 0.4f)
            );
            MinimalUI.Colocar(
                linea.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -alto * 0.31f),
                new Vector2(ancho - 40f, 1f)
            );

            string estado = completado
                ? "COMPLETADO"
                : desbloqueado
                    ? "DISPONIBLE"
                    : "BLOQUEADO";

            Color colorEstado = completado
                ? tema.exito
                : desbloqueado
                    ? capitulo.colorAcento
                    : new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.55f);

            TextMeshProUGUI textoEstado = MinimalUI.Texto(
                tarjeta.transform,
                "Estado",
                estado,
                tema.tamanoPie,
                colorEstado,
                TextAlignmentOptions.Center
            );

            textoEstado.characterSpacing = 3f;

            MinimalUI.Colocar(
                textoEstado.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -alto * 0.41f),
                new Vector2(ancho - 40f, 24f)
            );
        }

        Button volver = MinimalUI.Boton(
            canvas.transform,
            "BotonVolver",
            "Volver",
            new Vector2(220f, 56f),
            () =>
            {
                AudioManager.Clic();
                VolverAlMenu();
            },
            false
        );

        MinimalUI.Colocar(
            volver.GetComponent<RectTransform>(),
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(58f, 58f),
            new Vector2(220f, 56f)
        );

        TextMeshProUGUI pista = MinimalUI.Texto(
            canvas.transform,
            "Pista",
            "Enter · elegir        Esc · volver",
            tema.tamanoPie,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.6f),
            TextAlignmentOptions.Center
        );
        MinimalUI.Colocar(
            pista.rectTransform,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 30f),
            new Vector2(700f, 24f)
        );

        if (EventSystem.current != null && primero != null)
            EventSystem.current.SetSelectedGameObject(primero.gameObject);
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

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            VolverAlMenu();
    }

    public void VolverAlMenu()
    {
        if (volviendo)
            return;

        volviendo = true;
        AudioManager.Clic();

        if (GameFlow.Instancia != null)
            GameFlow.Instancia.IrAlMenu();
        else
            SceneManager.LoadScene("Menu");
    }

    public void AbrirNivel1() { AbrirNivel(0); }
    public void AbrirNivel2() { AbrirNivel(1); }
    public void AbrirNivel3() { AbrirNivel(2); }
    public void AbrirNivel4() { AbrirNivel(3); }
    public void AbrirNivel5() { AbrirNivel(4); }

    private void AbrirNivel(int indice)
    {
        if (config == null || config.capitulos == null)
            return;

        if (indice < 0 || indice >= config.capitulos.Count)
            return;

        ChapterDefinition capitulo = config.capitulos[indice];

        if (capitulo == null || !ProgressService.EstaDesbloqueado(capitulo, config))
            return;

        AudioManager.Clic();
        GameFlow.Instancia.CargarCapitulo(capitulo, true);
    }
}
