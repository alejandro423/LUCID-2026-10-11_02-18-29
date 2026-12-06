using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class TransicionEscena
{
    private static bool enCurso;

    public static void Cargar(string nombreEscena, string mensaje = "NIVEL COMPLETADO")
    {
        if (enCurso || string.IsNullOrEmpty(nombreEscena))
            return;

        enCurso = true;

        GameObject objeto = new GameObject("TransicionEscena");
        Object.DontDestroyOnLoad(objeto);
        objeto.AddComponent<TransicionEscenaUI>().Iniciar(nombreEscena, mensaje);
    }

    internal static void Liberar()
    {
        enCurso = false;
    }
}

public class TransicionEscenaUI : MonoBehaviour
{
    private const float DuracionEntrada = 0.45f;
    private const float DuracionSalida = 0.35f;
    private const float EsperaMensaje = 1.0f;

    private CanvasGroup grupo;

    public void Iniciar(string nombreEscena, string mensaje)
    {
        StartCoroutine(Secuencia(nombreEscena, mensaje));
    }

    private IEnumerator Secuencia(string nombreEscena, string mensaje)
    {
        CrearUI(mensaje);

        AudioManager.Victoria();
        Time.timeScale = 0f;
        AudioListener.pause = false;

        yield return Fundir(0f, 1f, DuracionEntrada);
        yield return new WaitForSecondsRealtime(EsperaMensaje);

        AsyncOperation carga = SceneManager.LoadSceneAsync(nombreEscena);
        while (carga != null && !carga.isDone)
            yield return null;

        Time.timeScale = 1f;

        yield return Fundir(1f, 0f, DuracionSalida);

        TransicionEscena.Liberar();
        Destroy(gameObject);
    }

    private IEnumerator Fundir(float desde, float hasta, float duracion)
    {
        float tiempo = 0f;
        grupo.alpha = desde;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, Mathf.Clamp01(tiempo / duracion));
            yield return null;
        }

        grupo.alpha = hasta;
    }

    private void CrearUI(string mensaje)
    {
        GameObject canvasObj = new GameObject(
            "Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)
        );
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32760;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject fondoObj = new GameObject("Fondo", typeof(Image));
        fondoObj.transform.SetParent(canvasObj.transform, false);

        Image fondo = fondoObj.GetComponent<Image>();
        fondo.color = Color.black;
        fondo.raycastTarget = true;

        RectTransform fondoRt = fondoObj.GetComponent<RectTransform>();
        fondoRt.anchorMin = Vector2.zero;
        fondoRt.anchorMax = Vector2.one;
        fondoRt.offsetMin = Vector2.zero;
        fondoRt.offsetMax = Vector2.zero;

        GameObject textoObj = new GameObject("Mensaje", typeof(Text));
        textoObj.transform.SetParent(canvasObj.transform, false);

        Text texto = textoObj.GetComponent<Text>();
        texto.text = string.IsNullOrEmpty(mensaje) ? "NIVEL COMPLETADO" : mensaje;
        texto.font = CargarFuente();
        texto.fontSize = 64;
        texto.fontStyle = FontStyle.Bold;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.color = Color.white;
        texto.raycastTarget = false;

        RectTransform textoRt = textoObj.GetComponent<RectTransform>();
        textoRt.anchorMin = Vector2.zero;
        textoRt.anchorMax = Vector2.one;
        textoRt.offsetMin = Vector2.zero;
        textoRt.offsetMax = Vector2.zero;

        grupo = canvasObj.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = true;
    }

    private static Font CargarFuente()
    {
        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (fuente == null)
            fuente = Font.CreateDynamicFontFromOSFont("Arial", 64);

        return fuente;
    }
}
