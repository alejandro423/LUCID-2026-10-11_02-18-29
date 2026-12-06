#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds Nostalgia and Mecanismos in the same abstract language as Nivel 1:
/// geometric platforms, parallax mountains, a moon/eye, a ghost and simple hazards.
/// No environment art packs: only Square, Triangle and Circle primitives.
/// </summary>
public static class GeneradorNivelesTematicos
{
    private const string NostalgiaPath = "Assets/Scenes/Nostalgia.unity";
    private const string MecanismosPath = "Assets/Scenes/Mecanismos.unity";
    private const int GroundLayer = 3;

    private static Sprite square;
    private static Sprite triangle;
    private static Sprite circle;
    private static Material litMaterial;
    private static GameObject deathEffect;
    private static GameObject hudPrefab;
    private static GameObject pausePrefab;
    private static AudioClip nostalgiaMusic;
    private static AudioClip mecanismosMusic;

    private static GameObject player;
    private static Camera camera;
    private static Transform platformRoot;
    private static Transform startMarker;
    private static Transform endMarker;

    [MenuItem("LUCID/Generar Niveles Nostalgia y Mecanismos")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("LUCID: salí de Play Mode antes de generar los niveles.");
            return;
        }

        SaveActiveScene();
        LoadAssets();

        BuildNostalgia();
        BuildMecanismos();

