#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Ventana única para editar el juego con clics: identidad, capítulos,
/// historia, tema y validación. No hace falta tocar escenas ni código.
/// </summary>
public class LucidPanel : EditorWindow
{
    private static readonly string[] Pestanas = { "Juego", "Capítulos", "Historia", "Tema", "Validar" };

    private GameConfig config;
    private ThemeConfig tema;
    private ChapterDefinition seleccion;
    private Vector2 scroll;
    private int pestana;
    private List<LucidValidationResult> resultados = new List<LucidValidationResult>();

    [MenuItem("LUCID/Panel de control", priority = 0)]
    public static void Abrir()
    {
        GetWindow<LucidPanel>("LUCID · Panel");
    }

    private void OnEnable()
    {
        Cargar();
    }

    private void OnFocus()
    {
        if (config == null)
            Cargar();
    }

    private void Cargar()
    {
        config = AssetDatabase.LoadAssetAtPath<GameConfig>(LucidAssets.ConfigPath);

        if (config == null)
        {
            string[] guids = AssetDatabase.FindAssets("t:GameConfig");

            if (guids.Length > 0)
                config = AssetDatabase.LoadAssetAtPath<GameConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        tema = config != null ? config.tema : null;

        if (tema == null)
            tema = AssetDatabase.LoadAssetAtPath<ThemeConfig>(LucidAssets.ThemePath);

        if (seleccion != null && (config == null || config.capitulos == null || !config.capitulos.Contains(seleccion)))
            seleccion = null;
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(8);

        if (config == null)
        {
            EditorGUILayout.HelpBox(
                "Todavía no hay configuración. Creala una vez y después editás todo desde acá.",
                MessageType.Warning
            );

            if (GUILayout.Button("1. Crear configuración", GUILayout.Height(34)))
            {
                LucidAssets.CrearConfiguracion();
                Cargar();
            }

            return;
        }

        EditorGUILayout.BeginHorizontal();

        GameConfig nuevoConfig = (GameConfig)EditorGUILayout.ObjectField(
            "Configuración",
            config,
            typeof(GameConfig),
            false
        );

        if (nuevoConfig != config)
        {
            config = nuevoConfig;
            Cargar();
        }

        if (GUILayout.Button("Seleccionar", GUILayout.Width(90)))
            Selection.activeObject = config;

        if (GUILayout.Button("Validar", GUILayout.Width(80)))
            resultados = LucidValidator.Validar(config);

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);
        pestana = GUILayout.Toolbar(pestana, Pestanas);
        EditorGUILayout.Space(6);

        scroll = EditorGUILayout.BeginScrollView(scroll);

        switch (pestana)
        {
            case 0:
                DibujarJuego();
                break;
            case 1:
                DibujarCapitulos();
                break;
            case 2:
                DibujarHistoria();
                break;
            case 3:
                DibujarTema();
                break;
            case 4:
                DibujarValidar();
                break;
        }

        EditorGUILayout.EndScrollView();

        if (GUI.changed)
            Guardar();
    }

    // ------------------------------------------------------------
    // Juego
    // ------------------------------------------------------------

