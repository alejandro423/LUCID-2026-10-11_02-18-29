using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Panel de historia 2D estilo novela visual: retrato procedural, nombre,
/// texto que se escribe y avance con click/espacio. Se puede usar para
/// intros, outros o triggers dentro de un nivel.
/// </summary>
public class StoryPanelUI : MonoBehaviour
{
    public static bool Activo { get; private set; }

    private StorySequence secuencia;
    private string kicker;
    private string titulo;
    private bool fondoNegro;
    private ChapterDefinition capitulo;
    private Action alTerminar;

    private Canvas canvas;
    private CanvasGroup grupo;
    private TextMeshProUGUI texto;
    private TextMeshProUGUI hablante;
    private bool saltar;
    private bool forzarAvance;
    private float bloqueo;
    private float tiempoAnterior;
    private bool restaurado;

    public static StoryPanelUI Mostrar(
        StorySequence secuencia,
        string kicker,
        string titulo,
        bool fondoNegro,
        ChapterDefinition capitulo,
        Action alTerminar)
    {
        if (Activo)
            return null;

        if (secuencia == null || secuencia.beats == null || secuencia.beats.Count == 0)
        {
            alTerminar?.Invoke();
            return null;
        }

        GameObject objeto = new GameObject("StoryPanel");
        DontDestroyOnLoad(objeto);

        StoryPanelUI panel = objeto.AddComponent<StoryPanelUI>();
        panel.Iniciar(secuencia, kicker, titulo, fondoNegro, capitulo, alTerminar);
        return panel;
    }

    private void Iniciar(
        StorySequence nuevaSecuencia,
        string nuevoKicker,
        string nuevoTitulo,
        bool nuevoFondoNegro,
        ChapterDefinition nuevoCapitulo,
        Action nuevoAlTerminar)
    {
        secuencia = nuevaSecuencia;
        kicker = nuevoKicker;
        titulo = nuevoTitulo;
        fondoNegro = nuevoFondoNegro;
        capitulo = nuevoCapitulo;
        alTerminar = nuevoAlTerminar;

        Activo = true;
        tiempoAnterior = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = false;

        ConstruirUI();
        StartCoroutine(Reproducir());
    }

