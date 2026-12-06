#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class LucidValidationResult
{
    public readonly string mensaje;
    public readonly bool esError;
    public readonly bool esAdvertencia;

    public LucidValidationResult(string mensaje, bool esError = false, bool esAdvertencia = false)
    {
        this.mensaje = mensaje;
        this.esError = esError;
        this.esAdvertencia = esAdvertencia;
    }
}

public static class LucidValidator
{
    public static List<LucidValidationResult> Validar(GameConfig config)
    {
        List<LucidValidationResult> resultados = new List<LucidValidationResult>();

        if (config == null)
        {
            resultados.Add(new LucidValidationResult("No hay GameConfig. Usá LUCID > 1. Crear o reparar configuración.", true));
            return resultados;
        }

        string rutaConfig = AssetDatabase.GetAssetPath(config);

        if (rutaConfig != LucidAssets.ConfigPath)
        {
            resultados.Add(new LucidValidationResult(
                "La configuración no está en Assets/Resources/Config/GameConfig.asset. GameFlow no la va a encontrar en el build.",
                true
            ));
        }
        else
        {
            resultados.Add(new LucidValidationResult("Configuración en la ruta correcta de Resources."));
        }

        if (config.tema == null)
            resultados.Add(new LucidValidationResult("Falta el ThemeConfig. Los colores van a usar los valores por defecto.", true));
        else
            resultados.Add(new LucidValidationResult("Tema asignado."));

        if (config.capitulos == null || config.capitulos.Count == 0)
        {
            resultados.Add(new LucidValidationResult("La lista de capítulos está vacía.", true));
            return resultados;
        }

        HashSet<string> ids = new HashSet<string>();
        HashSet<string> escenas = new HashSet<string>();

        for (int i = 0; i < config.capitulos.Count; i++)
        {
            ChapterDefinition capitulo = config.capitulos[i];

            if (capitulo == null)
            {
                resultados.Add(new LucidValidationResult("El capítulo en la posición " + (i + 1) + " está vacío.", true));
                continue;
            }

            if (string.IsNullOrEmpty(capitulo.id))
                resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": falta el id.", true));
            else if (!ids.Add(capitulo.id))
                resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": el id '" + capitulo.id + "' está repetido.", true));

            if (string.IsNullOrEmpty(capitulo.titulo))
                resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": falta el título.", true));

            if (string.IsNullOrEmpty(capitulo.escena))
            {
                resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + " (" + capitulo.titulo + "): falta la escena.", true));
            }
            else
            {
                if (!escenas.Add(capitulo.escena))
                    resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": la escena '" + capitulo.escena + "' se repite.", false, true));

                string rutaEscena = "Assets/Scenes/" + capitulo.escena + ".unity";

                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(rutaEscena) == null)
                    resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": no existe Assets/Scenes/" + capitulo.escena + ".unity.", true));
                else if (!EstaEnBuild(capitulo.escena))
                    resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": la escena '" + capitulo.escena + "' no está en Build Settings.", true));
            }

            if (capitulo.siguiente != null && !config.capitulos.Contains(capitulo.siguiente))
                resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": 'siguiente' apunta a un capítulo que no está en la lista.", true));

            if (string.IsNullOrEmpty(capitulo.textoIntro))
                resultados.Add(new LucidValidationResult("Capítulo " + (i + 1) + ": no tiene texto de intro.", false, true));
        }

        if (config.capitulos.Count > 6)
            resultados.Add(new LucidValidationResult("Hay más de 6 capítulos. La selección actual muestra una grilla de 3 columnas x 2 filas; a partir del séptimo puede quedar fuera de pantalla.", false, true));

        ValidarEscenaSistema(resultados, config.escenaMenu, "menú");
        ValidarEscenaSistema(resultados, config.escenaSeleccion, "selección de capítulos");
        ValidarEscenaSistema(resultados, config.escenaAjustes, "ajustes");
        ValidarEscenaSistema(resultados, config.escenaGameOver, "game over");

        if (!string.IsNullOrEmpty(config.escenaPrologo) && !EstaEnBuild(config.escenaPrologo))
            resultados.Add(new LucidValidationResult("El prólogo '" + config.escenaPrologo + "' no está en Build Settings.", true));

        if (!string.IsNullOrEmpty(config.escenaEpilogo) && !EstaEnBuild(config.escenaEpilogo))
            resultados.Add(new LucidValidationResult("El epílogo '" + config.escenaEpilogo + "' no está en Build Settings.", true));

        if (EstaEnBuild("JSAB") || EstaEnBuild("Nivel 1") || EstaEnBuild("nivel 2") ||
            EstaEnBuild("Nivel 3") || EstaEnBuild("Nivel 3 MIJA") || EstaEnBuild("Nivel 4") || EstaEnBuild("Juego"))
        {
            resultados.Add(new LucidValidationResult(
                "Todavía hay escenas viejas en Build Settings (JSAB, Nivel 1, nivel 2, Nivel 3, Nivel 3 MIJA, Nivel 4 o Juego). Usá LUCID > 2. Limpiar escenas de inicio.",
                false,
                true
            ));
        }

        if (resultados.TrueForAll(r => !r.esError))
            resultados.Add(new LucidValidationResult("Validación terminada: no hay errores bloqueantes."));

        return resultados;
    }

    private static void ValidarEscenaSistema(List<LucidValidationResult> resultados, string escena, string etiqueta)
    {
        if (string.IsNullOrEmpty(escena))
        {
            resultados.Add(new LucidValidationResult("Falta configurar la escena de " + etiqueta + ".", true));
            return;
        }

        string ruta = "Assets/Scenes/" + escena + ".unity";

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) == null)
            resultados.Add(new LucidValidationResult("No existe la escena de " + etiqueta + ": " + ruta, true));
        else if (!EstaEnBuild(escena))
            resultados.Add(new LucidValidationResult("La escena de " + etiqueta + " ('" + escena + "') no está en Build Settings.", true));
    }

    private static bool EstaEnBuild(string escena)
    {
        if (string.IsNullOrEmpty(escena))
            return false;

        foreach (EditorBuildSettingsScene item in EditorBuildSettings.scenes)
        {
            if (item == null || !item.enabled)
                continue;

            if (string.Equals(Path.GetFileNameWithoutExtension(item.path), escena, System.StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
#endif
