using UnityEngine;

/// <summary>
/// Paleta, tipografía y medidas de toda la interfaz.
/// Se edita desde LUCID > Panel de control > Tema, sin tocar escenas.
/// </summary>
[CreateAssetMenu(fileName = "ThemeConfig", menuName = "LUCID/Tema")]
public class ThemeConfig : ScriptableObject
{
    [Header("Colores base")]
    public Color fondo = new Color(0.043f, 0.047f, 0.063f, 1f);
    public Color fondoSecundario = new Color(0.071f, 0.078f, 0.102f, 1f);
    public Color panel = new Color(0.082f, 0.094f, 0.129f, 1f);
    public Color borde = new Color(0.227f, 0.255f, 0.321f, 1f);
    public Color texto = new Color(0.910f, 0.902f, 0.882f, 1f);
    public Color textoSecundario = new Color(0.541f, 0.576f, 0.651f, 1f);
    public Color acento = new Color(0.498f, 0.820f, 0.878f, 1f);
    public Color acentoSuave = new Color(0.165f, 0.290f, 0.321f, 1f);
    public Color peligro = new Color(0.784f, 0.420f, 0.478f, 1f);
    public Color exito = new Color(0.608f, 0.820f, 0.659f, 1f);

    [Header("Tipografía")]
    public float tamanoTitulo = 96f;
    public float tamanoTituloSeleccion = 52f;
    public float tamanoTituloTarjeta = 26f;
    public float tamanoSubtitulo = 26f;
    public float tamanoBoton = 24f;
    public float tamanoCuerpo = 20f;
    public float tamanoDescripcionTarjeta = 15f;
    public float tamanoPie = 14f;

    [Header("Medidas")]
    public float anchoBoton = 420f;
    public float altoBoton = 64f;
    public float espacioBoton = 12f;
    public float anchoTarjeta = 380f;
    public float altoTarjeta = 240f;
    public float espacioTarjeta = 24f;
    public float grosorBorde = 1f;

    [Header("Animación")]
    public float duracionFade = 0.55f;
}
