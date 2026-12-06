#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class LucidAssets
{
    public const string ConfigPath = "Assets/Resources/Config/GameConfig.asset";
    public const string ThemePath = "Assets/Config/Theme.asset";
    public const string ChaptersFolder = "Assets/Config/Chapters";

    [MenuItem("LUCID/1. Crear o reparar configuración", priority = 20)]
    public static void CrearConfiguracion()
    {
        CrearCarpetas();

        ThemeConfig tema = AssetDatabase.LoadAssetAtPath<ThemeConfig>(ThemePath);
        if (tema == null)
        {
            tema = ScriptableObject.CreateInstance<ThemeConfig>();
            AssetDatabase.CreateAsset(tema, ThemePath);
        }

        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<GameConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
        }

        if (config.tema == null)
            config.tema = tema;

        if (config.capitulos == null)
            config.capitulos = new List<ChapterDefinition>();

        if (config.capitulos.Count == 0)
        {
            ChapterDefinition despertar = CrearCapitulo(
                "01_Despertar", "despertar", 1, "Despertar", "Falso despertar",
                "SampleScene", new Color(0.91f, 0.90f, 0.88f), new Color(0.50f, 0.82f, 0.88f),
                MotivoVisual.Circulo, true,
                "Pensé que había despertado. La luz era blanca, el cuarto era el mío, todo estaba en su lugar. Pero el silencio tenía algo raro, como si el mundo estuviera esperando que hiciera algo.",
                "El pasillo volvió al mismo lugar. La puerta de salida era otra puerta cerrada. No estaba despierto.",
                "Creés que despertaste. El sueño te devuelve al principio."
            );

            ChapterDefinition nostalgia = CrearCapitulo(
                "02_Nostalgia", "nostalgia", 2, "Nostalgia", "La memoria",
                "Nostalgia", new Color(0.56f, 0.65f, 0.85f), new Color(0.79f, 0.72f, 0.91f),
                MotivoVisual.Ojo, false,
                "Acá todo tiene el color de lo que ya pasó. Si me quedo quieto, las cosas se borran. Si me muevo, vuelven. Quizás por eso no quiero parar.",
                "La memoria no es una casa. Es una ventana que se empaña apenas dejás de mirarla.",
                "La memoria solo existe mientras te movés."
            );

            ChapterDefinition mecanismos = CrearCapitulo(
                "03_Mecanismos", "mecanismos", 3, "Mecanismos", "La rutina",
                "Mecanismos", new Color(0.79f, 0.54f, 0.37f), new Color(0.88f, 0.69f, 0.50f),
                MotivoVisual.Engranaje, false,
                "La máquina hace ruido para que no escuche el silencio. Si apago los engranajes, tengo que quedarme con lo que hay abajo.",
                "Todo quedó quieto. No dolió. Solo se sintió vacío.",
                "La rutina que mantiene el sueño en pie."
            );

            ChapterDefinition elOjo = CrearCapitulo(
                "04_ElOjo", "el-ojo", 4, "El Ojo", "La decisión",
                "Nivel 5", new Color(0.78f, 0.35f, 0.43f), new Color(0.56f, 0.35f, 0.78f),
                MotivoVisual.Puerta, false,
                "El ojo no parpadea. No me juzga. Solo espera. Siempre supe que al final iba a tener que mirarlo de frente.",
                "El sueño se abrió en dos. De un lado, la cama. Del otro, la nada que conocía. Por primera vez, elegí.",
                "El final. Dos puertas. Una decisión."
            );

            config.capitulos.Add(despertar);
            config.capitulos.Add(nostalgia);
            config.capitulos.Add(mecanismos);
            config.capitulos.Add(elOjo);

            AutoEnlazar(config);
        }

        if (string.IsNullOrEmpty(config.escenaMenu))
            config.escenaMenu = "Menu";
        if (string.IsNullOrEmpty(config.escenaSeleccion))
            config.escenaSeleccion = "SeleccionNivel";
        if (string.IsNullOrEmpty(config.escenaAjustes))
            config.escenaAjustes = "Ajustes";
        if (string.IsNullOrEmpty(config.escenaGameOver))
            config.escenaGameOver = "GameOver";

        EditorUtility.SetDirty(config);
        EditorUtility.SetDirty(tema);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        ConfigurarBuildSettings();

        Selection.activeObject = config;

        Debug.Log("LUCID: configuración lista en " + ConfigPath);
    }

    [MenuItem("LUCID/3. Validar configuración", priority = 40)]
    public static void Validar()
    {
        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
        List<LucidValidationResult> resultados = LucidValidator.Validar(config);

        foreach (LucidValidationResult resultado in resultados)
        {
            if (resultado.esError)
                Debug.LogError("LUCID · " + resultado.mensaje);
            else if (resultado.esAdvertencia)
                Debug.LogWarning("LUCID · " + resultado.mensaje);
            else
                Debug.Log("LUCID · " + resultado.mensaje);
        }
    }

    public static ChapterDefinition CrearCapitulo(
        string archivo,
        string id,
        int numero,
        string titulo,
        string subtitulo,
        string escena,
        Color color,
        Color colorAcento,
        MotivoVisual motivo,
        bool desbloqueadoAlInicio,
        string textoIntro,
        string textoOutro,
        string descripcion)
    {
        string ruta = ChaptersFolder + "/" + archivo + ".asset";
        ChapterDefinition capitulo = AssetDatabase.LoadAssetAtPath<ChapterDefinition>(ruta);

        if (capitulo == null)
        {
            capitulo = ScriptableObject.CreateInstance<ChapterDefinition>();
            AssetDatabase.CreateAsset(capitulo, ruta);
        }

        capitulo.id = id;
        capitulo.numero = numero;
        capitulo.titulo = titulo;
        capitulo.subtitulo = subtitulo;
        capitulo.descripcion = descripcion;
        capitulo.escena = escena;
        capitulo.color = color;
        capitulo.colorAcento = colorAcento;
        capitulo.motivo = motivo;
        capitulo.desbloqueadoAlInicio = desbloqueadoAlInicio;
        capitulo.textoIntro = textoIntro;
        capitulo.textoOutro = textoOutro;

        EditorUtility.SetDirty(capitulo);
        return capitulo;
    }

    public static void AutoEnlazar(GameConfig config)
    {
        if (config == null || config.capitulos == null)
            return;

        for (int i = 0; i < config.capitulos.Count; i++)
        {
            ChapterDefinition capitulo = config.capitulos[i];

            if (capitulo == null)
                continue;

            capitulo.siguiente = i + 1 < config.capitulos.Count ? config.capitulos[i + 1] : null;
            EditorUtility.SetDirty(capitulo);
        }

        EditorUtility.SetDirty(config);
    }

    [MenuItem("LUCID/4. Limpiar Build Settings", priority = 50)]
    public static void ConfigurarBuildSettings()
    {
        List<string> nombres = new List<string>
        {
            "Menu",
            "SeleccionNivel",
            "Ajustes",
            "GameOver"
        };

        GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);

        if (config != null)
        {
            if (!string.IsNullOrEmpty(config.escenaPrologo))
                nombres.Add(config.escenaPrologo);

            if (config.capitulos != null)
            {
                foreach (ChapterDefinition capitulo in config.capitulos)
                {
                    if (capitulo != null && !string.IsNullOrEmpty(capitulo.escena))
                        nombres.Add(capitulo.escena);
                }
            }

            if (!string.IsNullOrEmpty(config.escenaEpilogo))
                nombres.Add(config.escenaEpilogo);
        }
        else
        {
            nombres.Add("SampleScene");
            nombres.Add("Nostalgia");
            nombres.Add("Mecanismos");
            nombres.Add("Nivel 5");
        }

        HashSet<string> vistos = new HashSet<string>();
        List<EditorBuildSettingsScene> escenas = new List<EditorBuildSettingsScene>();

        foreach (string nombre in nombres)
        {
            if (!vistos.Add(nombre))
                continue;

            string ruta = "Assets/Scenes/" + nombre + ".unity";

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) != null)
                escenas.Add(new EditorBuildSettingsScene(ruta, true));
            else
                Debug.LogWarning("LUCID: no se encontró " + ruta);
        }

        EditorBuildSettings.scenes = escenas.ToArray();
        Debug.Log("LUCID: Build Settings limpio (" + escenas.Count + " escenas activas).");
    }

    public static void AsegurarEscenaEnBuild(string escena)
    {
        if (string.IsNullOrEmpty(escena))
            return;

        string ruta = "Assets/Scenes/" + escena + ".unity";

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) == null)
        {
            Debug.LogWarning("LUCID: no existe " + ruta);
            return;
        }

        List<EditorBuildSettingsScene> escenas = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        foreach (EditorBuildSettingsScene item in escenas)
        {
            if (string.Equals(item.path, ruta, System.StringComparison.OrdinalIgnoreCase))
                return;
        }

        escenas.Add(new EditorBuildSettingsScene(ruta, true));
        EditorBuildSettings.scenes = escenas.ToArray();
        Debug.Log("LUCID: escena agregada a Build Settings: " + ruta);
    }

    private static void CrearCarpetas()
    {
        CrearCarpeta("Assets/Config");
        CrearCarpeta("Assets/Config/Chapters");
        CrearCarpeta("Assets/Resources");
        CrearCarpeta("Assets/Resources/Config");
    }

    private static void CrearCarpeta(string ruta)
    {
        if (AssetDatabase.IsValidFolder(ruta))
            return;

        string padre = Path.GetDirectoryName(ruta).Replace("\\", "/");
        string nombre = Path.GetFileName(ruta);

        if (!AssetDatabase.IsValidFolder(padre))
            CrearCarpeta(padre);

        AssetDatabase.CreateFolder(padre, nombre);
    }
}
#endif