    private void DibujarJuego()
    {
        SerializedObject so = new SerializedObject(config);
        so.Update();

        EditorGUILayout.LabelField("Identidad", EditorStyles.boldLabel);
        Propiedad(so, "titulo", "Título");
        Propiedad(so, "subtitulo", "Subtítulo");
        Propiedad(so, "version", "Versión");
        Propiedad(so, "estudio", "Estudio / pie");

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Aviso de contenido", EditorStyles.boldLabel);
        Propiedad(so, "avisoContenido", "Texto", 60f);

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Textos del menú", EditorStyles.boldLabel);
        Propiedad(so, "textoContinuar", "Continuar");
        Propiedad(so, "textoNuevaPartida", "Nueva partida");
        Propiedad(so, "textoCapitulos", "Capítulos");
        Propiedad(so, "textoAjustes", "Ajustes");
        Propiedad(so, "textoSalir", "Salir");
        Propiedad(so, "textoConfirmarNuevaPartida", "Confirmar nueva partida", 50f);

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Selección de capítulos", EditorStyles.boldLabel);
        Propiedad(so, "tituloSeleccion", "Título");
        Propiedad(so, "subtituloSeleccion", "Subtítulo");

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Pantallas", EditorStyles.boldLabel);
        Propiedad(so, "tituloAjustes", "Título de Ajustes");
        Propiedad(so, "subtituloAjustes", "Subtítulo de Ajustes");
        Propiedad(so, "tituloPausa", "Título de Pausa");
        Propiedad(so, "subtituloPausa", "Subtítulo de Pausa");
        Propiedad(so, "textoReanudar", "Botón Reanudar");
        Propiedad(so, "textoReiniciar", "Botón Reiniciar");
        Propiedad(so, "textoElegirNivel", "Botón Elegir nivel");
        Propiedad(so, "textoMenu", "Botón Menú");
        Propiedad(so, "textoSalirJuego", "Botón Salir del juego");
        Propiedad(so, "tituloGameOver", "Título de Game Over");
        Propiedad(so, "subtituloGameOver", "Subtítulo de Game Over");
        Propiedad(so, "textoReintentar", "Botón Reintentar");

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Escenas del sistema", EditorStyles.boldLabel);
        EscenaPropiedad(so, "escenaMenu", "Menú");
        EscenaPropiedad(so, "escenaSeleccion", "Selección");
        EscenaPropiedad(so, "escenaAjustes", "Ajustes");
        EscenaPropiedad(so, "escenaGameOver", "Game Over");
        EscenaPropiedad(so, "escenaPrologo", "Prólogo (opcional)");
        EscenaPropiedad(so, "escenaEpilogo", "Epílogo (opcional)");

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Tema", EditorStyles.boldLabel);
        Propiedad(so, "tema", "ThemeConfig");

        so.ApplyModifiedProperties();
        tema = config.tema;

        EditorGUILayout.HelpBox(
            "El menú, la selección y las tarjetas de capítulo se construyen solos desde estos datos al dar Play. No edites esas escenas a mano.",
            MessageType.Info
        );
    }

    // ------------------------------------------------------------
    // Capítulos
    // ------------------------------------------------------------

    private void DibujarCapitulos()
    {
        if (config.capitulos == null)
            config.capitulos = new List<ChapterDefinition>();

        EditorGUILayout.LabelField("Cadena de capítulos", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "El orden de esta lista es el orden del juego. Usá las flechas para mover capítulos y 'Auto-enlazar' para que cada uno apunte al siguiente.",
            MessageType.Info
        );

        bool accion = false;

        for (int i = 0; i < config.capitulos.Count; i++)
        {
            ChapterDefinition capitulo = config.capitulos[i];

            EditorGUILayout.BeginHorizontal();

            string etiqueta = (seleccion == capitulo ? "▶ " : "   ") +
                (capitulo != null
                    ? capitulo.numero.ToString("00") + "  " + capitulo.titulo
                    : "(vacío)");

            if (GUILayout.Button(etiqueta, EditorStyles.toolbarButton, GUILayout.Height(24)))
                seleccion = capitulo;

            if (GUILayout.Button("↑", GUILayout.Width(24)))
            {
                Mover(i, -1);
                accion = true;
            }

            if (GUILayout.Button("↓", GUILayout.Width(24)))
            {
                Mover(i, 1);
                accion = true;
            }

            if (GUILayout.Button("✕", GUILayout.Width(24)))
            {
                Eliminar(i);
                accion = true;
            }

            EditorGUILayout.EndHorizontal();

            if (accion)
                break;
        }

        EditorGUILayout.Space(6);
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("＋ Agregar capítulo", GUILayout.Height(28)))
            AgregarCapitulo();

        if (GUILayout.Button("Auto-enlazar cadena", GUILayout.Height(28)))
        {
            LucidAssets.AutoEnlazar(config);
            Guardar();
        }

        if (GUILayout.Button("Renumerar 01..N", GUILayout.Height(28)))
        {
            for (int i = 0; i < config.capitulos.Count; i++)
            {
                if (config.capitulos[i] != null)
                {
                    config.capitulos[i].numero = i + 1;
                    EditorUtility.SetDirty(config.capitulos[i]);
                }
            }

            Guardar();
        }

        EditorGUILayout.EndHorizontal();

        if (seleccion == null)
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.HelpBox("Elegí un capítulo de la lista para editarlo.", MessageType.Info);
            return;
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Editando: " + seleccion.titulo, EditorStyles.boldLabel);

        SerializedObject so = new SerializedObject(seleccion);
        so.Update();