    private void ConstruirUI()
    {
        ThemeConfig tema = MinimalUI.Tema;

        canvas = MinimalUI.Canvas(transform, "CanvasHistoria", 29000);
        grupo = canvas.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = true;

        Image fondo = MinimalUI.Imagen(
            canvas.transform,
            "Fondo",
            new Color(0.01f, 0.012f, 0.018f, fondoNegro ? 1f : 0.68f),
            true
        );
        MinimalUI.Estirar(fondo.rectTransform);

        if (!string.IsNullOrEmpty(kicker))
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
                new Vector2(0f, 300f),
                new Vector2(1000f, 32f)
            );
        }

        if (!string.IsNullOrEmpty(titulo))
        {
            TextMeshProUGUI textoTitulo = MinimalUI.Texto(
                canvas.transform,
                "Titulo",
                titulo,
                52f,
                tema.texto,
                TextAlignmentOptions.Center
            );
            textoTitulo.characterSpacing = 2f;
            MinimalUI.Colocar(
                textoTitulo.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 240f),
                new Vector2(1200f, 80f)
            );
        }

        Image panel = MinimalUI.Panel(
            canvas.transform,
            "PanelDialogo",
            new Color(tema.panel.r, tema.panel.g, tema.panel.b, 0.97f),
            tema.borde,
            tema.grosorBorde
        );
        MinimalUI.Colocar(
            panel.rectTransform,
            new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 42f),
            new Vector2(1500f, 300f)
        );

        RectTransform retrato;

        if (capitulo != null)
        {
            retrato = MinimalUI.Motivo(
                panel.transform,
                capitulo.motivo,
                capitulo.colorAcento,
                150f
            );
        }
        else
        {
            retrato = MinimalUI.Rect(panel.transform, "Retrato");
            retrato.sizeDelta = new Vector2(150f, 150f);
            MinimalUI.Circulo(retrato, "Circulo", tema.acento, 120f);
        }

        MinimalUI.Colocar(
            retrato,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(-620f, 0f),
            new Vector2(150f, 150f)
        );

        hablante = MinimalUI.Texto(
            panel.transform,
            "Hablante",
            "",
            22f,
            tema.acento,
            TextAlignmentOptions.Left
        );
        hablante.characterSpacing = 3f;
        MinimalUI.Colocar(
            hablante.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 0.5f),
            new Vector2(-430f, 95f),
            new Vector2(1000f, 32f)
        );

        texto = MinimalUI.Texto(
            panel.transform,
            "Texto",
            "",
            24f,
            tema.texto,
            TextAlignmentOptions.TopLeft
        );
        texto.enableWordWrapping = true;
        texto.overflowMode = TextOverflowModes.Overflow;
        MinimalUI.Colocar(
            texto.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 1f),
            new Vector2(-430f, 60f),
            new Vector2(1000f, 160f)
        );

        Button continuar = MinimalUI.Boton(
            panel.transform,
            "Continuar",
            "Continuar",
            new Vector2(180f, 40f),
            Avanzar,
            false
        );
        MinimalUI.Colocar(
            continuar.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(700f, -118f),
            new Vector2(180f, 40f)
        );

        TextMeshProUGUI pista = MinimalUI.Texto(
            panel.transform,
            "Pista",
            "Click / Espacio",
            13f,
            new Color(tema.textoSecundario.r, tema.textoSecundario.g, tema.textoSecundario.b, 0.65f),
            TextAlignmentOptions.Right
        );
        MinimalUI.Colocar(
            pista.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(490f, -118f),
            new Vector2(160f, 24f)
        );

        Button saltarBoton = MinimalUI.Boton(
            canvas.transform,
            "SaltarBoton",
            "Saltar",
            new Vector2(130f, 36f),
            Saltar,
            false
        );
        MinimalUI.Colocar(
            saltarBoton.GetComponent<RectTransform>(),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-40f, -34f),
            new Vector2(130f, 36f)
        );
    }

    private IEnumerator Reproducir()
    {
        float inicio = Time.unscaledTime;

        while (Time.unscaledTime - inicio < 0.25f)
        {
            if (grupo == null)
                yield break;

            grupo.alpha = Mathf.Clamp01((Time.unscaledTime - inicio) / 0.25f);
            yield return null;
        }

        if (grupo != null)
            grupo.alpha = 1f;

        bloqueo = Time.unscaledTime + 0.3f;

        foreach (StoryBeat beat in secuencia.beats)
        {
            if (saltar || beat == null)
                break;

            if (hablante != null)
            {
                hablante.text = beat.hablante;
                hablante.gameObject.SetActive(!string.IsNullOrEmpty(beat.hablante));
            }

            if (texto != null)
            {
                texto.text = beat.texto;
                texto.maxVisibleCharacters = 0;
            }

            int total = beat.texto != null ? beat.texto.Length : 0;
            float visibles = 0f;
            bool lineaCompleta = false;

            while (!lineaCompleta && !saltar)
            {
                if (texto == null || grupo == null)
                    yield break;

                if (Time.unscaledTime > bloqueo && HayEntrada())
                {
                    visibles = total;
                    texto.maxVisibleCharacters = total;
                    lineaCompleta = true;
                    bloqueo = Time.unscaledTime + 0.15f;
                    break;
                }

                visibles += 42f * Time.unscaledDeltaTime;
                texto.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(visibles));

                if (visibles >= total)
                    lineaCompleta = true;

                yield return null;
            }

            if (saltar || texto == null)
                break;

            if (beat.esperarInput)
            {
                while (!saltar && !(Time.unscaledTime > bloqueo && HayEntrada()))
                    yield return null;
            }
            else
            {
                float espera = Mathf.Max(0.2f, beat.pausa);
                float tiempo = 0f;

                while (tiempo < espera && !saltar)
                {
                    if (Time.unscaledTime > bloqueo && HayEntrada())
                        break;

                    tiempo += Time.unscaledDeltaTime;
                    yield return null;
                }
            }

            bloqueo = Time.unscaledTime + 0.15f;
        }

        float salida = Time.unscaledTime;

        while (Time.unscaledTime - salida < 0.2f)
        {
            if (grupo == null)
                break;

            grupo.alpha = 1f - Mathf.Clamp01((Time.unscaledTime - salida) / 0.2f);
            yield return null;
        }

        Cerrar();
    }

    public void Avanzar()
    {
        if (bloqueo <= Time.unscaledTime)
            forzarAvance = true;
    }

    public void Saltar()
    {
        saltar = true;
    }

    private bool HayEntrada()
    {
        if (forzarAvance)
        {
            forzarAvance = false;
            return true;
        }

        if (Keyboard.current != null &&
            (Keyboard.current.spaceKey.wasPressedThisFrame ||
             Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.numpadEnterKey.wasPressedThisFrame))
            return true;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        return false;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            saltar = true;
    }

    private void Cerrar()
    {
        if (!restaurado)
        {
            restaurado = true;
            Time.timeScale = tiempoAnterior;
        }

        Activo = false;

        if (alTerminar != null)
        {
            Action callback = alTerminar;
            alTerminar = null;
            callback();
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (!restaurado)
        {
            restaurado = true;
            Time.timeScale = tiempoAnterior;
        }

        Activo = false;
    }
}
