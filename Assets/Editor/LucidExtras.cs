#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Agrega dos capítulos extra reutilizando los niveles base con otra
/// paleta, tinte y decoración procedural: Pulso e Insomnio.
/// </summary>
public static class LucidExtras
{
    private const string EscenaPulso = "Assets/Scenes/Pulso.unity";
    private const string EscenaInsomnio = "Assets/Scenes/Insomnio.unity";
    private const string CapituloPulso = "Assets/Config/Chapters/02_Pulso.asset";
    private const string CapituloInsomnio = "Assets/Config/Chapters/04_Insomnio.asset";

    [MenuItem("LUCID/6. Agregar capítulos Pulso e Insomnio", priority = 70)]
    public static void AgregarExtras()
    {
        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(LucidAssets.ConfigPath);

        if (config == null)
        {
            Debug.LogError("LUCID: creá la configuración antes de agregar capítulos extra.");
            return;
        }

        DuplicarEscena("Assets/Scenes/SampleScene.unity", EscenaPulso);
        DuplicarEscena("Assets/Scenes/Nostalgia.unity", EscenaInsomnio);

        AsegurarComponentes(EscenaPulso, true, true);
        AsegurarComponentes(EscenaInsomnio, false, true);

        ChapterDefinition pulso = CrearPulso();
        ChapterDefinition insomnio = CrearInsomnio();

        ChapterDefinition despertar = CargarCapitulo("despertar", "Assets/Config/Chapters/01_Despertar.asset");
        ChapterDefinition nostalgia = CargarCapitulo("nostalgia", "Assets/Config/Chapters/02_Nostalgia.asset");
        ChapterDefinition mecanismos = CargarCapitulo("mecanismos", "Assets/Config/Chapters/03_Mecanismos.asset");
        ChapterDefinition elOjo = CargarCapitulo("el-ojo", "Assets/Config/Chapters/04_ElOjo.asset");

        List<ChapterDefinition> orden = new List<ChapterDefinition>();

        if (despertar != null) orden.Add(despertar);
        if (pulso != null) orden.Add(pulso);
        if (nostalgia != null) orden.Add(nostalgia);
        if (insomnio != null) orden.Add(insomnio);
        if (mecanismos != null) orden.Add(mecanismos);
        if (elOjo != null) orden.Add(elOjo);

        if (orden.Count != 6)
            Debug.LogWarning("LUCID: no se encontraron los 6 capítulos esperados. Revisá los assets.");

        config.capitulos = orden;

        for (int i = 0; i < orden.Count; i++)
        {
            orden[i].numero = i + 1;
            orden[i].desbloqueadoAlInicio = i == 0;
            EditorUtility.SetDirty(orden[i]);
        }

        LucidAssets.AutoEnlazar(config);

        if (string.IsNullOrEmpty(config.subtituloSeleccion) || config.subtituloSeleccion.Contains("cuatro"))
            config.subtituloSeleccion = "cada puerta es una parte de vos";

        LucidHistorias.AsegurarHistorias(config);

        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        LucidAssets.ConfigurarBuildSettings();
        LucidAssets.Validar();

        Debug.Log("LUCID: capítulos Pulso e Insomnio agregados. Ahora hay " + orden.Count + " capítulos.");
    }