        EnsureBuild(NostalgiaPath);
        EnsureBuild(MecanismosPath);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("LUCID: Nostalgia y Mecanismos generados.");
    }

    // ------------------------------------------------------------------
    // Assets
    // ------------------------------------------------------------------

    private static void LoadAssets()
    {
        const string defaults = "Packages/com.unity.2d.sprite/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/";
        square = LoadSprite(defaults + "Square.png");
        triangle = LoadSprite(defaults + "Triangle.png");
        circle = LoadSprite(defaults + "Circle.png");

        litMaterial = AssetDatabase.LoadAssetAtPath<Material>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
        deathEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/EfectoMuerte.prefab");
        hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/UI/HUDPlataformas.prefab");
        pausePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/UI/Pausa.prefab");

        nostalgiaMusic = AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/audio/789297__matio888__melancholic-ambient-documentary.mp3");
        mecanismosMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/audio/nivel_1.mp3");

        if (nostalgiaMusic == null)
            nostalgiaMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Musica/nivel 0.mp3");
        if (mecanismosMusic == null)
            mecanismosMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Musica/nivel 0.mp3");
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
            return sprite;

        foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            if (asset is Sprite found)
                return found;

        Debug.LogError("LUCID: sprite no encontrado " + path);
        return null;
    }

    private static void SaveActiveScene()
    {
        Scene active = SceneManager.GetActiveScene();
        if (active.IsValid() && active.isDirty)
            EditorSceneManager.SaveScene(active);
    }

    // ------------------------------------------------------------------
    // Nostalgia
    // ------------------------------------------------------------------

    private static void BuildNostalgia()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildCommon(
            "NOSTALGIA",
            new Vector3(-16f, 1.4f, 0f),
            new Vector2(-40f, -8f),
            new Vector2(170f, 24f),
            new Color(0.035f, 0.045f, 0.085f),
            new Color(0.62f, 0.72f, 0.95f),
            0.9f,
            new Color(0.82f, 0.88f, 1f),
            nostalgiaMusic,
            0.5f,
            1f,
            -24f,
            148f);

        BuildNostalgiaBackground();
        BuildNostalgiaGeometry();
        BuildHud("NOSTALGIA",
            "\u2190 \u2192  MOVER     S  SALTAR     A  DASH     \u00b7     NO TE DETENGAS",
            -24f, 148f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, NostalgiaPath);
        Debug.Log("LUCID: Nostalgia guardado.");
    }

    private static void BuildNostalgiaBackground()
    {
        Transform background = new GameObject("Fondo").transform;
        background.position = Vector3.zero;

        Transform far = Container("Montanas lejanas", background);
        Follow(far, 0.75f);
        Mountains(far, 12, new Color(0.09f, 0.12f, 0.23f), -80, -12f, 2f, 10f, 22f, 41);

        Transform near = Container("Montanas cercanas", background);
        Follow(near, 0.5f);
        Mountains(near, 14, new Color(0.19f, 0.16f, 0.31f), -70, -16f, -2f, 14f, 28f, 53);

        Transform stars = Container("Estrellas", background);
        Follow(stars, 0.25f);
        Stars(stars, 30, new Color(0.82f, 0.88f, 1f), -75, 6f, 22f, 67);

        BuildNostalgiaEye(background);
    }

    private static void BuildNostalgiaEye(Transform parent)
    {
        Transform eye = Container("Ojo", parent);
        SeguirCamaraFondo follow = eye.gameObject.AddComponent<SeguirCamaraFondo>();
        Set(follow, "camara", camera.transform);
        Set(follow, "desplazamiento", new Vector2(4f, 7.2f));
        Set(follow, "seguimiento", 0.95f);

        Circle("Cuerpo", eye, Vector2.zero, 3f,
            new Color(0.76f, 0.84f, 1f), -85, false);
        Circle("Pupila", eye, Vector2.zero, 0.95f, new Color(0.04f, 0.05f, 0.10f), -84, false);
        Circle("Brillo", eye, new Vector2(-0.3f, 0.3f), 0.2f, new Color(0.9f, 0.95f, 1f), -83, false);

        GameObject aura = new GameObject("Aura");
        aura.transform.SetParent(eye, false);
        AuraJefeFondo glow = aura.AddComponent<AuraJefeFondo>();
        Set(glow, "colorAura", new Color(0.55f, 0.72f, 1f));
        Set(glow, "intensidad", 1.2f);
        Set(glow, "tamanoAura", 4.5f);
        Set(glow, "velocidadPulso", 0.6f);
        Set(glow, "variacionTamano", 0.1f);
        Set(glow, "variacionIntensidad", 0.16f);
        Set(glow, "cantidadCapas", 6);
        Set(glow, "separacionCapas", 0.18f);
        Set(glow, "sortingLayer", "Default");
        Set(glow, "sortingOrder", -91);
        Set(glow, "incrementoOrden", -1);

        for (int i = 0; i < 4; i++)
        {
            GameObject ray = new GameObject("Rayo " + i);
            ray.transform.SetParent(eye, false);
            ray.transform.localRotation = Quaternion.Euler(0f, 0f, i * 45f);
            ray.transform.localScale = new Vector3(0.10f, 12f, 1f);
            SpriteRenderer sr = ray.AddComponent<SpriteRenderer>();
            sr.sprite = square;
            sr.color = new Color(1f, 1f, 1f, 0.045f);
            sr.sharedMaterial = litMaterial;
            sr.sortingOrder = -88;
        }
    }

    private static void BuildNostalgiaGeometry()
    {
        Platform("Inicio", -12f, 0f, 14f, 1f, false, false);
        Platform("Paso 1", -1f, 0.5f, 8f, 1f, false, false);
        Platform("Paso 2", 7f, 1.4f, 6f, 1f, false, false);
        Platform("Paso 3", 14.5f, 2.6f, 5f, 1f, false, false);
        Platform("Paso 4", 23f, 2f, 7f, 1f, false, false);
        Platform("Paso 5", 32f, 3.2f, 5f, 1f, false, false);
        Platform("Descanso 1", 41f, 3.2f, 9f, 1f, false, false);

        Platform("Recuerdo 1", 50f, 2.6f, 5f, 1f, false, true);
        Platform("Recuerdo 2", 56.5f, 3.8f, 4f, 1f, false, true);
        Platform("Recuerdo 3", 63f, 3f, 4f, 1f, false, true);

        GameObject moving = Platform("Recuerdo flotante", 69.5f, 3f, 5f, 1f, false, false);
        Rigidbody2D body = moving.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.useFullKinematicContacts = true;
        PlataformaMovilNivel3 mover = moving.AddComponent<PlataformaMovilNivel3>();
        Set(mover, "puntoA", new Vector2(69.5f, 3f));
        Set(mover, "puntoB", new Vector2(79.5f, 3f));
        Set(mover, "velocidad", 2.4f);
        Set(mover, "pausaEnExtremos", 0.4f);

        Platform("Descanso 2", 88f, 3.8f, 8f, 1f, false, false);
        Platform("Paso 6", 97f, 4.8f, 6f, 1f, false, false);
        Platform("Paso 7", 105f, 6f, 5f, 1f, false, false);
        Platform("Paso 8", 112.5f, 5.2f, 6f, 1f, false, false);
        Platform("Paso 9", 121f, 6.4f, 6f, 1f, false, false);
        Platform("Final", 130f, 7.6f, 10f, 1f, false, false);

        Checkpoint("Checkpoint 1", 38f, 4.7f, new Color(0.45f, 0.65f, 0.9f), new Color(0.1f, 1f, 1f));
        Checkpoint("Checkpoint 2", 88f, 5.3f, new Color(0.45f, 0.65f, 0.9f), new Color(0.1f, 1f, 1f));
        Checkpoint("Checkpoint 3", 121f, 7.9f, new Color(0.45f, 0.65f, 0.9f), new Color(0.1f, 1f, 1f));

        Hazard("Pua 1", 8f, 2.4f);
        Hazard("Pua 2", 33f, 4.2f);
        Hazard("Pua 3", 106f, 7f);
        Hazard("Pua 4", 113f, 6.2f);
        Hazard("Pua 5", 127f, 8.6f);

        MemoryOrb("Recuerdo A", 10f, 5.5f);
        MemoryOrb("Recuerdo B", 57f, 7f);
        MemoryOrb("Recuerdo C", 100f, 8f);
        MemoryOrb("Recuerdo D", 126f, 10f);

        Goal("Meta", 132f, 9.6f, "Mecanismos", "NOSTALGIA COMPLETADA",
            new Color(0.7f, 0.9f, 1f), new Color(0.4f, 0.9f, 1f));
    }

    // ------------------------------------------------------------------
    // Mecanismos
    // ------------------------------------------------------------------

    private static void BuildMecanismos()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildCommon(
            "MECANISMOS",
            new Vector3(-16f, 1.4f, 0f),
            new Vector2(-40f, -8f),
            new Vector2(220f, 24f),
            new Color(0.025f, 0.03f, 0.045f),
            new Color(0.8f, 0.86f, 0.95f),
            1f,
            new Color(1f, 0.92f, 0.82f),
            mecanismosMusic,
            0.55f,
            0.95f,
            -24f,
            176f);

        BuildMecanismosBackground();
        BuildMecanismosGeometry();
        BuildHud("MECANISMOS",
            "\u2190 \u2192  MOVER     S  SALTAR     A  DASH     \u00b7     ACTIV\u00c1 LOS MECANISMOS",
            -24f, 176f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MecanismosPath);
        Debug.Log("LUCID: Mecanismos guardado.");
    }

    private static void BuildMecanismosBackground()
    {
        Transform background = new GameObject("Fondo").transform;
        background.position = Vector3.zero;

        Transform far = Container("Estructuras lejanas", background);
        Follow(far, 0.75f);
        Mountains(far, 12, new Color(0.10f, 0.13f, 0.17f), -80, -12f, 2f, 10f, 22f, 71);

        Transform near = Container("Estructuras cercanas", background);
        Follow(near, 0.5f);
        Mountains(near, 14, new Color(0.24f, 0.17f, 0.12f), -70, -16f, -2f, 14f, 28f, 83);

        Transform sparks = Container("Chispas", background);
        Follow(sparks, 0.25f);
        Stars(sparks, 32, new Color(0.9f, 0.68f, 0.4f), -75, 5f, 22f, 97);

        // big background gears
        BackgroundGear(background, new Vector2(8f, 8f), 4.2f, 12, new Color(0.16f, 0.20f, 0.25f), new Color(0.45f, 0.30f, 0.18f), 5f);
        BackgroundGear(background, new Vector2(45f, 11f), 3.2f, 10, new Color(0.18f, 0.22f, 0.27f), new Color(0.38f, 0.27f, 0.17f), 7f);
        BackgroundGear(background, new Vector2(82f, 7f), 4.8f, 14, new Color(0.14f, 0.18f, 0.23f), new Color(0.48f, 0.32f, 0.18f), 4f);
        BackgroundGear(background, new Vector2(118f, 12f), 3.5f, 10, new Color(0.18f, 0.22f, 0.27f), new Color(0.40f, 0.28f, 0.17f), 6f);

        // pipes
        Pipe(background, new Vector2(30f, 16f), new Vector2(26f, 0.5f));
        Pipe(background, new Vector2(70f, 14f), new Vector2(34f, 0.45f));
        Pipe(background, new Vector2(110f, 17f), new Vector2(30f, 0.55f));
        PipeVertical(background, new Vector2(20f, 9f), new Vector2(0.4f, 16f));
        PipeVertical(background, new Vector2(62f, 9f), new Vector2(0.45f, 16f));
        PipeVertical(background, new Vector2(102f, 9f), new Vector2(0.4f, 16f));

        BuildFurnace(background, new Vector2(152f, 15f));
    }

    private static void BuildFurnace(Transform parent, Vector2 position)
    {
        GameObject root = new GameObject("Horno");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;

        Gear("Engranaje horno", root.transform, Vector2.zero, 5f, 12,
            new Color(0.20f, 0.16f, 0.12f), new Color(0.55f, 0.34f, 0.18f), -76, 3f, false);

        Circle("Nucleo", root.transform, Vector2.zero, 3.4f, new Color(0.85f, 0.55f, 0.25f), -75, false);
        Circle("Brillo", root.transform, Vector2.zero, 7.5f, new Color(0.85f, 0.55f, 0.25f, 0.12f), -78, false);

        Light2D light = PointLight("Luz horno", (Vector3)(position) + Vector3.zero,
            new Color(0.95f, 0.65f, 0.32f), 2.2f, 16f);
        light.transform.SetParent(parent, true);
    }

    private static void BuildMecanismosGeometry()
    {
        Platform("Inicio", -12f, 0f, 14f, 1f, true, false);
        Platform("Paso 1", -1f, 0.5f, 8f, 1f, true, false);
        Platform("Paso 2", 7f, 1.4f, 6f, 1f, true, false);
        Platform("Paso 3", 14.5f, 2.6f, 5f, 1f, true, false);
        Platform("Paso 4", 23f, 2f, 7f, 1f, true, false);
        Platform("Paso 5", 32f, 3.2f, 5f, 1f, true, false);
        Platform("Descanso 1", 41f, 3.2f, 9f, 1f, true, false);

        GameObject moving1 = Platform("Plataforma engranaje 1", 48f, 3.2f, 4f, 1f, true, false);
        Rigidbody2D body1 = moving1.AddComponent<Rigidbody2D>();
        body1.bodyType = RigidbodyType2D.Kinematic;
        body1.interpolation = RigidbodyInterpolation2D.Interpolate;
        body1.useFullKinematicContacts = true;
        PlataformaMovilNivel3 m1 = moving1.AddComponent<PlataformaMovilNivel3>();
        Set(m1, "puntoA", new Vector2(48f, 3.2f));
        Set(m1, "puntoB", new Vector2(58f, 3.2f));
        Set(m1, "velocidad", 2.6f);
        Set(m1, "pausaEnExtremos", 0.3f);

        Platform("Paso 6", 64f, 3.8f, 6f, 1f, true, false);
        Platform("Paso 7", 72f, 4.8f, 5f, 1f, true, false);

        GameObject piston = Platform("Piston", 81f, 3.1f, 12f, 1f, true, false);
        MovimientoObjeto pistonMove = piston.AddComponent<MovimientoObjeto>();
        Set(pistonMove, "desplazamiento", new Vector3(0f, 1.7f, 0f));
        Set(pistonMove, "velocidad", 2f);
        Set(pistonMove, "efecto", MovimientoObjeto.EfectoMovimiento.AcelerarDesacelerar);
        Set(pistonMove, "regresarAlInicio", false);

        Button("Boton A", 73f, 7.2f, null, pistonMove, "ACTIVAR PISTON");

        Platform("Descanso 2", 91f, 5f, 8f, 1f, true, false);

        GameObject moving2 = Platform("Plataforma engranaje 2", 99f, 5.5f, 4f, 1f, true, false);
        Rigidbody2D body2 = moving2.AddComponent<Rigidbody2D>();
        body2.bodyType = RigidbodyType2D.Kinematic;
        body2.interpolation = RigidbodyInterpolation2D.Interpolate;
        body2.useFullKinematicContacts = true;
        PlataformaMovilNivel3 m2 = moving2.AddComponent<PlataformaMovilNivel3>();
        Set(m2, "puntoA", new Vector2(99f, 5.5f));
        Set(m2, "puntoB", new Vector2(109f, 5.5f));
        Set(m2, "velocidad", 2.6f);
        Set(m2, "pausaEnExtremos", 0.3f);

        Platform("Paso 8", 112f, 5f, 6f, 1f, true, false);
        Platform("Paso 9", 122f, 6f, 10f, 1f, true, false);
        Platform("Arena final", 133f, 6.8f, 10f, 1f, true, false);

        GameObject bridge = Platform("Puente final", 142f, 5.3f, 8f, 1f, true, false);
        MovimientoObjeto bridgeMove = bridge.AddComponent<MovimientoObjeto>();
        Set(bridgeMove, "desplazamiento", new Vector3(0f, 1.5f, 0f));
        Set(bridgeMove, "velocidad", 1.5f);
        Set(bridgeMove, "efecto", MovimientoObjeto.EfectoMovimiento.AcelerarDesacelerar);
        Set(bridgeMove, "regresarAlInicio", false);

        GameObject controlObject = new GameObject("ControlBotones");
        controlObject.transform.position = new Vector3(133f, 8.5f, 0f);
        ControlBotones control = controlObject.AddComponent<ControlBotones>();
        Set(control, "botonesNecesarios", 2);

        Button("Boton B", 130f, 8.3f, control, null, "ACTIVAR PUENTE");
        Button("Boton C", 136f, 8.3f, control, null, "ACTIVAR PUENTE");
        Engage(control, "alCompletar", bridgeMove.IniciarMovimiento);

        Platform("Salida", 150f, 6.8f, 8f, 1f, true, false);

        Checkpoint("Checkpoint 1", 38f, 4.7f, new Color(0.75f, 0.55f, 0.3f), new Color(0.1f, 1f, 1f));
        Checkpoint("Checkpoint 2", 93f, 6.5f, new Color(0.75f, 0.55f, 0.3f), new Color(0.1f, 1f, 1f));
        Checkpoint("Checkpoint 3", 148f, 8.3f, new Color(0.75f, 0.55f, 0.3f), new Color(0.1f, 1f, 1f));

        Hazard("Pua 1", 8f, 2.4f);
        Hazard("Pua 2", 33f, 4.2f);
        Hazard("Pua 3", 72f, 5.8f);
        Hazard("Pua 4", 131f, 7.8f);
        Hazard("Pua 5", 146f, 7.8f);

        Saw("Sierra 1", 54f, 2f, 1.1f);
        Saw("Sierra 2", 104f, 3.5f, 1.2f);
        Saw("Sierra 3", 142f, 3.8f, 1.1f);

        Goal("Meta", 152f, 8.8f, "Nivel 5", "MECANISMOS COMPLETADOS",
            new Color(1f, 0.82f, 0.55f), new Color(0.95f, 0.65f, 0.3f));
    }

    // ------------------------------------------------------------------
    // Common setup
    // ------------------------------------------------------------------

    private static void BuildCommon(
        string levelName, Vector3 playerStart, Vector2 limitsMin, Vector2 limitsMax,
        Color backgroundColor, Color globalLightColor, float globalLightIntensity,
        Color playerTint, AudioClip music, float musicVolume, float musicPitch,
        float progressStart, float progressEnd)
    {
        CreateGlobalLight(globalLightColor, globalLightIntensity);
        player = CreatePlayer(playerStart, playerTint);
        camera = CreateCamera(player.transform, limitsMin, limitsMax, backgroundColor);
        CreateManagers(playerStart);
        platformRoot = new GameObject("Plataformas").transform;

        startMarker = new GameObject("InicioProgreso").transform;
        startMarker.position = new Vector3(progressStart, 0f, 0f);
        endMarker = new GameObject("FinProgreso").transform;
        endMarker.position = new Vector3(progressEnd, 0f, 0f);

        CreateKillFloor();
        CreateMusic(music, musicVolume, musicPitch);
    }

    private static void BuildHud(string title, string hint, float progressStart, float progressEnd)
    {
        if (hudPrefab == null)
            return;

        GameObject hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
        hud.name = "HUD";
        hud.transform.localScale = Vector3.one;

        HUDPlataformas script = hud.GetComponentInChildren<HUDPlataformas>(true);
        if (script == null)
            script = hud.AddComponent<HUDPlataformas>();

        HUDController controller = hud.GetComponent<HUDController>();
        Text titleText = FindChild<Text>(hud.transform, "TituloNivel");
        Text hintText = FindChild<Text>(hud.transform, "Hint");
        Image mark = FindChild<Image>(hud.transform, "Progress/CheckpointMark");

        Set(script, "hud", controller);
        Set(script, "titulo", titleText);
        Set(script, "pista", hintText);
        Set(script, "marcaCheckpoint", mark);
        Set(script, "jugador", player.transform);
        Set(script, "inicio", startMarker);
        Set(script, "fin", endMarker);
        Set(script, "nombreNivel", title);
        Set(script, "textoPista", hint);
        Set(script, "duracionTitulo", 4f);
        Set(script, "duracionPista", 9f);

        if (hintText != null)
            hintText.rectTransform.anchoredPosition = new Vector2(0f, 82f);

        if (pausePrefab != null)
        {
            GameObject pause = (GameObject)PrefabUtility.InstantiatePrefab(pausePrefab);
            pause.name = "Pausa";
            pause.transform.localScale = Vector3.one;
        }
    }

    private static void CreateGlobalLight(Color color, float intensity)
    {
        GameObject go = new GameObject("Global Light 2D");
        Light2D light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.color = color;
        light.intensity = intensity;
    }

    private static GameObject CreatePlayer(Vector3 position, Color tint)
    {
        GameObject go = new GameObject("Jugador");
        go.tag = "Jugador";
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.2f, 0.2f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = LoadSprite("Assets/personaje/fotograma0000.png");
        renderer.color = tint;
        renderer.sharedMaterial = litMaterial;
        renderer.sortingOrder = 2;

        Animator animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/personaje/Jugador.controller");
        animator.applyRootMotion = false;

        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CapsuleCollider2D capsule = go.AddComponent<CapsuleCollider2D>();
        capsule.direction = CapsuleDirection2D.Vertical;
        capsule.size = new Vector2(3.2746613f, 8.112315f);
        capsule.offset = new Vector2(-0.01601934f, 0.2242631f);
        capsule.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(
            "Assets/JugadorMaterial.physicsMaterial2D");

        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(go.transform, false);
        groundCheck.transform.localPosition = new Vector3(0f, -4.15f, 0f);

        MovimientoJugador movement = go.AddComponent<MovimientoJugador>();
        Set(movement, "velocidad", 5f);
        Set(movement, "fuerzaSalto", 8f);
        Set(movement, "fuerzaDash", 15f);
        Set(movement, "duracionDash", 0.15f);
        Set(movement, "delayDash", 0.3f);
        Set(movement, "gravedad", 3f);
        Set(movement, "groundCheck", groundCheck.transform);
        Set(movement, "groundLayer", 1 << GroundLayer);
        Set(movement, "radioGroundCheck", 0.2f);

        return go;
    }

    private static Camera CreateCamera(Transform target, Vector2 limitsMin, Vector2 limitsMax, Color backgroundColor)
    {
        GameObject go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = new Vector3(target.position.x, 2f, -10f);

        Camera cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 10f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = backgroundColor;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;

        go.AddComponent<AudioListener>();
        if (go.GetComponent<UniversalAdditionalCameraData>() == null)
            go.AddComponent<UniversalAdditionalCameraData>();

        CamaraNivel3 follow = go.AddComponent<CamaraNivel3>();
        Set(follow, "objetivo", target);
        Set(follow, "zonaMuerta", new Vector2(2f, 1.2f));
        Set(follow, "adelantoMirada", 1.5f);
        Set(follow, "suavizado", 0.2f);
        Set(follow, "limitesMin", limitsMin);
        Set(follow, "limitesMax", limitsMax);

        return cam;
    }

    private static void CreateManagers(Vector3 start)
    {
        GameObject point = new GameObject("PuntoInicio");
        point.transform.position = start;

        GameObject checkpoint = new GameObject("CheckpointManager");
        checkpoint.AddComponent<CheckpointManager>();

        GameObject lives = new GameObject("SistemaVidas");
        SistemaVidas system = lives.AddComponent<SistemaVidas>();
        Set(system, "vidasMaximas", 3);
    }

    private static void CreateKillFloor()
    {
        GameObject kill = new GameObject("Abismo");
        kill.transform.position = new Vector3(60f, -12f, 0f);
        BoxCollider2D collider = kill.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(400f, 2f);
        ObjetoMortal mortal = kill.AddComponent<ObjetoMortal>();
        Set(mortal, "efectoMuerte", deathEffect);
    }

    private static void CreateMusic(AudioClip clip, float volume, float pitch)
    {
        GameObject music = new GameObject("MusicaFondo");
        AudioSource source = music.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = true;
        source.spatialBlend = 0f;
        source.volume = volume;
        source.pitch = pitch;
    }

    // ------------------------------------------------------------------
    // Geometry helpers
    // ------------------------------------------------------------------

    private static GameObject Platform(
        string name, float x, float y, float width, float height,
        bool mechanical, bool fading)
    {
        GameObject root = new GameObject(name);
        root.layer = GroundLayer;
        root.transform.SetParent(platformRoot, false);
        root.transform.localPosition = new Vector3(x, y, 0f);

        BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(width, height);

        Color bodyColor = mechanical
            ? new Color(0.58f, 0.64f, 0.72f)
            : new Color(0.86f, 0.90f, 1f);

        GameObject body = new GameObject("Cuerpo");
        body.transform.SetParent(root.transform, false);
        body.transform.localScale = new Vector3(width, height, 1f);
        SpriteRenderer bodyRenderer = body.AddComponent<SpriteRenderer>();
        bodyRenderer.sprite = square;
        bodyRenderer.color = bodyColor;
        bodyRenderer.sharedMaterial = litMaterial;
        bodyRenderer.sortingOrder = 0;

        if (mechanical)
        {
            GameObject edge = new GameObject("Borde");
            edge.transform.SetParent(root.transform, false);
            edge.transform.localPosition = new Vector3(0f, height * 0.5f - 0.04f, 0f);
            edge.transform.localScale = new Vector3(width, 0.08f, 1f);
            SpriteRenderer edgeRenderer = edge.AddComponent<SpriteRenderer>();
            edgeRenderer.sprite = square;
            edgeRenderer.color = new Color(0.72f, 0.45f, 0.22f);
            edgeRenderer.sharedMaterial = litMaterial;
            edgeRenderer.sortingOrder = 1;

            Rivet(root.transform, new Vector2(-width * 0.5f + 0.22f, height * 0.5f - 0.22f));
            Rivet(root.transform, new Vector2(width * 0.5f - 0.22f, height * 0.5f - 0.22f));
        }

        if (fading)
        {
            ObjetoDesvanecible fade = root.AddComponent<ObjetoDesvanecible>();
            Set(fade, "jugador", player.GetComponent<Rigidbody2D>());
            Set(fade, "aparecerCuando", ObjetoDesvanecible.EstadoJugador.EnMovimiento);
            Set(fade, "permitirDesaparecerConJugadorEncima", true);
            Set(fade, "mantenerHitboxDuranteDesaparicion", true);
            Set(fade, "velocidadAparicion", 2f);
            Set(fade, "velocidadDesaparicion", 2f);
            Set(fade, "iniciarVisible", true);
        }

        return root;
    }

    private static void Rivet(Transform parent, Vector2 position)
    {
        GameObject rivet = new GameObject("Remache");
        rivet.transform.SetParent(parent, false);
        rivet.transform.localPosition = position;
        rivet.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
        SpriteRenderer sr = rivet.AddComponent<SpriteRenderer>();
        sr.sprite = circle;
        sr.color = new Color(0.30f, 0.38f, 0.46f);
        sr.sharedMaterial = litMaterial;
        sr.sortingOrder = 1;
    }

    private static void Checkpoint(string name, float x, float y, Color inactive, Color active)
    {
        GameObject root = new GameObject(name);
        root.transform.position = new Vector3(x, y, 0f);
        root.transform.localScale = new Vector3(0.7f, 2f, 1f);

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = inactive;
        sr.sharedMaterial = litMaterial;
        sr.sortingOrder = 2;

        BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;

        Checkpoint checkpoint = root.AddComponent<Checkpoint>();
        Set(checkpoint, "spriteRenderer", sr);
        Set(checkpoint, "colorInactivo", inactive);
        Set(checkpoint, "colorActivado", active);
    }

    private static void Hazard(string name, float x, float y)
    {
        GameObject go = new GameObject(name);
        go.transform.position = new Vector3(x, y, 0f);
        go.transform.localScale = new Vector3(0.85f, 0.85f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = triangle;
        sr.color = new Color(0.72f, 0.32f, 0.42f);
        sr.sharedMaterial = litMaterial;
        sr.sortingOrder = 3;

        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.8f, 0.8f);

        ObjetoMortal mortal = go.AddComponent<ObjetoMortal>();
        Set(mortal, "efectoMuerte", deathEffect);
    }

    private static void MemoryOrb(string name, float x, float y)
    {
        GameObject root = new GameObject(name);
        root.transform.position = new Vector3(x, y, 0f);

        GameObject glow = new GameObject("Halo");
        glow.transform.SetParent(root.transform, false);
        glow.transform.localScale = new Vector3(3.2f, 3.2f, 1f);
        SpriteRenderer glowSr = glow.AddComponent<SpriteRenderer>();
        glowSr.sprite = circle;
        glowSr.color = new Color(0.45f, 0.78f, 0.92f, 0.14f);
        glowSr.sharedMaterial = litMaterial;
        glowSr.sortingOrder = 1;

        GameObject body = new GameObject("Cuerpo");
        body.transform.SetParent(root.transform, false);
        body.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
        SpriteRenderer bodySr = body.AddComponent<SpriteRenderer>();
        bodySr.sprite = circle;
        bodySr.color = new Color(0.78f, 0.92f, 1f);
        bodySr.sharedMaterial = litMaterial;
        bodySr.sortingOrder = 3;

        ImanNostalgia magnet = root.AddComponent<ImanNostalgia>();
        Set(magnet, "radioAtraccion", 4.5f);
        Set(magnet, "fuerzaAtraccion", 6f);
        Set(magnet, "fuerzaMaxima", 9f);
        Set(magnet, "reducirVuelo", true);
        Set(magnet, "resistenciaVuelo", 2f);
        Set(magnet, "resistenciaMaxima", 4f);
        Set(magnet, "atraerJugador", true);
        Set(magnet, "mostrarRadio", true);
        Set(magnet, "etiquetaJugador", "Jugador");

        PointLight("Luz recuerdo", new Vector3(x, y, 0f), new Color(0.45f, 0.78f, 0.92f), 1.2f, 5f);
    }

    private static GameObject Gear(
        string name, Transform parent, Vector2 position, float radius, int teeth,
        Color bodyColor, Color toothColor, int sorting, float speed, bool hazard)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;

        GameObject body = new GameObject("Cuerpo");
        body.transform.SetParent(root.transform, false);
        body.transform.localScale = new Vector3(radius * 2f, radius * 2f, 1f);
        SpriteRenderer bodySr = body.AddComponent<SpriteRenderer>();
        bodySr.sprite = circle;
        bodySr.color = bodyColor;
        bodySr.sharedMaterial = litMaterial;
        bodySr.sortingOrder = sorting;

        for (int i = 0; i < teeth; i++)
        {
            float angle = i * Mathf.PI * 2f / teeth;
            GameObject tooth = new GameObject("Diente " + i);
            tooth.transform.SetParent(root.transform, false);
            tooth.transform.localPosition = new Vector3(
                Mathf.Cos(angle) * radius * 0.95f,
                Mathf.Sin(angle) * radius * 0.95f, 0f);
            tooth.transform.localRotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg);
            tooth.transform.localScale = new Vector3(radius * 0.38f, radius * 0.18f, 1f);
            SpriteRenderer toothSr = tooth.AddComponent<SpriteRenderer>();
            toothSr.sprite = square;
            toothSr.color = toothColor;
            toothSr.sharedMaterial = litMaterial;
            toothSr.sortingOrder = sorting;
        }

        RotadorVisual rotator = root.AddComponent<RotadorVisual>();
        Set(rotator, "velocidad", speed);

        if (hazard)
        {
            Circle("Centro", root.transform, Vector2.zero, radius * 0.42f,
                new Color(0.65f, 0.18f, 0.22f), 4, false);
            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = radius * 0.8f;
            ObjetoMortal mortal = root.AddComponent<ObjetoMortal>();
            Set(mortal, "efectoMuerte", deathEffect);
        }

        return root;
    }

    private static void Saw(string name, float x, float y, float radius)
    {
        Gear(name, null, new Vector2(x, y), radius, 12,
            new Color(0.55f, 0.60f, 0.66f), new Color(0.78f, 0.82f, 0.86f), 3, 140f, true);
    }

    private static void BackgroundGear(
        Transform parent, Vector2 position, float radius, int teeth,
        Color body, Color tooth, float speed)
    {
        Gear("Engranaje fondo", parent, position, radius, teeth, body, tooth, -75, speed, false);
    }

    private static void Pipe(Transform parent, Vector2 position, Vector2 size)
    {
        GameObject pipe = new GameObject("Tuberia");
        pipe.transform.SetParent(parent, false);
        pipe.transform.localPosition = position;
        pipe.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer sr = pipe.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = new Color(0.34f, 0.22f, 0.14f);
        sr.sharedMaterial = litMaterial;
        sr.sortingOrder = -78;

        GameObject joint = new GameObject("Junta");
        joint.transform.SetParent(pipe.transform, false);
        joint.transform.localPosition = new Vector3(size.x > size.y ? -0.45f : 0f, size.x > size.y ? 0f : -0.45f, 0f);
        joint.transform.localScale = new Vector3(0.14f, 0.14f, 1f);
        SpriteRenderer jointSr = joint.AddComponent<SpriteRenderer>();
        jointSr.sprite = circle;
        jointSr.color = new Color(0.55f, 0.34f, 0.18f);
        jointSr.sharedMaterial = litMaterial;
        jointSr.sortingOrder = -77;
    }

    private static void PipeVertical(Transform parent, Vector2 position, Vector2 size)
    {
        Pipe(parent, position, size);
    }

    private static void Button(
        string name, float x, float y, ControlBotones control,
        MovimientoObjeto directTarget, string label)
    {
        Platform(name + " base", x, y - 1.55f, 1.4f, 1.8f, true, false);

        GameObject root = new GameObject(name);
        root.transform.position = new Vector3(x, y, 0f);
        root.transform.localScale = new Vector3(1.3f, 1.3f, 1f);

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = circle;
        sr.color = new Color(0.47f, 0.78f, 0.92f);
        sr.sharedMaterial = litMaterial;
        sr.sortingOrder = 3;

        BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(1.2f, 1.2f);

        BotonContacto button = root.AddComponent<BotonContacto>();
        Set(button, "etiquetaJugador", "Jugador");
        Set(button, "activarUnaSolaVez", true);
        Set(button, "sprite", sr);
        Set(button, "colorNormal", new Color(0.47f, 0.78f, 0.92f));
        Set(button, "colorActivado", new Color(1f, 0.65f, 0.25f));

        if (control != null)
            Engage(button, "alActivarse", control.RegistrarBoton);
        else if (directTarget != null)
            Engage(button, "alActivarse", directTarget.IniciarMovimiento);

        PointLight("Luz " + name, new Vector3(x, y, 0f), new Color(0.47f, 0.78f, 0.92f), 1f, 4f);
    }

    private static void Goal(
        string name, float x, float y, string sceneName, string message,
        Color doorColor, Color lightColor)
    {
        GameObject root = new GameObject(name);
        root.transform.position = new Vector3(x, y, 0f);

        GameObject halo = new GameObject("Halo");
        halo.transform.SetParent(root.transform, false);
        halo.transform.localScale = new Vector3(3f, 3f, 1f);
        SpriteRenderer haloRenderer = halo.AddComponent<SpriteRenderer>();
        haloRenderer.sprite = circle;
        haloRenderer.color = new Color(lightColor.r, lightColor.g, lightColor.b, 0.12f);
        haloRenderer.sharedMaterial = litMaterial;
        haloRenderer.sortingOrder = 1;

        GameObject door = new GameObject("Puerta");
        door.transform.SetParent(root.transform, false);
        door.transform.localScale = new Vector3(1.5f, 3f, 1f);
        SpriteRenderer doorRenderer = door.AddComponent<SpriteRenderer>();
        doorRenderer.sprite = square;
        doorRenderer.color = doorColor;
        doorRenderer.sharedMaterial = litMaterial;
        doorRenderer.sortingOrder = 2;

        BoxCollider2D collider = root.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(1.5f, 3f);

        CambiarNivel change = root.AddComponent<CambiarNivel>();
        Set(change, "nombreEscena", sceneName);
        Set(change, "mensaje", message);

        PointLight("Luz meta", new Vector3(x, y, 0f), lightColor, 1.6f, 8f);
    }

    private static void Mountains(
        Transform parent, int count, Color color, int sorting,
        float yMin, float yMax, float scaleMin, float scaleMax, int seed)
    {
        System.Random random = new System.Random(seed);
        float step = 420f / count;

        for (int i = 0; i < count; i++)
        {
            float x = -80f + i * step + Range(random, -10f, 10f);
            float y = Range(random, yMin, yMax);
            float scale = Range(random, scaleMin, scaleMax);
            GameObject go = new GameObject("Montana " + i);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = triangle;
            sr.color = color;
            sr.sharedMaterial = litMaterial;
            sr.sortingOrder = sorting;
        }
    }

    private static void Stars(
        Transform parent, int count, Color color, int sorting,
        float yMin, float yMax, int seed)
    {
        System.Random random = new System.Random(seed);

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Estrella " + i);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(
                Range(random, -80f, 340f),
                Range(random, yMin, yMax), 0f);
            float size = Range(random, 0.10f, 0.35f);
            go.transform.localScale = new Vector3(size, size, 1f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = square;
            sr.color = new Color(color.r, color.g, color.b, Range(random, 0.35f, 0.9f));
            sr.sharedMaterial = litMaterial;
            sr.sortingOrder = sorting;
        }
    }

    private static void Fog(Transform parent, Vector2 position, Vector2 size, float alpha)
    {
        GameObject fog = new GameObject("Neblina");
        fog.transform.SetParent(parent, false);
        fog.transform.localPosition = position;
        fog.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer sr = fog.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = new Color(0.75f, 0.85f, 1f, alpha);
        sr.sharedMaterial = litMaterial;
        sr.sortingOrder = -60;

        DerivaNeblina drift = fog.AddComponent<DerivaNeblina>();
        Set(drift, "amplitudHorizontal", 1.5f);
        Set(drift, "amplitudVertical", 0.08f);
        Set(drift, "velocidad", 0.12f);
    }

    private static Transform Container(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = Vector3.zero;
        return go.transform;
    }

    private static void Follow(Transform target, float amount)
    {
        SeguirCamaraFondo follow = target.gameObject.AddComponent<SeguirCamaraFondo>();
        Set(follow, "camara", camera.transform);
        Set(follow, "desplazamiento", Vector2.zero);
        Set(follow, "seguimiento", amount);
    }

    private static SpriteRenderer Circle(
        string name, Transform parent, Vector2 position, float scale,
        Color color, int sorting, bool raycast)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = new Vector3(scale, scale, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = circle;
        sr.color = color;
        sr.sharedMaterial = litMaterial;
        sr.sortingOrder = sorting;
        return sr;
    }

    private static Light2D PointLight(
        string name, Vector3 position, Color color, float intensity, float radius)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        Light2D light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightInnerRadius = radius * 0.25f;
        light.pointLightOuterRadius = radius;
        return light;
    }

    private static void EnsureBuild(string path)
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (scenes.Exists(scene => scene.path == path))
            return;

        scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static float Range(System.Random random, float min, float max)
    {
        return min + (float)random.NextDouble() * (max - min);
    }

    // ------------------------------------------------------------------
    // Serialized helpers
    // ------------------------------------------------------------------

    private static T FindChild<T>(Transform root, string path) where T : Component
    {
        Transform target = root;
        foreach (string part in path.Split('/'))
        {
            target = target.Find(part);
            if (target == null)
                return null;
        }

        return target.GetComponent<T>();
    }

    private static void Set(UnityEngine.Object target, string field, object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogWarning("LUCID: campo '" + field + "' no encontrado en " + target.GetType().Name);
            return;
        }

        switch (value)
        {
            case null:
                property.objectReferenceValue = null;
                break;
            case UnityEngine.Object reference:
                property.objectReferenceValue = reference;
                break;
            case bool boolean:
                property.boolValue = boolean;
                break;
            case int integer:
                property.intValue = integer;
                break;
            case float number:
                property.floatValue = number;
                break;
            case string text:
                property.stringValue = text;
                break;
            case Vector2 vector2:
                property.vector2Value = vector2;
                break;
            case Vector3 vector3:
                property.vector3Value = vector3;
                break;
            case Color color:
                property.colorValue = color;
                break;
            case Enum enumValue:
                property.enumValueIndex = Convert.ToInt32(enumValue);
                break;
            default:
                Debug.LogWarning("LUCID: tipo no soportado para '" + field + "': " + value.GetType());
                return;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Engage(Component target, string eventField, UnityAction action)
    {
        FieldInfo field = target.GetType().GetField(
            eventField,
            BindingFlags.Instance | BindingFlags.NonPublic);

        if (field == null)
        {
            Debug.LogError("LUCID: evento '" + eventField + "' no encontrado en " + target.GetType().Name);
            return;
        }

        UnityEvent unityEvent = field.GetValue(target) as UnityEvent;
        if (unityEvent == null)
        {
            Debug.LogError("LUCID: '" + eventField + "' no es UnityEvent");
            return;
        }

        UnityEventTools.AddPersistentListener(unityEvent, action);
    }
}
#endif
