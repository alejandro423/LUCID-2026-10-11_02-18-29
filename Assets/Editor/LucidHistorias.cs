#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class LucidHistorias
{
    private const string Carpeta = "Assets/Config/Story";

    [MenuItem("LUCID/5. Crear historias de capítulos", priority = 60)]
    public static void CrearHistorias()
    {
        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(LucidAssets.ConfigPath);

        if (config == null)
        {
            Debug.LogError("LUCID: no hay GameConfig. Creá la configuración primero.");
            return;
        }

        AsegurarHistorias(config);
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("LUCID: historias de capítulos listas en " + Carpeta);
    }

    public static void AsegurarHistorias(GameConfig config)
    {
        if (config == null || config.capitulos == null)
            return;

        CrearCarpeta(Carpeta);

        foreach (ChapterDefinition capitulo in config.capitulos)
        {
            if (capitulo == null)
                continue;

            if (capitulo.historiaIntro == null)
            {
                capitulo.historiaIntro = CrearSecuencia(
                    capitulo.id + "_Intro",
                    capitulo.textoIntro,
                    LineaVoz(capitulo.id, true)
                );
                EditorUtility.SetDirty(capitulo);
            }

            if (capitulo.historiaOutro == null)
            {
                capitulo.historiaOutro = CrearSecuencia(
                    capitulo.id + "_Outro",
                    capitulo.textoOutro,
                    LineaVoz(capitulo.id, false)
                );
                EditorUtility.SetDirty(capitulo);
            }
        }
    }

    private static StorySequence CrearSecuencia(string nombre, string textoPrincipal, string lineaExtra)
    {
        string ruta = Carpeta + "/" + nombre + ".asset";
        StorySequence secuencia = AssetDatabase.LoadAssetAtPath<StorySequence>(ruta);

        if (secuencia == null)
        {
            secuencia = ScriptableObject.CreateInstance<StorySequence>();
            AssetDatabase.CreateAsset(secuencia, ruta);
        }

        secuencia.beats = new List<StoryBeat>();

        if (!string.IsNullOrEmpty(textoPrincipal))
        {
            secuencia.beats.Add(new StoryBeat
            {
                hablante = "",
                texto = textoPrincipal,
                pausa = 3f,
                esperarInput = true
            });
        }

        if (!string.IsNullOrEmpty(lineaExtra))
        {
            secuencia.beats.Add(new StoryBeat
            {
                hablante = lineaExtra.StartsWith("VOZ:") ? "VOZ" : "",
                texto = lineaExtra.StartsWith("VOZ:") ? lineaExtra.Substring(4).Trim() : lineaExtra,
                pausa = 3f,
                esperarInput = true
            });
        }

        EditorUtility.SetDirty(secuencia);
        return secuencia;
    }

    private static string LineaVoz(string id, bool esIntro)
    {
        switch (id)
        {
            case "despertar":
                return esIntro ? "VOZ: Todavía no." : "El cuarto vuelve a empezar.";
            case "pulso":
                return esIntro ? "El corazón insiste." : "El silencio también puede ser un alivio.";
            case "nostalgia":
                return esIntro ? "No te quedes acá." : "La ventana se empaña.";
            case "insomnio":
                return esIntro ? "Si abrís los ojos, se van." : "Amanece, aunque no haya sol.";
            case "mecanismos":
                return esIntro ? "La máquina puede parar." : "Ahora escuchá el silencio.";
            case "el-ojo":
                return esIntro ? "Elegí." : "Abrir los ojos no es curarse.";
            default:
                return esIntro ? "El sueño sigue." : "Hay algo del otro lado.";
        }
    }

    private static void CrearCarpeta(string ruta)
    {
        if (AssetDatabase.IsValidFolder(ruta))
            return;

        string padre = System.IO.Path.GetDirectoryName(ruta).Replace("\\", "/");
        string nombre = System.IO.Path.GetFileName(ruta);

        if (!AssetDatabase.IsValidFolder(padre))
            CrearCarpeta(padre);

        AssetDatabase.CreateFolder(padre, nombre);
    }
}
#endif
