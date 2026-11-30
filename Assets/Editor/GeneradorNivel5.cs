#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds "Nivel 5 - El Ojo" from the same visual language as Nivel 1:
/// white platforms, purple/magenta parallax mountains, a blue moon, red hazards
/// and a ghost player. It remixes the mechanics already present in the project.
/// </summary>
public static class GeneradorNivel5
{
    private const string ScenePath = "Assets/Scenes/Nivel 5.unity";
    private const int GroundLayer = 3;

    private static Sprite square;
    private static Sprite triangle;
    private static Sprite circle;
    private static Sprite ghost;
    private static Material litMaterial;
    private static Material lineMaterial;
    private static GameObject deathEffect;
    private static GameObject hudPrefab;
    private static GameObject pausePrefab;
    private static AudioClip levelMusic;
    private static Transform platformRoot;
    private static GameObject player;

    [MenuItem("LUCID/Generar Nivel 5")]
    public static void Generate()
    {
        SaveActiveSceneIfNeeded();
        LoadAssets();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateGlobalLight();
        player = CreatePlayer(new Vector3(-16f, 1.4f, 0f));
        Camera camera = CreateCamera(player.transform);
        CreateManagers();

        platformRoot = new GameObject("Plataformas").transform;

        BuildActOne();
        BuildActTwo();
        BuildActThree();
        BuildKillFloor();
        BuildBackground(camera.transform);
        BuildUI();
        CreateMusic();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("LUCID: Nivel 5 generado en " + ScenePath);
    }

    // ------------------------------------------------------------------
    // Resources
    // ------------------------------------------------------------------

