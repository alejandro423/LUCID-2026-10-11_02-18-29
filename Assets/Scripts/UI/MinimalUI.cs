using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Fábrica de UI minimalista sin assets: paneles, botones, textos y motivos
/// se generan con formas y colores del ThemeConfig.
/// </summary>
public static class MinimalUI
{
    private static Sprite circulo;
    private static Sprite engranaje;
    private static Sprite triangulo;
    private static Sprite cuadrado;
    private static Sprite anillo;
    private static TMP_FontAsset fuente;
    private static ThemeConfig temaDefecto;

    public static ThemeConfig Tema
    {
        get
        {
            if (GameFlow.Instancia != null &&
                GameFlow.Instancia.Config != null &&
                GameFlow.Instancia.Config.tema != null)
                return GameFlow.Instancia.Config.tema;

            if (temaDefecto == null)
                temaDefecto = ScriptableObject.CreateInstance<ThemeConfig>();

            return temaDefecto;
        }
    }

    public static TMP_FontAsset Fuente
    {
        get
        {
            if (fuente != null)
                return fuente;

            fuente = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            if (fuente == null)
                fuente = TMP_Settings.defaultFontAsset;

            return fuente;
        }
    }

    public static Canvas Canvas(Transform padre, string nombre, int orden)
    {
        GameObject objeto = new GameObject(
            nombre,
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        objeto.transform.SetParent(padre, false);

        Canvas canvas = objeto.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = orden;

        CanvasScaler scaler = objeto.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    public static RectTransform Rect(Transform padre, string nombre)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform));
        objeto.transform.SetParent(padre, false);
        return objeto.GetComponent<RectTransform>();
    }

    public static Image Imagen(Transform padre, string nombre, Color color, bool raycast = false)
    {
        GameObject objeto = new GameObject(
            nombre,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        objeto.transform.SetParent(padre, false);

        Image imagen = objeto.GetComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = raycast;

        return imagen;
    }

    public static TextMeshProUGUI Texto(
        Transform padre,
        string nombre,
        string contenido,
        float tamano,
        Color color,
        TextAlignmentOptions alineacion = TextAlignmentOptions.Center)
    {
        GameObject objeto = new GameObject(
            nombre,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );

        objeto.transform.SetParent(padre, false);

        TextMeshProUGUI texto = objeto.GetComponent<TextMeshProUGUI>();
        texto.font = Fuente;
        texto.text = contenido;
        texto.fontSize = tamano;
        texto.color = color;
        texto.alignment = alineacion;
        texto.raycastTarget = false;
        texto.enableWordWrapping = true;
        texto.overflowMode = TextOverflowModes.Overflow;

        return texto;
    }

    public static void Estirar(RectTransform rect, float izquierda = 0f, float abajo = 0f, float derecha = 0f, float arriba = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(izquierda, abajo);
        rect.offsetMax = new Vector2(-derecha, -arriba);
    }

    public static void Colocar(RectTransform rect, Vector2 ancla, Vector2 pivote, Vector2 posicion, Vector2 tamano)
    {
        rect.anchorMin = ancla;
        rect.anchorMax = ancla;
        rect.pivot = pivote;
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;
    }

    public static void Borde(RectTransform padre, Color color, float grosor)
    {
        if (grosor <= 0f || color.a <= 0f)
            return;

        Image arriba = Imagen(padre, "BordeArriba", color);
        arriba.rectTransform.anchorMin = new Vector2(0f, 1f);
        arriba.rectTransform.anchorMax = new Vector2(1f, 1f);
        arriba.rectTransform.pivot = new Vector2(0.5f, 1f);
        arriba.rectTransform.anchoredPosition = Vector2.zero;
        arriba.rectTransform.sizeDelta = new Vector2(0f, grosor);

        Image abajo = Imagen(padre, "BordeAbajo", color);
        abajo.rectTransform.anchorMin = new Vector2(0f, 0f);
        abajo.rectTransform.anchorMax = new Vector2(1f, 0f);
        abajo.rectTransform.pivot = new Vector2(0.5f, 0f);
        abajo.rectTransform.anchoredPosition = Vector2.zero;
        abajo.rectTransform.sizeDelta = new Vector2(0f, grosor);

        Image izquierda = Imagen(padre, "BordeIzquierda", color);
        izquierda.rectTransform.anchorMin = new Vector2(0f, 0f);
        izquierda.rectTransform.anchorMax = new Vector2(0f, 1f);
        izquierda.rectTransform.pivot = new Vector2(0f, 0.5f);
        izquierda.rectTransform.anchoredPosition = Vector2.zero;
        izquierda.rectTransform.sizeDelta = new Vector2(grosor, 0f);

        Image derecha = Imagen(padre, "BordeDerecha", color);
        derecha.rectTransform.anchorMin = new Vector2(1f, 0f);
        derecha.rectTransform.anchorMax = new Vector2(1f, 1f);
        derecha.rectTransform.pivot = new Vector2(1f, 0.5f);
        derecha.rectTransform.anchoredPosition = Vector2.zero;
        derecha.rectTransform.sizeDelta = new Vector2(grosor, 0f);
    }

    public static Image Panel(Transform padre, string nombre, Color color, Color colorBorde, float grosor = 1f)
    {
        Image panel = Imagen(padre, nombre, color, true);
        Borde(panel.rectTransform, colorBorde, grosor);
        return panel;
    }

    public static Button Boton(
        Transform padre,
        string nombre,
        string etiqueta,
        Vector2 tamano,
        UnityAction alHacerClic,
        bool primario = false)
    {
        ThemeConfig tema = Tema;
        Color colorFondo = primario ? tema.acento : tema.panel;
        Color colorTexto = primario ? tema.fondo : tema.texto;

        Image fondo = Imagen(padre, nombre, colorFondo, true);
        fondo.rectTransform.sizeDelta = tamano;

        Button boton = fondo.gameObject.AddComponent<Button>();
        boton.targetGraphic = fondo;
        boton.transition = Selectable.Transition.ColorTint;

        ColorBlock colores = boton.colors;
        colores.normalColor = Color.white;
        colores.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
        colores.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        colores.selectedColor = colores.highlightedColor;
        colores.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.45f);
        colores.colorMultiplier = 1f;
        colores.fadeDuration = 0.08f;
        boton.colors = colores;

        if (alHacerClic != null)
            boton.onClick.AddListener(alHacerClic);

        if (!primario)
            Borde(fondo.rectTransform, tema.borde, tema.grosorBorde);

        TextMeshProUGUI texto = Texto(
            fondo.rectTransform,
            "Label",
            etiqueta,
            tema.tamanoBoton,
            colorTexto,
            TextAlignmentOptions.Center
        );

        texto.enableWordWrapping = false;
        Estirar(texto.rectTransform, 18f, 0f, 18f, 0f);

        return boton;
    }

    public static Image Circulo(Transform padre, string nombre, Color color, float tamano)
    {
        Image imagen = Imagen(padre, nombre, color);
        imagen.sprite = SpriteCirculo;
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = true;
        imagen.rectTransform.sizeDelta = new Vector2(tamano, tamano);
        return imagen;
    }

    public static Image Anillo(Transform padre, string nombre, Color color, float tamano)
    {
        Image imagen = Imagen(padre, nombre, color);
        imagen.sprite = SpriteAnillo;
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = true;
        imagen.rectTransform.sizeDelta = new Vector2(tamano, tamano);
        return imagen;
    }

    public static void Estrellas(
        Transform padre,
        int cantidad,
        Color color,
        float ancho,
        float alto,
        int semilla)
    {
        System.Random azar = new System.Random(semilla);

        for (int i = 0; i < cantidad; i++)
        {
            float x = ((float)azar.NextDouble() * 2f - 1f) * ancho * 0.5f;
            float y = ((float)azar.NextDouble() * 2f - 1f) * alto * 0.5f;
            float tamano = 2f + (float)azar.NextDouble() * 4f;
            float alfa = color.a * (0.35f + (float)azar.NextDouble() * 0.65f);

            Image punto = Circulo(
                padre,
                "Estrella" + i,
                new Color(color.r, color.g, color.b, alfa),
                tamano
            );

            Colocar(
                punto.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(x, y),
                new Vector2(tamano, tamano)
            );
        }
    }

    public static void Lineas(
        Transform padre,
        int cantidad,
        Color color,
        float ancho,
        float alto,
        int semilla)
    {
        System.Random azar = new System.Random(semilla);

        for (int i = 0; i < cantidad; i++)
        {
            float x = ((float)azar.NextDouble() * 2f - 1f) * ancho * 0.5f;
            float y = ((float)azar.NextDouble() * 2f - 1f) * alto * 0.5f;
            float largo = 80f + (float)azar.NextDouble() * 260f;
            float angulo = (float)azar.NextDouble() * 360f;
            float grosor = 1f;

            Image linea = Imagen(padre, "LineaDecor" + i, color);
            linea.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            linea.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            linea.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            linea.rectTransform.anchoredPosition = new Vector2(x, y);
            linea.rectTransform.sizeDelta = new Vector2(largo, grosor);
            linea.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }

    public static RectTransform Motivo(Transform padre, MotivoVisual motivo, Color color, float tamano)
    {
        RectTransform raiz = Rect(padre, "Motivo");
        raiz.sizeDelta = new Vector2(tamano, tamano);

        switch (motivo)
        {
            case MotivoVisual.Ojo:
            {
                Circulo(raiz, "Ojo", color, tamano);
                Circulo(raiz, "Pupila", Tema.fondo, tamano * 0.44f);
                Image brillo = Circulo(raiz, "Brillo", Tema.texto, tamano * 0.13f);
                brillo.rectTransform.anchoredPosition = new Vector2(-tamano * 0.13f, tamano * 0.13f);
                break;
            }

            case MotivoVisual.Engranaje:
            {
                Image engranajeImagen = Imagen(raiz, "Engranaje", color);
                engranajeImagen.sprite = SpriteEngranaje;
                engranajeImagen.preserveAspect = true;
                engranajeImagen.rectTransform.sizeDelta = new Vector2(tamano, tamano);
                break;
            }

            case MotivoVisual.Puerta:
            {
                Image puerta = Imagen(raiz, "Puerta", color);
                puerta.rectTransform.sizeDelta = new Vector2(tamano * 0.52f, tamano * 0.82f);

                Image hueco = Imagen(puerta.rectTransform, "Hueco", Tema.fondo);
                hueco.rectTransform.sizeDelta = new Vector2(tamano * 0.34f, tamano * 0.66f);

                Image picaporte = Circulo(puerta.rectTransform, "Picaporte", Tema.texto, tamano * 0.08f);
                picaporte.rectTransform.anchoredPosition = new Vector2(tamano * 0.15f, -tamano * 0.02f);
                break;
            }

            case MotivoVisual.Cuadrado:
            {
                Image cuadrado = Imagen(raiz, "Cuadrado", color);
                cuadrado.rectTransform.sizeDelta = new Vector2(tamano * 0.82f, tamano * 0.82f);
                break;
            }

            case MotivoVisual.Triangulo:
            {
                Image tri = Imagen(raiz, "Triangulo", color);
                tri.sprite = SpriteTriangulo;
                tri.preserveAspect = true;
                tri.rectTransform.sizeDelta = new Vector2(tamano, tamano);
                break;
            }

            case MotivoVisual.Onda:
            {
                for (int i = 0; i < 3; i++)
                {
                    Image linea = Imagen(raiz, "Onda" + i, color);
                    linea.rectTransform.sizeDelta = new Vector2(tamano, Mathf.Max(2f, tamano * 0.05f));
                    linea.rectTransform.anchoredPosition = new Vector2((i - 1) * tamano * 0.06f, (i - 1) * tamano * 0.22f);
                }
                break;
            }

            default:
                Circulo(raiz, "Circulo", color, tamano);
                break;
        }

        return raiz;
    }

    public static Sprite SpriteCirculo
    {
        get
        {
            if (circulo == null)
                circulo = CrearCirculo();

            return circulo;
        }
    }

    public static Sprite SpriteEngranaje
    {
        get
        {
            if (engranaje == null)
                engranaje = CrearEngranaje();

            return engranaje;
        }
    }

    public static Sprite SpriteTriangulo
    {
        get
        {
            if (triangulo == null)
                triangulo = CrearTriangulo();

            return triangulo;
        }
    }

    public static Sprite SpriteCuadrado
    {
        get
        {
            if (cuadrado == null)
                cuadrado = CrearCuadrado();

            return cuadrado;
        }
    }

    public static Sprite SpriteAnillo
    {
        get
        {
            if (anillo == null)
                anillo = CrearAnillo();

            return anillo;
        }
    }

    private static Sprite CrearCirculo()
    {
        const int lado = 128;
        Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;

        Vector2 centro = new Vector2((lado - 1) * 0.5f, (lado - 1) * 0.5f);
        float radio = lado * 0.5f - 1f;

        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float distancia = Vector2.Distance(new Vector2(x, y), centro);
                float alfa = Mathf.Clamp01(radio - distancia + 0.5f);
                textura.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), 100f);
    }

    private static Sprite CrearEngranaje()
    {
        const int lado = 128;
        Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;

        Vector2 centro = new Vector2((lado - 1) * 0.5f, (lado - 1) * 0.5f);

        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                Vector2 punto = new Vector2(x, y) - centro;
                float distancia = punto.magnitude;
                float angulo = Mathf.Atan2(punto.y, punto.x);

                float diente = Mathf.Sin(angulo * 8f);
                float radioExterior = diente > 0f ? 60f : 48f;
                float alfa = distancia <= radioExterior && distancia >= 16f ? 1f : 0f;

                textura.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), 100f);
    }

    private static Sprite CrearTriangulo()
    {
        const int lado = 128;
        Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < lado; y++)
        {
            float progreso = Mathf.InverseLerp(12f, 116f, y);
            float mitad = Mathf.Lerp(0f, 54f, progreso);

            for (int x = 0; x < lado; x++)
            {
                float alfa = Mathf.Abs(x - lado * 0.5f) <= mitad ? 1f : 0f;
                textura.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), 100f);
    }

    private static Sprite CrearCuadrado()
    {
        Texture2D textura = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
                textura.SetPixel(x, y, Color.white);
        }

        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
    }

    private static Sprite CrearAnillo()
    {
        const int lado = 128;
        Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;

        Vector2 centro = new Vector2((lado - 1) * 0.5f, (lado - 1) * 0.5f);

        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float distancia = Vector2.Distance(new Vector2(x, y), centro);
                float alfa = 0f;

                if (distancia <= 62f && distancia >= 50f)
                    alfa = 1f;
                else if (distancia < 50f && distancia > 48f)
                    alfa = Mathf.Clamp01(distancia - 48f);
                else if (distancia > 62f && distancia < 64f)
                    alfa = Mathf.Clamp01(64f - distancia);

                textura.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), 100f);
    }
}