        Propiedad(so, "id", "Id interno");
        Propiedad(so, "numero", "Número");
        Propiedad(so, "titulo", "Título");
        Propiedad(so, "subtitulo", "Subtítulo");
        Propiedad(so, "descripcion", "Descripción", 50f);
        EscenaPropiedad(so, "escena", "Escena");
        Propiedad(so, "motivo", "Motivo visual");
        Propiedad(so, "color", "Color");
        Propiedad(so, "colorAcento", "Color de acento");
        Propiedad(so, "desbloqueadoAlInicio", "Desbloqueado al inicio");
        Propiedad(so, "siguiente", "Siguiente capítulo");
        Propiedad(so, "historiaIntro", "Historia de intro (panel 2D)");
        Propiedad(so, "historiaOutro", "Historia de outro (panel 2D)");
        Propiedad(so, "historia", "Historia dentro del nivel");
        Propiedad(so, "pista", "Pista del HUD");
        Propiedad(so, "textoIntro", "Texto de intro (fallback)", 70f);
        Propiedad(so, "textoOutro", "Texto de outro (fallback)", 70f);
        Propiedad(so, "decoracion", "Decoración procedural");
        Propiedad(so, "cantidadDecor", "Cantidad de decoración");
        Propiedad(so, "intensidadDecor", "Intensidad de decoración");
        Propiedad(so, "intensidadTinte", "Intensidad de tinte");
        Propiedad(so, "motivoGrande", "Motivo grande de fondo");

        so.ApplyModifiedProperties();

        EditorGUILayout.Space(4);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Abrir escena del capítulo", GUILayout.Height(28)))
            AbrirEscena(seleccion.escena);

        if (GUILayout.Button("Agregar escena a Build Settings", GUILayout.Height(28)))
        {
            LucidAssets.AsegurarEscenaEnBuild(seleccion.escena);
            resultados = LucidValidator.Validar(config);
        }