    private static void LoadAssets()
    {
        const string defaults = "Packages/com.unity.2d.sprite/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/";
        square = LoadSprite(defaults + "Square.png");
        triangle = LoadSprite(defaults + "Triangle.png");
        circle = LoadSprite(defaults + "Circle.png");
        ghost = LoadSprite("Assets/personaje/fotograma0000.png");

        litMaterial = AssetDatabase.LoadAssetAtPath<Material>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
        lineMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        if (lineMaterial == null)
            lineMaterial = new Material(Shader.Find("Sprites/Default"));

        deathEffect = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/EfectoMuerte.prefab");
        hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/UI/HUDPlataformas.prefab");
        pausePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/UI/Pausa.prefab");
        levelMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/audio/nivel_1.mp3");
        if (levelMusic == null)
            levelMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Musica/nivel 0.mp3");
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
            return sprite;

        foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite found)
                return found;
        }

        Debug.LogError("LUCID: no se encontro el sprite " + path);
        return null;
    }

    private static void SaveActiveSceneIfNeeded()
    {
        Scene active = SceneManager.GetActiveScene();
        if (active.IsValid() && active.isDirty)
            EditorSceneManager.SaveScene(active);
    }

    // ------------------------------------------------------------------
    // World setup
    // ------------------------------------------------------------------

    private static void CreateGlobalLight()
    {
        GameObject go = new GameObject("Global Light 2D");
        Light2D light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.color = Color.white;
        light.intensity = 1f;
    }

    private static GameObject CreatePlayer(Vector3 position)
    {
        GameObject go = new GameObject("Jugador");
        go.tag = "Jugador";
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.2f, 0.2f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = ghost;
        renderer.sharedMaterial = litMaterial;
        renderer.sortingOrder = 2;
        renderer.color = Color.white;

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

    private static Camera CreateCamera(Transform target)
    {
        GameObject go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = new Vector3(target.position.x, 5f, -10f);

        Camera camera = go.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 20f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1000f;

        go.AddComponent<AudioListener>();

        if (go.GetComponent<UniversalAdditionalCameraData>() == null)
            go.AddComponent<UniversalAdditionalCameraData>();

        CamaraNivel3 follow = go.AddComponent<CamaraNivel3>();
        Set(follow, "objetivo", target);
        Set(follow, "zonaMuerta", new Vector2(1.6f, 0.9f));
        Set(follow, "adelantoMirada", 1.3f);
        Set(follow, "suavizado", 0.18f);
        Set(follow, "limitesMin", new Vector2(-60f, -10f));
        Set(follow, "limitesMax", new Vector2(260f, 20f));

        return camera;
    }

    private static void CreateManagers()
    {
        GameObject start = new GameObject("PuntoInicio");
        start.transform.position = new Vector3(-18f, 1.4f, 0f);

        GameObject checkpointManager = new GameObject("CheckpointManager");
        checkpointManager.transform.position = Vector3.zero;
        checkpointManager.AddComponent<CheckpointManager>();

        GameObject lives = new GameObject("SistemaVidas");
        lives.transform.position = Vector3.zero;
        SistemaVidas system = lives.AddComponent<SistemaVidas>();
        Set(system, "vidasMaximas", 3);
    }

    // ------------------------------------------------------------------
    // Level geometry
    // ------------------------------------------------------------------

    private static void BuildActOne()
    {
        Platform("Inicio", -16f, 0f, 16f, 1f, Color.white);
        Platform("Paso 1", -2f, 0.6f, 8f, 1f, Color.white);
        Platform("Paso 2", 7f, 1.4f, 7f, 1f, Color.white);
        Platform("Paso 3", 15.5f, 2.6f, 6f, 1f, Color.white);
        Platform("Paso 4", 26f, 2f, 10f, 1f, Color.white);
        Platform("Paso 5", 36f, 3.2f, 5f, 1f, Color.white);
        Platform("Descanso 1", 47f, 3.2f, 12f, 1f, Color.white);

        Checkpoint("Checkpoint 1", new Vector3(44f, 4.7f, 0f));

        Hazard("Puas 1", new Vector3(8f, 2.4f, 0f));
        Hazard("Puas 2", new Vector3(29f, 3f, 0f));
        Hazard("Puas 3", new Vector3(50f, 4.2f, 0f));
    }

    private static void BuildActTwo()
    {
        DisappearingPlatform("Fragmento 1", 58f, 2.6f, 6f);
        DisappearingPlatform("Fragmento 2", 66f, 3.8f, 5f);
        DisappearingPlatform("Fragmento 3", 73.5f, 3f, 5f);
        DisappearingPlatform("Fragmento 4", 80.5f, 4.2f, 4f);
        DisappearingPlatform("Fragmento 5", 86.5f, 3.4f, 4f);

        GameObject moving = Platform("Plataforma movil", 92.5f, 3.4f, 5f, 1f,
            new Color(0.75f, 0.9f, 1f));
        Rigidbody2D body = moving.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.useFullKinematicContacts = true;
        PlataformaMovilNivel3 mover = moving.AddComponent<PlataformaMovilNivel3>();
        Set(mover, "puntoA", new Vector2(92.5f, 3.4f));
        Set(mover, "puntoB", new Vector2(102.5f, 3.4f));
        Set(mover, "velocidad", 2.5f);
        Set(mover, "pausaEnExtremos", 0.4f);

        DisappearingPlatform("Fragmento 6", 109f, 4f, 5f);

        Platform("Descanso 2", 119.5f, 4f, 11f, 1f, Color.white);
        Checkpoint("Checkpoint 2", new Vector3(116f, 5.5f, 0f));
        Hazard("Puas 4", new Vector3(122f, 5f, 0f));
    }

    private static void BuildActThree()
    {
        Platform("Arena del ojo", 137f, 4f, 20f, 1f, Color.white);

        GameObject controlObject = new GameObject("ControlBotones");
        controlObject.transform.position = new Vector3(137f, 6.5f, 0f);
        ControlBotones control = controlObject.AddComponent<ControlBotones>();
        Set(control, "botonesNecesarios", 2);

        Boton("Boton A", new Vector3(130f, 5.8f, 0f), control);
        Boton("Boton B", new Vector3(144f, 5.8f, 0f), control);

        GameObject bridge = Platform("Puente", 140f, 4f, 14f, 1f,
            new Color(0.65f, 0.95f, 1f));
        MovimientoObjeto bridgeMotion = bridge.AddComponent<MovimientoObjeto>();
        Set(bridgeMotion, "desplazamiento", new Vector3(14f, 0f, 0f));
        Set(bridgeMotion, "velocidad", 3f);
        Set(bridgeMotion, "efecto", MovimientoObjeto.EfectoMovimiento.AcelerarDesacelerar);
        Set(bridgeMotion, "regresarAlInicio", false);
        Engage(control, "alCompletar", bridgeMotion.IniciarMovimiento);

        Platform("Salida del ojo", 167f, 4f, 10f, 1f, Color.white);
        Checkpoint("Checkpoint 3", new Vector3(165f, 5.5f, 0f));

        Platform("Final 1", 181f, 4f, 14f, 1f, Color.white);
        Platform("Final 2", 195f, 4f, 10f, 1f, Color.white);

        Hazard("Puas 5", new Vector3(179f, 5f, 0f));
        Hazard("Puas 6", new Vector3(193f, 5f, 0f));

        Goal("Meta", new Vector3(197f, 6f, 0f));

        PointLight("Luz meta", new Vector3(197f, 6f, 0f), new Color(0.4f, 0.95f, 1f), 1.6f, 7f);
    }

    private static void BuildKillFloor()
    {
        GameObject kill = new GameObject("Abismo");
        kill.transform.position = new Vector3(100f, -12f, 0f);
        BoxCollider2D collider = kill.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(320f, 2f);
        ObjetoMortal mortal = kill.AddComponent<ObjetoMortal>();
        Set(mortal, "efectoMuerte", deathEffect);
    }

    private static GameObject Platform(string name, float x, float y, float width, float height, Color color)
    {
        GameObject go = new GameObject(name);
        go.layer = GroundLayer;
        go.transform.SetParent(platformRoot, false);
        go.transform.localPosition = new Vector3(x, y, 0f);
        go.transform.localScale = new Vector3(width, height, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = color;
        renderer.sharedMaterial = litMaterial;
        renderer.sortingOrder = 0;

        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;

        return go;
    }

    private static void DisappearingPlatform(string name, float x, float y, float width)
    {
        GameObject go = Platform(name, x, y, width, 1f, Color.white);
        ObjetoDesvanecible fade = go.AddComponent<ObjetoDesvanecible>();
        Set(fade, "jugador", player.GetComponent<Rigidbody2D>());
        Set(fade, "umbralMovimiento", 0.1f);
        Set(fade, "aparecerCuando", ObjetoDesvanecible.EstadoJugador.EnMovimiento);
        Set(fade, "permitirDesaparecerConJugadorEncima", true);
        Set(fade, "mantenerHitboxDuranteDesaparicion", true);
        Set(fade, "velocidadAparicion", 2f);
        Set(fade, "velocidadDesaparicion", 2f);
        Set(fade, "iniciarVisible", true);
    }

    private static void Checkpoint(string name, Vector3 position)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.6f, 2f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = new Color(0.55f, 0.65f, 0.85f);
        renderer.sharedMaterial = litMaterial;
        renderer.sortingOrder = 1;

        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;

        Checkpoint checkpoint = go.AddComponent<Checkpoint>();
        Set(checkpoint, "spriteRenderer", renderer);
        Set(checkpoint, "colorInactivo", new Color(0.55f, 0.65f, 0.85f));
        Set(checkpoint, "colorActivado", new Color(0.1f, 1f, 1f));
    }

    private static void Hazard(string name, Vector3 position)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.85f, 0.85f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = triangle;
        renderer.color = new Color(1f, 0.12f, 0.12f);
        renderer.sharedMaterial = litMaterial;
        renderer.sortingOrder = 3;

        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.8f, 0.8f);

        ObjetoMortal mortal = go.AddComponent<ObjetoMortal>();
        Set(mortal, "efectoMuerte", deathEffect);
    }

    private static void Boton(string name, Vector3 position, ControlBotones control)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = Color.white;
        renderer.sharedMaterial = litMaterial;
        renderer.sortingOrder = 2;

        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;

        BotonContacto button = go.AddComponent<BotonContacto>();
        Set(button, "etiquetaJugador", "Jugador");
        Set(button, "activarUnaSolaVez", true);
        Set(button, "sprite", renderer);
        Set(button, "colorNormal", Color.white);
        Set(button, "colorActivado", new Color(0.2f, 1f, 0.5f));
        Engage(button, "alActivarse", control.RegistrarBoton);

        Platform(name + " pilar", position.x, position.y - 0.8f, 1f, 1f, Color.white);
    }

    private static void Goal(string name, Vector3 position)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = new Vector3(1.5f, 3f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = new Color(0.75f, 0.95f, 1f);
        renderer.sharedMaterial = litMaterial;
        renderer.sortingOrder = 2;

        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;

        CambiarNivel change = go.AddComponent<CambiarNivel>();
        Set(change, "nombreEscena", "Menu");
        Set(change, "mensaje", "EL SUEÑO TERMINÓ");
    }

    // ------------------------------------------------------------------
    // Background
    // ------------------------------------------------------------------

    private static void BuildBackground(Transform camera)
    {
        GameObject background = new GameObject("Fondo");
        background.transform.position = Vector3.zero;

        Transform far = Container("Montanas lejanas", background.transform);
        FollowCamera(far, camera, 0.75f);
        AddMountains(far, 13, new Color(0.156f, 0.105f, 0.351f), -80, -18f, 2f, 12f, 22f, 11);

        Transform near = Container("Montanas cercanas", background.transform);
        FollowCamera(near, camera, 0.5f);
        AddMountains(near, 15, new Color(0.447f, 0f, 0.585f), -70, -22f, -6f, 16f, 28f, 23);

        Transform stars = Container("Estrellas", background.transform);
        FollowCamera(stars, camera, 0.25f);
        AddStars(stars, 26, 37);

        BuildMoon(new Vector3(2f, 19f, 0f));
        BuildEyeBoss(new Vector3(137f, 16f, 0f), camera);
    }

    private static Transform Container(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = Vector3.zero;
        return go.transform;
    }

    private static void FollowCamera(Transform target, Transform camera, float amount)
    {
        SeguirCamaraFondo follow = target.gameObject.AddComponent<SeguirCamaraFondo>();
        Set(follow, "camara", camera);
        Set(follow, "desplazamiento", Vector2.zero);
        Set(follow, "seguimiento", amount);
    }

    private static void AddMountains(
        Transform parent, int count, Color color, int sortingOrder,
        float yMin, float yMax, float scaleMin, float scaleMax, int seed)
    {
        System.Random random = new System.Random(seed);
        float step = 400f / count;

        for (int i = 0; i < count; i++)
        {
            float x = -60f + i * step + Range(random, -8f, 8f);
            float y = Range(random, yMin, yMax);
            float scale = Range(random, scaleMin, scaleMax);

            GameObject go = new GameObject("Montana " + i);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = triangle;
            renderer.color = color;
            renderer.sharedMaterial = litMaterial;
            renderer.sortingOrder = sortingOrder;
        }
    }

    private static void AddStars(Transform parent, int count, int seed)
    {
        System.Random random = new System.Random(seed);

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Estrella " + i);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(
                Range(random, -60f, 310f),
                Range(random, 6f, 27f),
                0f);
            float size = Range(random, 0.12f, 0.4f);
            go.transform.localScale = new Vector3(size, size, 1f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = square;
            renderer.color = new Color(1f, 1f, 1f, Range(random, 0.45f, 0.9f));
            renderer.sharedMaterial = litMaterial;
            renderer.sortingOrder = -75;
        }
    }

    private static void BuildMoon(Vector3 position)
    {
        GameObject moon = new GameObject("Luna");
        moon.transform.position = position;

        GameObject aura = new GameObject("Aura");
        aura.transform.SetParent(moon.transform, false);
        AuraJefeFondo glow = aura.AddComponent<AuraJefeFondo>();
        Set(glow, "colorAura", new Color(0.65f, 0.85f, 1f));
        Set(glow, "intensidad", 1.4f);
        Set(glow, "tamanoAura", 9f);
        Set(glow, "velocidadPulso", 0.8f);
        Set(glow, "variacionTamano", 0.12f);
        Set(glow, "variacionIntensidad", 0.18f);
        Set(glow, "cantidadCapas", 6);
        Set(glow, "separacionCapas", 0.18f);
        Set(glow, "sortingLayer", "Default");
        Set(glow, "sortingOrder", -91);
        Set(glow, "incrementoOrden", -1);

        GameObject body = new GameObject("Cuerpo");
        body.transform.SetParent(moon.transform, false);
        body.transform.localScale = new Vector3(6f, 6f, 1f);
        SpriteRenderer bodyRenderer = body.AddComponent<SpriteRenderer>();
        bodyRenderer.sprite = circle;
        bodyRenderer.color = new Color(0.322f, 0.524f, 0.639f);
        bodyRenderer.sharedMaterial = litMaterial;
        bodyRenderer.sortingOrder = -85;

        for (int i = 0; i < 4; i++)
        {
            GameObject ray = new GameObject("Rayo " + i);
            ray.transform.SetParent(moon.transform, false);
            ray.transform.localRotation = Quaternion.Euler(0f, 0f, i * 45f);
            ray.transform.localScale = new Vector3(0.16f, 18f, 1f);

            SpriteRenderer rayRenderer = ray.AddComponent<SpriteRenderer>();
            rayRenderer.sprite = square;
            rayRenderer.color = new Color(1f, 1f, 1f, 0.055f);
            rayRenderer.sharedMaterial = litMaterial;
            rayRenderer.sortingOrder = -88;
        }
    }

    private static void BuildEyeBoss(Vector3 position, Transform camera)
    {
        GameObject eye = new GameObject("Ojo Jefe");
        eye.transform.position = position;

        GameObject aura = new GameObject("Aura");
        aura.transform.SetParent(eye.transform, false);
        AuraJefeFondo glow = aura.AddComponent<AuraJefeFondo>();
        Set(glow, "colorAura", new Color(0.45f, 0.8f, 1f));
        Set(glow, "intensidad", 1.8f);
        Set(glow, "tamanoAura", 10f);
        Set(glow, "velocidadPulso", 0.7f);
        Set(glow, "variacionTamano", 0.1f);
        Set(glow, "variacionIntensidad", 0.2f);
        Set(glow, "cantidadCapas", 7);
        Set(glow, "separacionCapas", 0.16f);
        Set(glow, "sortingLayer", "Default");
        Set(glow, "sortingOrder", -61);
        Set(glow, "incrementoOrden", -1);

        GameObject halo = new GameObject("Halo");
        halo.transform.SetParent(eye.transform, false);
        halo.transform.localScale = new Vector3(7f, 7f, 1f);
        SpriteRenderer haloRenderer = halo.AddComponent<SpriteRenderer>();
        haloRenderer.sprite = circle;
        haloRenderer.color = new Color(0.322f, 0.524f, 0.639f);
        haloRenderer.sharedMaterial = litMaterial;
        haloRenderer.sortingOrder = -60;

        GameObject sphere = new GameObject("Esfera");
        sphere.transform.SetParent(eye.transform, false);
        sphere.transform.localScale = new Vector3(2.4f, 2.4f, 1f);
        SpriteRenderer sphereRenderer = sphere.AddComponent<SpriteRenderer>();
        sphereRenderer.sprite = circle;
        sphereRenderer.color = Color.white;
        sphereRenderer.sharedMaterial = litMaterial;
        sphereRenderer.sortingOrder = -59;

        GameObject pupil = new GameObject("Pupila");
        pupil.transform.SetParent(eye.transform, false);
        pupil.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
        SpriteRenderer pupilRenderer = pupil.AddComponent<SpriteRenderer>();
        pupilRenderer.sprite = circle;
        pupilRenderer.color = new Color(0.02f, 0.02f, 0.04f);
        pupilRenderer.sharedMaterial = litMaterial;
        pupilRenderer.sortingOrder = -58;

        GameObject rayObject = new GameObject("Rayo Ojo");
        rayObject.transform.SetParent(eye.transform, false);
        rayObject.transform.localPosition = Vector3.zero;

        LineRenderer line = rayObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = false;
        line.startWidth = 0.5f;
        line.endWidth = 0.5f;
        line.numCapVertices = 4;
        line.material = lineMaterial;
        line.sortingOrder = 5;
        line.enabled = false;
        line.SetPosition(0, Vector3.zero);
        line.SetPosition(1, Vector3.right * 30f);

        BoxCollider2D rayCollider = rayObject.AddComponent<BoxCollider2D>();
        rayCollider.isTrigger = true;
        rayCollider.enabled = false;

        GameObject core = new GameObject("Nucleo");
        core.transform.SetParent(rayObject.transform, false);
        core.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
        SpriteRenderer coreRenderer = core.AddComponent<SpriteRenderer>();
        coreRenderer.sprite = circle;
        coreRenderer.color = new Color(1f, 0.15f, 0.2f);
        coreRenderer.sharedMaterial = litMaterial;
        coreRenderer.sortingOrder = 6;

        RayoOdio ray = rayObject.AddComponent<RayoOdio>();
        Set(ray, "tiempoCarga", 1.5f);
        Set(ray, "tiempoAdvertencia", 0.7f);
        Set(ray, "duracionRayo", 0.2f);
        Set(ray, "tiempoRecarga", 2.5f);
        Set(ray, "longitudRayo", 30f);
        Set(ray, "grosorRayo", 0.5f);
        Set(ray, "apuntarAlJugador", true);
        Set(ray, "nucleo", coreRenderer);
        Set(ray, "colorCarga", new Color(1f, 0.1f, 0.1f, 0.25f));
        Set(ray, "colorAdvertencia", new Color(1f, 0.1f, 0.1f, 0.7f));
        Set(ray, "colorAtaque", new Color(1f, 0.1f, 0.1f, 1f));

        ObjetoMortal mortal = rayObject.AddComponent<ObjetoMortal>();
        Set(mortal, "efectoMuerte", deathEffect);

        PointLight("Luz ojo", position, new Color(0.4f, 0.75f, 1f), 2f, 14f);
    }

    private static void PointLight(string name, Vector3 position, Color color, float intensity, float radius)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        Light2D light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightInnerRadius = radius * 0.25f;
        light.pointLightOuterRadius = radius;
    }

    // ------------------------------------------------------------------
    // UI and audio
    // ------------------------------------------------------------------

    private static void BuildUI()
    {
        GameObject start = new GameObject("InicioProgreso");
        start.transform.position = new Vector3(-24f, 0f, 0f);

        GameObject finish = new GameObject("FinProgreso");
        finish.transform.position = new Vector3(200f, 0f, 0f);

        if (hudPrefab != null)
        {
            GameObject hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
            hud.name = "HUD";
            hud.transform.localScale = Vector3.one;

            HUDPlataformas hudScript = hud.GetComponentInChildren<HUDPlataformas>(true);
            if (hudScript == null)
                hudScript = hud.AddComponent<HUDPlataformas>();

            HUDController hudController = hud.GetComponent<HUDController>();
            Text title = FindChild<Text>(hud.transform, "TituloNivel");
            Text hint = FindChild<Text>(hud.transform, "Hint");
            Image mark = FindChild<Image>(hud.transform, "Progress/CheckpointMark");

            Set(hudScript, "hud", hudController);
            Set(hudScript, "titulo", title);
            Set(hudScript, "pista", hint);
            Set(hudScript, "marcaCheckpoint", mark);
            Set(hudScript, "jugador", player.transform);
            Set(hudScript, "inicio", start.transform);
            Set(hudScript, "fin", finish.transform);
            Set(hudScript, "nombreNivel", "NIVEL 5");
            Set(hudScript, "textoPista", "\u2190 \u2192  MOVER     S  SALTAR (x2)     A  DASH");
            Set(hudScript, "duracionTitulo", 4f);
            Set(hudScript, "duracionPista", 8f);

            if (hint != null)
                hint.rectTransform.anchoredPosition = new Vector2(0f, 82f);
        }

        if (pausePrefab != null)
        {
            GameObject pause = (GameObject)PrefabUtility.InstantiatePrefab(pausePrefab);
            pause.name = "Pausa";
            pause.transform.localScale = Vector3.one;
        }

        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }
    }

    private static void CreateMusic()
    {
        GameObject music = new GameObject("MusicaFondo");
        AudioSource source = music.AddComponent<AudioSource>();
        source.clip = levelMusic;
        if (source.clip == null)
            source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Musica/nivel 0.mp3");
        source.loop = true;
        source.playOnAwake = true;
        source.spatialBlend = 0f;
        source.volume = 0.6f;
    }

    private static void AddToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        if (scenes.Exists(scene => scene.path == ScenePath))
            return;

        scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    // ------------------------------------------------------------------
    // Serialized helpers
    // ------------------------------------------------------------------

    private static T FindChild<T>(Transform root, string path) where T : Component
    {
        Transform child = root.Find(path);
        return child != null ? child.GetComponent<T>() : null;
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

    private static void Engage(Component target, string eventField, UnityEngine.Events.UnityAction action)
    {
        FieldInfo field = target.GetType().GetField(
            eventField,
            BindingFlags.Instance | BindingFlags.NonPublic);

        if (field == null)
        {
            Debug.LogError("LUCID: evento '" + eventField + "' no encontrado en " + target.GetType().Name);
            return;
        }

        UnityEngine.Events.UnityEvent unityEvent = field.GetValue(target) as UnityEngine.Events.UnityEvent;
        if (unityEvent == null)
        {
            Debug.LogError("LUCID: '" + eventField + "' no es un UnityEvent");
            return;
        }

        UnityEventTools.AddPersistentListener(unityEvent, action);
    }

    private static float Range(System.Random random, float min, float max)
    {
        return min + (float)random.NextDouble() * (max - min);
    }
}
#endif
