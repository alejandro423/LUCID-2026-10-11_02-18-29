using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Aplica un tinte de color del capítulo sobre la cámara del juego.
/// Queda debajo del HUD y no bloquea clics.
/// </summary>
[AddComponentMenu("LUCID/Tinte de capítulo")]
public class TinteCapitulo : MonoBehaviour
{
    [SerializeField] private float intensidad = 0.02f;

    private void Start()
    {
        GameConfig config = GameFlow.Instancia != null
            ? GameFlow.Instancia.Config
            : Resources.Load<GameConfig>("Config/GameConfig");

        ChapterDefinition capitulo = config != null
            ? config.CapituloPorEscena(SceneManager.GetActiveScene().name)
            : null;

        Color color = capitulo != null ? capitulo.color : MinimalUI.Tema.acento;
        float valor = capitulo != null ? capitulo.intensidadTinte : intensidad;

        if (Camera.main != null)
            Camera.main.backgroundColor = Color.Lerp(Color.black, color, valor * 0.15f);

        Canvas canvas = MinimalUI.Canvas(transform, "CanvasTinte", -10);
        Image tinte = MinimalUI.Imagen(
            canvas.transform,
            "Tinte",
            new Color(color.r, color.g, color.b, valor),
            false
        );

        MinimalUI.Estirar(tinte.rectTransform);
    }
}
