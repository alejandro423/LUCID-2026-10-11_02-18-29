#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Convierte la decoración procedural en objetos reales de la escena,
/// para poder moverlos, rotarlos o borrarlos con el mouse.
/// </summary>
public static class LucidBake
{
    [MenuItem("LUCID/8. Hornear decoración de la escena activa", priority = 90)]
    public static void HornearActiva()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("LUCID: salí de Play Mode antes de hornear la decoración.");
            return;
        }

        DecoracionCapitulo decoracion = Object.FindFirstObjectByType<DecoracionCapitulo>();

        if (decoracion == null)
        {
            Debug.LogWarning("LUCID: la escena activa no tiene DecoracionCapitulo.");
            return;
        }

        Hornear(decoracion);

        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();

        Debug.Log("LUCID: decoración horneada en " + escena.name + ". Ahora podés mover las formas con el mouse.");
    }

    [MenuItem("LUCID/9. Hornear decoración en todos los niveles", priority = 91)]
    public static void HornearTodos()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("LUCID: salí de Play Mode antes de hornear la decoración.");
            return;
        }

        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(LucidAssets.ConfigPath);

        if (config == null)
        {
            Debug.LogError("LUCID: no hay configuración.");
            return;
        }

        int horneadas = 0;

        foreach (ChapterDefinition capitulo in config.capitulos)
        {
            if (capitulo == null || string.IsNullOrEmpty(capitulo.escena))
                continue;

            string ruta = "Assets/Scenes/" + capitulo.escena + ".unity";

            if (!File.Exists(ruta))
                continue;

            Scene escena = EditorSceneManager.OpenScene(ruta);
            DecoracionCapitulo decoracion = Object.FindFirstObjectByType<DecoracionCapitulo>();

            if (decoracion == null)
                continue;

            Hornear(decoracion);
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
            horneadas++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("LUCID: decoración horneada en " + horneadas + " escenas.");
    }

    private static void Hornear(DecoracionCapitulo decoracion)
    {
        decoracion.GenerarEnEscena();
        EditorUtility.SetDirty(decoracion);
    }
}
#endif
