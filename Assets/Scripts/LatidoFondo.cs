using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fondo pulsante para el capítulo Pulso: un anillo y un círculo que
/// laten detrás del nivel. No tiene collider.
/// </summary>
[AddComponentMenu("LUCID/Latido de fondo")]
public class LatidoFondo : MonoBehaviour
{
    [SerializeField] private float velocidad = 1.1f;
    [SerializeField] private float tamano = 5.5f;
    [SerializeField] private float intensidad = 0.08f;

    private Camera camara;
    private SpriteRenderer anillo;
    private SpriteRenderer circulo;
    private Color color;

    private void Start()
    {
        camara = Camera.main;

        if (camara == null)
            return;

        GameConfig config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        ChapterDefinition capitulo = config != null
            ? config.CapituloPorEscena(SceneManager.GetActiveScene().name)
            : null;

        color = capitulo != null ? capitulo.colorAcento : MinimalUI.Tema.peligro;

        anillo = CrearSprite("LatidoAnillo", MinimalUI.SpriteAnillo, 0);
        circulo = CrearSprite("LatidoCirculo", MinimalUI.SpriteCirculo, -1);

        Actualizar(0f);
    }

    private SpriteRenderer CrearSprite(string nombre, Sprite sprite, int orden)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(transform, false);

        SpriteRenderer render = objeto.AddComponent<SpriteRenderer>();
        render.sprite = sprite;
        render.color = new Color(color.r, color.g, color.b, intensidad);
        render.sortingOrder = -18 + orden;

        return render;
    }

    private void LateUpdate()
    {
        if (camara == null)
            return;

        transform.position = new Vector3(
            camara.transform.position.x,
            camara.transform.position.y,
            8f
        );

        float fase = Mathf.Repeat(Time.time * velocidad, 1f);
        float pulso =
            Mathf.Exp(-fase * 7f) +
            0.55f * Mathf.Exp(-Mathf.Max(0f, fase - 0.18f) * 9f);

        Actualizar(pulso);
    }

    private void Actualizar(float pulso)
    {
        if (anillo == null || circulo == null)
            return;

        float escala = tamano * (1f + pulso * 0.09f);

        float anchoAnillo = Mathf.Max(0.001f, anillo.sprite.bounds.size.x);
        anillo.transform.localScale = Vector3.one * (escala / anchoAnillo);

        float anchoCirculo = Mathf.Max(0.001f, circulo.sprite.bounds.size.x);
        circulo.transform.localScale = Vector3.one * ((escala * 0.72f) / anchoCirculo);

        Color colorAnillo = color;
        colorAnillo.a = intensidad * (0.55f + pulso * 0.9f);
        anillo.color = colorAnillo;

        Color colorCirculo = color;
        colorCirculo.a = intensidad * (0.18f + pulso * 0.45f);
        circulo.color = colorCirculo;
    }
}
