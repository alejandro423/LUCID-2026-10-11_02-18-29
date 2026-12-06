using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Genera decoración estática procedural detrás del nivel: estrellas,
/// fragmentos, líneas y un motivo grande del capítulo. No tiene colliders
/// ni se puede tocar; solo hace que el fondo se vea menos vacío.
/// </summary>
[AddComponentMenu("LUCID/Decoración de capítulo")]
public class DecoracionCapitulo : MonoBehaviour
{
    [Header("Comportamiento")]
    [SerializeField] private bool seguirCamara = true;
    [SerializeField] private float profundidad = 10f;
    [SerializeField] private int ordenFondo = -20;
    [SerializeField] private int semilla = 12345;

    [Tooltip("Si está activo, las formas ya fueron creadas en el editor y no se regeneran al dar Play.")]
    [SerializeField] private bool generadoEnEscena;

    private Camera camara;
    private ChapterDefinition capitulo;
    private bool construido;

    private void Start()
    {
        camara = Camera.main;

        if (camara == null)
            return;

        if (generadoEnEscena)
        {
            construido = true;
            return;
        }

        GameConfig config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        capitulo = config != null
            ? config.CapituloPorEscena(SceneManager.GetActiveScene().name)
            : null;

        if (capitulo != null && !capitulo.decoracion)
            return;

        Construir();
        construido = true;
    }