    private static void DuplicarEscena(string origen, string destino)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(destino) != null)
            return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(origen) == null)
        {
            Debug.LogError("LUCID: no existe la escena base " + origen);
            return;
        }

        AssetDatabase.CopyAsset(origen, destino);
        AssetDatabase.Refresh();
        Debug.Log("LUCID: escena creada " + destino);
    }

    [MenuItem("LUCID/7. Aplicar decoración a todos los niveles", priority = 80)]
    public static void AplicarDecoracionTodos()
    {
        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(LucidAssets.ConfigPath);

        if (config == null)
        {
            Debug.LogError("LUCID: no hay configuración.");
            return;
        }

        foreach (ChapterDefinition capitulo in config.capitulos)
        {
            if (capitulo == null || string.IsNullOrEmpty(capitulo.escena))
                continue;

            AsegurarComponentes(
                "Assets/Scenes/" + capitulo.escena + ".unity",
                capitulo.id == "pulso",
                true
            );
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("LUCID: decoración y tinte aplicados a todos los capítulos.");
    }

    private static void AsegurarComponentes(string ruta, bool agregarLatido, bool agregarTinte)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) == null)
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        UnityEngine.SceneManagement.Scene escena = EditorSceneManager.OpenScene(ruta);

        if (agregarTinte && UnityEngine.Object.FindFirstObjectByType<TinteCapitulo>() == null)
        {
            GameObject tinte = new GameObject("TinteCapitulo");
            tinte.AddComponent<TinteCapitulo>();
        }

        if (UnityEngine.Object.FindFirstObjectByType<DecoracionCapitulo>() == null)
        {
            GameObject decoracion = new GameObject("DecoracionCapitulo");
            decoracion.AddComponent<DecoracionCapitulo>();
        }

        if (agregarLatido && UnityEngine.Object.FindFirstObjectByType<LatidoFondo>() == null)
        {
            GameObject latido = new GameObject("LatidoFondo");
            latido.AddComponent<LatidoFondo>();
        }

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
    }

    private static ChapterDefinition CrearPulso()
    {
        ChapterDefinition capitulo = AssetDatabase.LoadAssetAtPath<ChapterDefinition>(CapituloPulso);

        if (capitulo == null)
        {
            capitulo = ScriptableObject.CreateInstance<ChapterDefinition>();
            AssetDatabase.CreateAsset(capitulo, CapituloPulso);
        }

        capitulo.id = "pulso";
        capitulo.numero = 2;
        capitulo.titulo = "Pulso";
        capitulo.subtitulo = "El cuerpo insiste";
        capitulo.descripcion = "El corazón marca el ritmo. El resto es silencio.";
        capitulo.escena = "Pulso";
        capitulo.motivo = MotivoVisual.Onda;
        capitulo.color = new Color(0.72f, 0.25f, 0.33f);
        capitulo.colorAcento = new Color(0.95f, 0.82f, 0.72f);
        capitulo.textoIntro = "El corazón vuelve a latir. No sé si es un buen síntoma o solo el cuerpo resistiéndose a parar.";
        capitulo.textoOutro = "El pulso se calmó. Por un momento, el silencio dejó de dar miedo.";
        capitulo.pista = "← → MOVER     S SALTAR     A DASH     ·     SEGUÍ EL PULSO";
        capitulo.decoracion = true;
        capitulo.cantidadDecor = 24;
        capitulo.intensidadDecor = 0.10f;
        capitulo.intensidadTinte = 0.030f;
        capitulo.motivoGrande = true;

        EditorUtility.SetDirty(capitulo);
        return capitulo;
    }

    private static ChapterDefinition CrearInsomnio()
    {
        ChapterDefinition capitulo = AssetDatabase.LoadAssetAtPath<ChapterDefinition>(CapituloInsomnio);

        if (capitulo == null)
        {
            capitulo = ScriptableObject.CreateInstance<ChapterDefinition>();
            AssetDatabase.CreateAsset(capitulo, CapituloInsomnio);
        }

        capitulo.id = "insomnio";
        capitulo.numero = 4;
        capitulo.titulo = "Insomnio";
        capitulo.subtitulo = "La noche que no termina";
        capitulo.descripcion = "Ojos en la pared. El cuerpo que no responde.";
        capitulo.escena = "Insomnio";
        capitulo.motivo = MotivoVisual.Ojo;
        capitulo.color = new Color(0.20f, 0.22f, 0.42f);
        capitulo.colorAcento = new Color(0.65f, 0.90f, 0.80f);
        capitulo.textoIntro = "La noche no termina. Hay ojos en las paredes, pero no se mueven. Creo que soy yo el que no puede moverse.";
        capitulo.textoOutro = "Amanece, aunque no haya sol. Algo en mí se rinde.";
        capitulo.pista = "← → MOVER     S SALTAR     A DASH     ·     NO MIRES ATRÁS";
        capitulo.decoracion = true;
        capitulo.cantidadDecor = 28;
        capitulo.intensidadDecor = 0.11f;
        capitulo.intensidadTinte = 0.035f;
        capitulo.motivoGrande = true;

        EditorUtility.SetDirty(capitulo);
        return capitulo;
    }

    private static ChapterDefinition CargarCapitulo(string id, string ruta)
    {
        ChapterDefinition capitulo = AssetDatabase.LoadAssetAtPath<ChapterDefinition>(ruta);

        if (capitulo != null)
            return capitulo;

        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(LucidAssets.ConfigPath);
        return config != null ? config.CapituloPorId(id) : null;
    }
}
#endif