        EditorGUILayout.EndHorizontal();
    }

    private void Propiedad(SerializedObject so, string nombre, string etiqueta, float altura = 0f)
    {
        SerializedProperty propiedad = so.FindProperty(nombre);

        if (propiedad == null)
            return;

        if (altura > 0f)
            EditorGUILayout.PropertyField(propiedad, new GUIContent(etiqueta), GUILayout.Height(altura));
        else
            EditorGUILayout.PropertyField(propiedad, new GUIContent(etiqueta));
    }

    private void EscenaPropiedad(SerializedObject so, string nombre, string etiqueta)
    {
        SerializedProperty propiedad = so.FindProperty(nombre);

        if (propiedad == null)
            return;

        string nombreEscena = propiedad.stringValue;

        SceneAsset actual = null;

        if (!string.IsNullOrEmpty(nombreEscena))
            actual = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/" + nombreEscena + ".unity");

        SceneAsset nuevo = (SceneAsset)EditorGUILayout.ObjectField(
            etiqueta,
            actual,
            typeof(SceneAsset),
            false
        );

        if (nuevo != actual)
            propiedad.stringValue = nuevo != null ? nuevo.name : "";
    }

    private void Mover(int indice, int paso)
    {
        int destino = indice + paso;

        if (destino < 0 || destino >= config.capitulos.Count)
            return;

        ChapterDefinition item = config.capitulos[indice];
        config.capitulos[indice] = config.capitulos[destino];
        config.capitulos[destino] = item;

        EditorUtility.SetDirty(config);
        Guardar();
    }

    private void Eliminar(int indice)
    {
        if (indice < 0 || indice >= config.capitulos.Count)
            return;

        ChapterDefinition capitulo = config.capitulos[indice];

        if (capitulo != null)
        {
            bool borrarAsset = EditorUtility.DisplayDialog(
                "Eliminar capítulo",
                "¿Borrar también el asset " + capitulo.name + "?",
                "Sí, borrar asset",
                "No, solo quitarlo de la lista"
            );

            if (borrarAsset)
                AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(capitulo));
        }

        config.capitulos.RemoveAt(indice);

        if (seleccion == capitulo)
            seleccion = null;

        EditorUtility.SetDirty(config);
        Guardar();
    }

    private void AgregarCapitulo()
    {
        string ruta = AssetDatabase.GenerateUniqueAssetPath(LucidAssets.ChaptersFolder + "/NuevoCapitulo.asset");

        ChapterDefinition capitulo = ScriptableObject.CreateInstance<ChapterDefinition>();
        capitulo.id = "capitulo-" + (config.capitulos.Count + 1);
        capitulo.numero = config.capitulos.Count + 1;
        capitulo.titulo = "Nuevo capítulo";
        capitulo.color = Color.white;
        capitulo.colorAcento = config.tema != null ? config.tema.acento : Color.cyan;

        AssetDatabase.CreateAsset(capitulo, ruta);
        config.capitulos.Add(capitulo);

        seleccion = capitulo;

        LucidAssets.AutoEnlazar(config);
        Guardar();
    }

    // ------------------------------------------------------------
    // Historia
    // ------------------------------------------------------------

    private void DibujarHistoria()
    {
        EditorGUILayout.HelpBox(
            "Estos textos son los que se muestran en las tarjetas de intro y outro de cada capítulo. La forma de presentar la historia (monólogo, diálogo, interludio) se elige en la próxima etapa.",
            MessageType.Info
        );

        if (config.capitulos == null)
            return;

        for (int i = 0; i < config.capitulos.Count; i++)
        {
            ChapterDefinition capitulo = config.capitulos[i];

            if (capitulo == null)
                continue;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(
                capitulo.numero.ToString("00") + " · " + capitulo.titulo,
                EditorStyles.boldLabel
            );

            SerializedObject so = new SerializedObject(capitulo);
            so.Update();
            EditorGUILayout.PropertyField(so.FindProperty("textoIntro"), new GUIContent("Intro"), GUILayout.Height(60));
            EditorGUILayout.PropertyField(so.FindProperty("textoOutro"), new GUIContent("Outro"), GUILayout.Height(60));
            EditorGUILayout.PropertyField(so.FindProperty("historiaIntro"), new GUIContent("Secuencia de intro"));
            EditorGUILayout.PropertyField(so.FindProperty("historiaOutro"), new GUIContent("Secuencia de outro"));
            so.ApplyModifiedProperties();

            if (GUILayout.Button("Ir a este capítulo en la lista"))
            {
                seleccion = capitulo;
                pestana = 1;
            }

            EditorGUILayout.EndVertical();
        }
    }

    // ------------------------------------------------------------
    // Tema
    // ------------------------------------------------------------

    private void DibujarTema()
    {
        if (config.tema == null)
        {
            EditorGUILayout.HelpBox("No hay ThemeConfig asignado.", MessageType.Warning);

            if (GUILayout.Button("Crear ThemeConfig"))
            {
                ThemeConfig nuevo = ScriptableObject.CreateInstance<ThemeConfig>();
                AssetDatabase.CreateAsset(nuevo, LucidAssets.ThemePath);
                config.tema = nuevo;
                tema = nuevo;
                EditorUtility.SetDirty(config);
                Guardar();
            }

            return;
        }

        EditorGUILayout.HelpBox(
            "Todo lo que cambies acá se ve al dar Play en el menú, la selección y las tarjetas de capítulo. No hace falta regenerar nada.",
            MessageType.Info
        );

        SerializedObject so = new SerializedObject(config.tema);
        so.Update();

        SerializedProperty iterador = so.GetIterator();

        while (iterador.NextVisible(true))
        {
            if (iterador.name == "m_Script")
                continue;

            EditorGUILayout.PropertyField(iterador, true);
        }

        so.ApplyModifiedProperties();
        tema = config.tema;
    }

    // ------------------------------------------------------------
    // Validar
    // ------------------------------------------------------------

    private void DibujarValidar()
    {
        EditorGUILayout.HelpBox(
            "El validador revisa que las escenas existan, que estén en Build Settings, que los ids no se repitan y que la cadena de capítulos no tenga links rotos.",
            MessageType.Info
        );

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Validar ahora", GUILayout.Height(30)))
            resultados = LucidValidator.Validar(config);

        if (GUILayout.Button("Abrir menú", GUILayout.Height(30)))
            AbrirEscena(config.escenaMenu);

        if (GUILayout.Button("Abrir selección", GUILayout.Height(30)))
            AbrirEscena(config.escenaSeleccion);

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(6);

        if (GUILayout.Button("2. Limpiar escenas de inicio y Build Settings", GUILayout.Height(30)))
        {
            LucidUISetup.LimpiarEscenas();
            resultados = LucidValidator.Validar(config);
        }

        EditorGUILayout.Space(8);

        foreach (LucidValidationResult resultado in resultados)
        {
            MessageType tipo = resultado.esError
                ? MessageType.Error
                : resultado.esAdvertencia
                    ? MessageType.Warning
                    : MessageType.Info;

            EditorGUILayout.HelpBox(resultado.mensaje, tipo);
        }
    }

    // ------------------------------------------------------------
    // Utilidades
    // ------------------------------------------------------------

    private void AbrirEscena(string escena)
    {
        if (string.IsNullOrEmpty(escena))
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        string ruta = escena.Contains("/")
            ? escena
            : "Assets/Scenes/" + escena + ".unity";

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) == null)
        {
            Debug.LogWarning("LUCID: no se encontró la escena " + ruta);
            return;
        }

        EditorSceneManager.OpenScene(ruta);
    }

    private void Guardar()
    {
        if (config != null)
            EditorUtility.SetDirty(config);

        if (config != null && config.tema != null)
            EditorUtility.SetDirty(config.tema);

        AssetDatabase.SaveAssets();
    }
}
#endif
