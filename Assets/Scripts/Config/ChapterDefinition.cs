using UnityEngine;

public enum MotivoVisual
{
    Circulo,
    Ojo,
    Engranaje,
    Puerta,
    Cuadrado,
    Triangulo,
    Onda
}

/// <summary>
/// Un capítulo del juego. Todo lo que cambia entre niveles vive acá:
/// nombre, escena, color, motivo visual, textos de historia y cuál sigue.
/// Se edita desde LUCID > Panel de control > Capítulos.
/// </summary>
[CreateAssetMenu(fileName = "Chapter", menuName = "LUCID/Capítulo")]
public class ChapterDefinition : ScriptableObject
{
    [Header("Identidad")]
    [Tooltip("Clave interna para guardar el progreso. No la cambies si ya hay una partida.")]
    public string id = "capitulo";

    [Tooltip("Número visible en el menú y en la tarjeta de capítulo.")]
    public int numero = 1;

    public string titulo = "Capítulo";
    public string subtitulo = "";

    [TextArea(2, 4)]
    public string descripcion = "";

    [Header("Escena")]
    [Tooltip("Nombre exacto de la escena en Build Settings, por ejemplo SampleScene.")]
    public string escena = "";

    [Header("Lenguaje visual")]
    public MotivoVisual motivo = MotivoVisual.Circulo;
    public Color color = Color.white;
    public Color colorAcento = Color.cyan;

    [Header("Flujo")]
    [Tooltip("Si está activo, el capítulo se puede jugar desde el principio.")]
    public bool desbloqueadoAlInicio = false;

    [Tooltip("Capítulo que se carga al terminar este. Si está vacío, usa el siguiente de la lista.")]
    public ChapterDefinition siguiente;

    [Header("Historia")]
    [TextArea(3, 8)]
    public string textoIntro = "";

    [TextArea(3, 8)]
    public string textoOutro = "";

    [Tooltip("Si está asignada, reemplaza la tarjeta simple de intro por el panel de historia 2D.")]
    public StorySequence historiaIntro;

    [Tooltip("Si está asignada, reemplaza la tarjeta simple de outro por el panel de historia 2D.")]
    public StorySequence historiaOutro;

    [Tooltip("Secuencia opcional para usar dentro del nivel con StoryTrigger.")]
    public StorySequence historia;

    [Header("Pista del HUD")]
    [Tooltip("Si está vacío, el HUD usa su texto por defecto.")]
    public string pista = "";

    [Header("Decoración procedural")]
    public bool decoracion = true;

    [Range(0, 40)]
    public int cantidadDecor = 18;

    [Range(0f, 0.5f)]
    public float intensidadDecor = 0.07f;

    [Range(0f, 0.4f)]
    public float intensidadTinte = 0.008f;

    public bool motivoGrande = true;
}