    /// <summary>
    /// Crea las formas en la escena de edición para que se puedan mover a mano.
    /// Se llama desde LUCID > 8. Hornear decoración de la escena activa.
    /// </summary>
    public void GenerarEnEscena()
    {
        if (generadoEnEscena)
            return;

        camara = Camera.main;

        if (camara == null)
        {
            Debug.LogError("DecoracionCapitulo: no hay Main Camera en la escena.");
            return;
        }

        GameConfig config = Resources.Load<GameConfig>("Config/GameConfig");

        capitulo = config != null
            ? config.CapituloPorEscena(SceneManager.GetActiveScene().name)
            : null;

        if (capitulo != null && !capitulo.decoracion)
            return;

        Construir();
        generadoEnEscena = true;
        construido = true;

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private void LateUpdate()
    {
        if (!construido || camara == null)
            return;

        if (seguirCamara)
        {
            transform.position = new Vector3(
                camara.transform.position.x,
                camara.transform.position.y,
                profundidad
            );
        }
    }

    private void Construir()
    {
        ThemeConfig tema = MinimalUI.Tema;

        Color color = capitulo != null ? capitulo.color : tema.acento;
        MotivoVisual motivo = capitulo != null ? capitulo.motivo : MotivoVisual.Circulo;
        int cantidad = capitulo != null ? Mathf.Max(0, capitulo.cantidadDecor) : 18;
        float intensidad = capitulo != null ? Mathf.Clamp01(capitulo.intensidadDecor) : 0.16f;

        System.Random azar = new System.Random(semilla);

        float alto = camara.orthographicSize * 2f;
        float ancho = alto * camara.aspect;

        for (int i = 0; i < cantidad; i++)
        {
            float x = ((float)azar.NextDouble() * 2f - 1f) * ancho * 0.68f;
            float y = ((float)azar.NextDouble() * 2f - 1f) * alto * 0.68f;

            int tipo = azar.Next(0, 10);
            float tamano = 0.25f + (float)azar.NextDouble() * 1.8f;
            float alfa = intensidad * (0.25f + (float)azar.NextDouble() * 0.75f);
            Color colorForma = new Color(color.r, color.g, color.b, alfa);

            bool permitirEngranaje = motivo == MotivoVisual.Engranaje;

            if (tipo <= 3)
            {
                CrearForma(MinimalUI.SpriteCirculo, colorForma, new Vector2(x, y), tamano, azar);
            }
            else if (tipo <= 6)
            {
                CrearForma(MinimalUI.SpriteTriangulo, colorForma, new Vector2(x, y), tamano, azar);
            }
            else if (tipo == 7 && permitirEngranaje)
            {
                CrearForma(MinimalUI.SpriteEngranaje, colorForma, new Vector2(x, y), tamano, azar);
            }
            else if (tipo <= 8)
            {
                CrearLinea(colorForma, new Vector2(x, y), tamano * 2f, azar);
            }
            else
            {
                CrearForma(MinimalUI.SpriteCuadrado, colorForma, new Vector2(x, y), tamano * 0.7f, azar);
            }
        }

        if (capitulo == null || capitulo.motivoGrande)
            CrearMotivoGrande(color, motivo, intensidad, alto);
    }

    private void CrearForma(Sprite sprite, Color color, Vector2 posicion, float tamano, System.Random azar)
    {
        GameObject objeto = new GameObject("Decoracion_" + sprite.name);
        objeto.transform.SetParent(transform, false);
        objeto.transform.localPosition = new Vector3(posicion.x, posicion.y, 0f);

        SpriteRenderer render = objeto.AddComponent<SpriteRenderer>();
        render.sprite = sprite;
        render.color = color;
        render.sortingOrder = ordenFondo;

        float anchoSprite = Mathf.Max(0.001f, sprite.bounds.size.x);
        float escala = tamano / anchoSprite;

        objeto.transform.localScale = Vector3.one * escala;

        if (sprite != MinimalUI.SpriteCirculo && sprite != MinimalUI.SpriteEngranaje)
            objeto.transform.localRotation = Quaternion.Euler(0f, 0f, (float)azar.NextDouble() * 360f);
    }

    private void CrearLinea(Color color, Vector2 posicion, float largo, System.Random azar)
    {
        GameObject objeto = new GameObject("Decoracion_Linea");
        objeto.transform.SetParent(transform, false);
        objeto.transform.localPosition = new Vector3(posicion.x, posicion.y, 0f);
        objeto.transform.localRotation = Quaternion.Euler(0f, 0f, (float)azar.NextDouble() * 360f);

        SpriteRenderer render = objeto.AddComponent<SpriteRenderer>();
        render.sprite = MinimalUI.SpriteCuadrado;
        render.color = color;
        render.sortingOrder = ordenFondo;

        objeto.transform.localScale = new Vector3(largo, 0.025f + (float)azar.NextDouble() * 0.04f, 1f);
    }

    private void CrearMotivoGrande(Color color, MotivoVisual motivo, float intensidad, float alto)
    {
        GameObject raiz = new GameObject("MotivoGrande");
        raiz.transform.SetParent(transform, false);
        raiz.transform.localPosition = new Vector3(0f, alto * 0.34f, 0f);

        Color colorMotivo = new Color(color.r, color.g, color.b, intensidad * 0.45f);
        Color colorPupila = new Color(0.01f, 0.012f, 0.02f, Mathf.Clamp01(intensidad * 1.2f));

        switch (motivo)
        {
            case MotivoVisual.Ojo:
            {
                SpriteRenderer ojo = CrearSprite(raiz.transform, MinimalUI.SpriteCirculo, colorMotivo, 5.2f);
                ojo.sortingOrder = ordenFondo + 1;

                SpriteRenderer pupila = CrearSprite(raiz.transform, MinimalUI.SpriteCirculo, colorPupila, 2.2f);
                pupila.sortingOrder = ordenFondo + 2;
                break;
            }

            case MotivoVisual.Engranaje:
            {
                SpriteRenderer engranaje = CrearSprite(raiz.transform, MinimalUI.SpriteEngranaje, colorMotivo, 5.8f);
                engranaje.sortingOrder = ordenFondo + 1;
                break;
            }

            case MotivoVisual.Puerta:
            {
                SpriteRenderer puerta = CrearSprite(raiz.transform, MinimalUI.SpriteCuadrado, colorMotivo, 4.8f);
                puerta.transform.localScale = new Vector3(2.4f, 4.6f, 1f);
                puerta.sortingOrder = ordenFondo + 1;

                SpriteRenderer hueco = CrearSprite(raiz.transform, MinimalUI.SpriteCuadrado, colorPupila, 4.8f);
                hueco.transform.localScale = new Vector3(1.5f, 3.4f, 1f);
                hueco.transform.localPosition = new Vector3(0f, -0.1f, 0f);
                hueco.sortingOrder = ordenFondo + 2;
                break;
            }

            case MotivoVisual.Onda:
            {
                SpriteRenderer anillo = CrearSprite(raiz.transform, MinimalUI.SpriteAnillo, colorMotivo, 5.6f);
                anillo.sortingOrder = ordenFondo + 1;
                break;
            }

            case MotivoVisual.Triangulo:
            {
                SpriteRenderer triangulo = CrearSprite(raiz.transform, MinimalUI.SpriteTriangulo, colorMotivo, 5.4f);
                triangulo.sortingOrder = ordenFondo + 1;
                break;
            }

            case MotivoVisual.Cuadrado:
            {
                SpriteRenderer cuadrado = CrearSprite(raiz.transform, MinimalUI.SpriteCuadrado, colorMotivo, 4.4f);
                cuadrado.sortingOrder = ordenFondo + 1;
                break;
            }

            default:
            {
                SpriteRenderer circulo = CrearSprite(raiz.transform, MinimalUI.SpriteCirculo, colorMotivo, 5.2f);
                circulo.sortingOrder = ordenFondo + 1;
                break;
            }
        }
    }

    private SpriteRenderer CrearSprite(Transform padre, Sprite sprite, Color color, float tamano)
    {
        GameObject objeto = new GameObject("Motivo");
        objeto.transform.SetParent(padre, false);

        SpriteRenderer render = objeto.AddComponent<SpriteRenderer>();
        render.sprite = sprite;
        render.color = color;

        float anchoSprite = Mathf.Max(0.001f, sprite.bounds.size.x);
        objeto.transform.localScale = Vector3.one * (tamano / anchoSprite);

        return render;
    }
}
