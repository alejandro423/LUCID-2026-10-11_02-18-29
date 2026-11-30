#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Rebuilds the LUCID menus with a melancholic night palette.
/// Run from LUCID > Generar UI Melancolica. The generator is idempotent:
/// it clears the visual children of each UI canvas and rebuilds them.
/// </summary>
public static class GeneradorUI
{
    private const string Theme = "Assets/UI/Theme/";
    private const string Cards = "Assets/UI/LevelCards/";

    private static readonly Color Pale = new Color(0.86f, 0.90f, 1f, 1f);
    private static readonly Color Muted = new Color(0.50f, 0.57f, 0.72f, 1f);
    private static readonly Color Lavender = new Color(0.66f, 0.55f, 0.77f, 1f);
    private static readonly Color Cyan = new Color(0.47f, 0.78f, 0.92f, 1f);
    private static readonly Color Bone = new Color(0.85f, 0.78f, 0.69f, 1f);
    private static readonly Color Rose = new Color(0.69f, 0.42f, 0.50f, 1f);

    private static Sprite background;
    private static Sprite panel;
    private static Sprite buttonNormal;
    private static Sprite buttonHover;
    private static Sprite buttonPressed;
    private static Sprite buttonDisabled;
    private static Sprite buttonGhost;
    private static Sprite sliderTrack;
    private static Sprite sliderFill;
    private static Sprite sliderKnob;
    private static Sprite toggleOff;
    private static Sprite toggleOn;
    private static Sprite toggleKnob;
    private static Sprite dot;
    private static Sprite topBar;
    private static Sprite divider;
    private static Sprite vignette;
    private static Sprite glow;
    private static Sprite iconPlay;
    private static Sprite iconSettings;
    private static Sprite iconExit;
    private static Sprite iconRestart;
    private static Sprite iconMenu;
    private static Sprite iconBack;
    private static Sprite iconChevronLeft;
    private static Sprite iconChevronRight;
    private static Sprite iconLock;
    private static Sprite iconSpeaker;
    private static Sprite iconFullscreen;
    private static Sprite iconMonitor;
    private static Sprite logo;
    private static Sprite titleAjustes;
    private static Sprite titleSeleccion;
    private static Sprite titleGameOver;
    private static Sprite titlePausa;
    private static Sprite[] levelCards;
    private static TMP_FontAsset font;

    [MenuItem("LUCID/Generar UI Melancolica")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("LUCID UI: salí de Play Mode antes de generar la UI.");
            return;
        }

        ConfigureAssets();
        LoadAssets();

        BuildMenu();
        BuildSelection();
        BuildSettings();
        BuildGameOver();
        BuildPausePrefab();
        BuildHudPrefab();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("LUCID: UI melancolica generada.");
    }

    // ------------------------------------------------------------------
    // Assets
    // ------------------------------------------------------------------

    private static void ConfigureAssets()
    {
        Configure(Theme + "Background_Dream.png", Vector4.zero, false);
        Configure(Theme + "Panel.png", new Vector4(32, 32, 32, 32), true);
        Configure(Theme + "Button_Normal.png", new Vector4(24, 24, 24, 24), true);
        Configure(Theme + "Button_Hover.png", new Vector4(24, 24, 24, 24), true);
        Configure(Theme + "Button_Pressed.png", new Vector4(24, 24, 24, 24), true);
        Configure(Theme + "Button_Disabled.png", new Vector4(24, 24, 24, 24), true);
        Configure(Theme + "Button_Ghost.png", new Vector4(24, 24, 24, 24), true);
        Configure(Theme + "Slider_Track.png", new Vector4(8, 8, 8, 8), true);
        Configure(Theme + "Slider_Fill.png", new Vector4(8, 8, 8, 8), true);
        Configure(Theme + "Toggle_Track_Off.png", new Vector4(20, 20, 20, 20), true);
        Configure(Theme + "Toggle_Track_On.png", new Vector4(20, 20, 20, 20), true);

        string[] simple =
        {
            "Slider_Knob", "Toggle_Knob", "Dot", "HUD_TopBar", "Divider", "Vignette", "Glow",
            "Icon_Play", "Icon_Settings", "Icon_Exit", "Icon_Restart", "Icon_Menu", "Icon_Back",
            "Icon_ChevronLeft", "Icon_ChevronRight", "Icon_Lock", "Icon_Speaker",
            "Icon_Fullscreen", "Icon_Monitor", "Logo_LUCID", "Title_Ajustes",
            "Title_Seleccion", "Title_GameOver", "Title_Pausa"
        };

        foreach (string name in simple)
            Configure(Theme + name + ".png", Vector4.zero, true);

        for (int i = 1; i <= 5; i++)
            Configure(Cards + "Level_" + i + ".png", Vector4.zero, false);
    }

    private static void Configure(string path, Vector4 border, bool alpha)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("LUCID UI: no se encontro " + path);
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100f;
        importer.spriteBorder = border;
        importer.alphaIsTransparency = alpha;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 2048;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    private static void LoadAssets()
    {
        background = Load(Theme + "Background_Dream.png");
        panel = Load(Theme + "Panel.png");
        buttonNormal = Load(Theme + "Button_Normal.png");
        buttonHover = Load(Theme + "Button_Hover.png");
        buttonPressed = Load(Theme + "Button_Pressed.png");
        buttonDisabled = Load(Theme + "Button_Disabled.png");
        buttonGhost = Load(Theme + "Button_Ghost.png");
        sliderTrack = Load(Theme + "Slider_Track.png");
        sliderFill = Load(Theme + "Slider_Fill.png");
        sliderKnob = Load(Theme + "Slider_Knob.png");
        toggleOff = Load(Theme + "Toggle_Track_Off.png");
        toggleOn = Load(Theme + "Toggle_Track_On.png");
        toggleKnob = Load(Theme + "Toggle_Knob.png");
        dot = Load(Theme + "Dot.png");
        topBar = Load(Theme + "HUD_TopBar.png");
        divider = Load(Theme + "Divider.png");
        vignette = Load(Theme + "Vignette.png");
        glow = Load(Theme + "Glow.png");
        iconPlay = Load(Theme + "Icon_Play.png");
        iconSettings = Load(Theme + "Icon_Settings.png");
        iconExit = Load(Theme + "Icon_Exit.png");
        iconRestart = Load(Theme + "Icon_Restart.png");
        iconMenu = Load(Theme + "Icon_Menu.png");
        iconBack = Load(Theme + "Icon_Back.png");
        iconChevronLeft = Load(Theme + "Icon_ChevronLeft.png");
        iconChevronRight = Load(Theme + "Icon_ChevronRight.png");
        iconLock = Load(Theme + "Icon_Lock.png");
        iconSpeaker = Load(Theme + "Icon_Speaker.png");
        iconFullscreen = Load(Theme + "Icon_Fullscreen.png");
        iconMonitor = Load(Theme + "Icon_Monitor.png");
        logo = Load(Theme + "Logo_LUCID.png");
        titleAjustes = Load(Theme + "Title_Ajustes.png");
        titleSeleccion = Load(Theme + "Title_Seleccion.png");
        titleGameOver = Load(Theme + "Title_GameOver.png");
        titlePausa = Load(Theme + "Title_Pausa.png");

        levelCards = new Sprite[5];
        for (int i = 0; i < 5; i++)
            levelCards[i] = Load(Cards + "Level_" + (i + 1) + ".png");

        font = TMP_Settings.defaultFontAsset;
        if (font == null)
            font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
    }

    private static Sprite Load(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
            Debug.LogWarning("LUCID UI: sprite no encontrado " + path);
        return sprite;
    }

    // ------------------------------------------------------------------
    // Menu
    // ------------------------------------------------------------------

    private static void BuildMenu()
    {
        Scene scene = Open("Assets/Scenes/Menu.unity");
        Canvas canvas = SetupCanvas(scene);
        Clear(canvas.transform);
        BuildBackground(canvas.transform, 0.38f);

        MenuController controller = UnityEngine.Object.FindFirstObjectByType<MenuController>();

        GameObject logoGroup = New("Logo", canvas.transform);
        CanvasGroup logoCanvas = logoGroup.AddComponent<CanvasGroup>();
        Place(Rect(logoGroup), Mid, Mid, new Vector2(0f, 300f), new Vector2(1100f, 280f));

        Image mark = Img("Marca", logoGroup.transform, logo, Color.white, false, true);
        Place(Rect(mark.gameObject), Mid, Mid, new Vector2(0f, 18f), new Vector2(1040f, 266f));

        TextMeshProUGUI subtitle = Txt(
            "Subtitulo", logoGroup.transform, "un sueño que no querés dejar",
            26f, Muted, TextAlignmentOptions.Center, 5f);
        Place(Rect(subtitle.gameObject), Mid, Mid, new Vector2(0f, -105f), new Vector2(900f, 38f));

        Image rule = Img("Divisor", logoGroup.transform, divider, new Color(0.56f, 0.64f, 0.82f, 0.35f), false);
        Place(Rect(rule.gameObject), Mid, Mid, new Vector2(0f, -134f), new Vector2(360f, 2f));

        GameObject panelObject = New("PanelBotones", canvas.transform);
        Image panelImage = panelObject.AddComponent<Image>();
        panelImage.sprite = panel;
        panelImage.type = Image.Type.Sliced;
        panelImage.raycastTarget = false;
        Place(Rect(panelObject), Mid, Mid, new Vector2(0f, -120f), new Vector2(500f, 360f));

        GameObject content = New("ContenidoBotones", panelObject.transform);
        CanvasGroup contentCanvas = content.AddComponent<CanvasGroup>();
        Stretch(Rect(content));

        Button jugar = Btn("BotonJugar", content.transform, "Jugar", iconPlay,
            new Vector2(420f, 72f), controller != null ? controller.Jugar : null);
        Place(Rect(jugar.gameObject), Mid, Mid, new Vector2(0f, 94f), new Vector2(420f, 72f));

        Button ajustes = Btn("BotonAjustes", content.transform, "Ajustes", iconSettings,
            new Vector2(420f, 72f), controller != null ? controller.Ajustes : null);
        Place(Rect(ajustes.gameObject), Mid, Mid, new Vector2(0f, 0f), new Vector2(420f, 72f));

        Button salir = Btn("BotonSalir", content.transform, "Salir", iconExit,
            new Vector2(420f, 72f), controller != null ? controller.Salir : null);
        Place(Rect(salir.gameObject), Mid, Mid, new Vector2(0f, -94f), new Vector2(420f, 72f));

        TextMeshProUGUI footer = Txt(
            "Pie", canvas.transform, "LUCID · 2026",
            16f, new Color(0.50f, 0.57f, 0.72f, 0.7f), TextAlignmentOptions.Center, 4f);
        Place(Rect(footer.gameObject), Bottom, Bottom, new Vector2(0f, 34f), new Vector2(700f, 28f));

        TextMeshProUGUI version = Txt(
            "Version", canvas.transform, "v1.0",
            14f, new Color(0.50f, 0.57f, 0.72f, 0.55f), TextAlignmentOptions.Right);
        Place(Rect(version.gameObject), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-34f, 30f), new Vector2(120f, 24f));

        if (controller != null)
        {
            Set(controller, "logo", logoCanvas);
            Set(controller, "fondoBotones", Rect(panelObject));
            Set(controller, "contenidoBotones", contentCanvas);
        }

        SetFirstSelected(jugar);
        Save(scene);
    }

    // ------------------------------------------------------------------
    // Level selection
    // ------------------------------------------------------------------

    private static void BuildSelection()
    {
        Scene scene = Open("Assets/Scenes/SeleccionNivel.unity");
        Canvas canvas = SetupCanvas(scene);
        Clear(canvas.transform);
        BuildBackground(canvas.transform, 0.42f);

        ControlSeleccionNivel controller = UnityEngine.Object.FindFirstObjectByType<ControlSeleccionNivel>();

        Image mark = Img("Marca", canvas.transform, logo, new Color(1f, 1f, 1f, 0.85f), false, true);
        Place(Rect(mark.gameObject), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(58f, -44f), new Vector2(230f, 59f));

        Image title = Img("Titulo", canvas.transform, titleSeleccion, Color.white, false, true);
        Place(Rect(title.gameObject), Bottom, Bottom, new Vector2(0f, 810f), new Vector2(860f, 162f));

        TextMeshProUGUI subtitle = Txt(
            "Subtitulo", canvas.transform, "algunos sueños todavía te esperan",
            24f, Muted, TextAlignmentOptions.Center, 3f);
        Place(Rect(subtitle.gameObject), Bottom, Bottom, new Vector2(0f, 772f), new Vector2(900f, 30f));

        string[] names = { "Despertar", "Pulso", "Nostalgia", "Mecanismos", "El Ojo", "Bloqueado", "Bloqueado", "Bloqueado" };
        UnityAction[] actions =
        {
            controller != null ? controller.AbrirNivel1 : null,
            controller != null ? controller.AbrirNivel2 : null,
            controller != null ? controller.AbrirNivel3 : null,
            controller != null ? controller.AbrirNivel4 : null,
            controller != null ? controller.AbrirNivel5 : null,
            null, null, null
        };

        float[] xs = { -378f, -126f, 126f, 378f };
        Button firstCard = null;
        for (int i = 0; i < 8; i++)
        {
            float x = xs[i % 4];
            float y = i < 4 ? 50f : -250f;
            bool unlocked = i < 5;
            Sprite thumb = unlocked ? levelCards[i] : null;
            Button card = BuildCard(canvas.transform, i + 1, names[i], thumb, unlocked, actions[i], new Vector2(x, y));
            if (i == 0)
                firstCard = card;
        }

        Button back = Btn("BotonVolver", canvas.transform, "Volver", iconBack,
            new Vector2(220f, 56f), controller != null ? controller.VolverAlMenu : null, true);
        Place(Rect(back.gameObject), BottomLeft, BottomLeft, new Vector2(58f, 58f), new Vector2(220f, 56f));

        TextMeshProUGUI hint = Txt(
            "Pie", canvas.transform, "Enter · elegir        Esc · volver",
            16f, new Color(0.50f, 0.57f, 0.72f, 0.65f), TextAlignmentOptions.Center, 2f);
        Place(Rect(hint.gameObject), Bottom, Bottom, new Vector2(0f, 30f), new Vector2(700f, 24f));

        SetFirstSelected(firstCard);
        Save(scene);
    }

    private static Button BuildCard(
        Transform parent, int number, string name, Sprite thumb,
        bool unlocked, UnityAction action, Vector2 position)
    {
        GameObject card = New("Nivel " + number, parent);
        Place(Rect(card), Mid, Mid, position, new Vector2(230f, 270f));

        Image image = card.AddComponent<Image>();
        image.sprite = panel;
        image.type = Image.Type.Sliced;
        image.color = unlocked
            ? new Color(0.72f, 0.78f, 0.9f, 1f)
            : new Color(0.55f, 0.6f, 0.72f, 0.45f);
        image.raycastTarget = true;

        Button button = card.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        button.interactable = unlocked;

        if (unlocked && action != null)
            UnityEventTools.AddPersistentListener(button.onClick, action);

        Image halo = Img("Halo", card.transform, glow, new Color(Cyan.r, Cyan.g, Cyan.b, 0f), false);
        Stretch(Rect(halo.gameObject), -10f, -10f, -10f, -10f);

        UIButtonFeedback feedback = card.AddComponent<UIButtonFeedback>();
        Set(feedback, "target", image);
        Set(feedback, "normalSprite", panel);
        Set(feedback, "hoverSprite", null);
        Set(feedback, "pressedSprite", null);
        Set(feedback, "disabledSprite", null);
        Set(feedback, "glow", halo);
        Set(feedback, "hoverScale", 1.015f);
        Set(feedback, "pressScale", 0.99f);
        Set(feedback, "glowAlpha", unlocked ? 0.14f : 0f);

        if (unlocked && thumb != null)
        {
            Image picture = Img("Miniatura", card.transform, thumb, Color.white, false, true);
            Place(Rect(picture.gameObject), TopCenter, TopCenter, new Vector2(0f, -11f), new Vector2(208f, 117f));
        }
        else
        {
            Image lockIcon = Img("Candado", card.transform, iconLock,
                new Color(0.56f, 0.64f, 0.82f, 0.75f), false, true);
            Place(Rect(lockIcon.gameObject), TopCenter, TopCenter, new Vector2(0f, -64f), new Vector2(40f, 40f));
        }

        TextMeshProUGUI numberText = Txt(
            "Numero", card.transform, number.ToString("00"),
            22f, unlocked ? Lavender : Muted, TextAlignmentOptions.Left, 2f);
        Place(Rect(numberText.gameObject), TopLeft, TopLeft, new Vector2(14f, -142f), new Vector2(52f, 28f));

        TextMeshProUGUI nameText = Txt(
            "Nombre", card.transform, name,
            23f, unlocked ? Pale : Muted, TextAlignmentOptions.Left, 0.5f);
        Place(Rect(nameText.gameObject), TopLeft, TopLeft, new Vector2(52f, -142f), new Vector2(164f, 28f));

        Image line = Img("Divisor", card.transform, divider,
            new Color(0.56f, 0.64f, 0.82f, unlocked ? 0.35f : 0.15f), false);
        Place(Rect(line.gameObject), TopLeft, TopLeft, new Vector2(14f, -176f), new Vector2(202f, 1f));

        TextMeshProUGUI status = Txt(
            "Estado", card.transform, unlocked ? "disponible" : "bloqueado",
            15f, unlocked ? Cyan : Muted, TextAlignmentOptions.Left, 2f);
        Place(Rect(status.gameObject), TopLeft, TopLeft, new Vector2(14f, -196f), new Vector2(202f, 24f));

        return button;
    }

    // ------------------------------------------------------------------
    // Settings
    // ------------------------------------------------------------------

    private static void BuildSettings()
    {
        Scene scene = Open("Assets/Scenes/Ajustes.unity");
        Canvas canvas = SetupCanvas(scene);
        Clear(canvas.transform);
        BuildBackground(canvas.transform, 0.52f);

        AjustesController controller = UnityEngine.Object.FindFirstObjectByType<AjustesController>();

        Button back = Btn("BotonVolver", canvas.transform, "Volver", iconBack,
            new Vector2(220f, 56f), null, true);
        Place(Rect(back.gameObject), TopLeft, TopLeft, new Vector2(58f, -56f), new Vector2(220f, 56f));

        GameObject card = New("Tarjeta", canvas.transform);
        Image cardImage = card.AddComponent<Image>();
        cardImage.sprite = panel;
        cardImage.type = Image.Type.Sliced;
        cardImage.raycastTarget = true;
        Place(Rect(card), Mid, Mid, new Vector2(0f, -18f), new Vector2(920f, 640f));

        Image cardGlow = Img("Halo", card.transform, glow, new Color(0.45f, 0.65f, 0.85f, 0.10f), false);
        Stretch(Rect(cardGlow.gameObject), -40f, -40f, -40f, -40f);

        Image title = Img("Titulo", card.transform, titleAjustes, Color.white, false, true);
        Place(Rect(title.gameObject), TopCenter, TopCenter, new Vector2(0f, -34f), new Vector2(420f, 105f));

        TextMeshProUGUI subtitle = Txt(
            "Subtitulo", card.transform, "sonido y pantalla",
            20f, Muted, TextAlignmentOptions.Center, 3f);
        Place(Rect(subtitle.gameObject), TopCenter, TopCenter, new Vector2(0f, -146f), new Vector2(500f, 26f));

        // Volume row
        AddRowLabel(card.transform, "Volumen", iconSpeaker, 84f);
        Slider volume = AddSlider(card.transform, new Vector2(0f, 84f));
        TextMeshProUGUI volumeValue = Txt(
            "ValorVolumen", card.transform, "100%",
            26f, Cyan, TextAlignmentOptions.Right);
        Place(Rect(volumeValue.gameObject), Mid, Mid, new Vector2(330f, 84f), new Vector2(120f, 40f));

        AddDivider(card.transform, 28f);

        // Fullscreen row
        AddRowLabel(card.transform, "Pantalla completa", iconFullscreen, -42f);
        Toggle fullscreen = AddToggle(card.transform, new Vector2(318f, -42f));

        AddDivider(card.transform, -112f);

        // Resolution row
        AddRowLabel(card.transform, "Resolución", iconMonitor, -178f);
        Button previous = IconButton("ResolucionAnterior", card.transform, iconChevronLeft,
            new Vector2(28f, -178f), controller);
        TextMeshProUGUI resolution = Txt(
            "TextoResolucion", card.transform, "1920 x 1080",
            24f, Pale, TextAlignmentOptions.Center, 1f);
        Place(Rect(resolution.gameObject), Mid, Mid, new Vector2(166f, -178f), new Vector2(210f, 40f));
        Button next = IconButton("ResolucionSiguiente", card.transform, iconChevronRight,
            new Vector2(304f, -178f), controller);

        TextMeshProUGUI hint = Txt(
            "Pista", card.transform, "Esc · volver",
            15f, new Color(0.50f, 0.57f, 0.72f, 0.65f), TextAlignmentOptions.Center, 2f);
        Place(Rect(hint.gameObject), BottomCenter, BottomCenter, new Vector2(0f, 34f), new Vector2(400f, 24f));

        if (controller != null)
        {
            Set(controller, "volumenSlider", volume);
            Set(controller, "volumenPorcentaje", volumeValue);
            Set(controller, "pantallaCompletaToggle", fullscreen);
            Set(controller, "resolucionTexto", resolution);
            Set(controller, "resolucionAnterior", previous);
            Set(controller, "resolucionSiguiente", next);
            Set(controller, "volverBoton", back);
        }

        SetFirstSelected(back);
        Save(scene);
    }

    private static void AddRowLabel(Transform parent, string text, Sprite icon, float y)
    {
        Image iconImage = Img("Icono " + text, parent, icon, new Color(0.72f, 0.78f, 0.92f, 0.95f), false, true);
        Place(Rect(iconImage.gameObject), Mid, Mid, new Vector2(-382f, y), new Vector2(26f, 26f));

        TextMeshProUGUI label = Txt("Etiqueta " + text, parent, text, 27f, Pale,
            TextAlignmentOptions.Left, 0.5f);
        Place(Rect(label.gameObject), Mid, Mid, new Vector2(-250f, y), new Vector2(260f, 36f));
    }

    private static Slider AddSlider(Transform parent, Vector2 position)
    {
        GameObject root = New("SliderVolumen", parent);
        Place(Rect(root), Mid, Mid, position, new Vector2(300f, 48f));

        Image hitbox = root.AddComponent<Image>();
        hitbox.color = new Color(0f, 0f, 0f, 0f);
        hitbox.raycastTarget = true;

        Image track = Img("Track", root.transform, sliderTrack, new Color(0.7f, 0.8f, 1f, 0.7f), true);
        Place(Rect(track.gameObject), Mid, Mid, Vector2.zero, new Vector2(300f, 12f));

        GameObject fillArea = New("Fill Area", root.transform);
        Stretch(Rect(fillArea), 6f, 0f, 6f, 0f);

        Image fill = Img("Fill", fillArea.transform, sliderFill, Color.white, true);
        Stretch(Rect(fill.gameObject));

        GameObject handleArea = New("Handle Slide Area", root.transform);
        Stretch(Rect(handleArea), 8f, 0f, 8f, 0f);

        Image handle = Img("Handle", handleArea.transform, sliderKnob, Color.white, false, true);
        Place(Rect(handle.gameObject), Mid, Mid, Vector2.zero, new Vector2(30f, 30f));

        Slider slider = root.AddComponent<Slider>();
        slider.fillRect = Rect(fill.gameObject);
        slider.handleRect = Rect(handle.gameObject);
        slider.targetGraphic = hitbox;
        slider.transition = Selectable.Transition.None;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        return slider;
    }

    private static Toggle AddToggle(Transform parent, Vector2 position)
    {
        GameObject root = New("TogglePantallaCompleta", parent);
        Place(Rect(root), Mid, Mid, position, new Vector2(96f, 48f));

        Image track = root.AddComponent<Image>();
        track.sprite = toggleOff;
        track.type = Image.Type.Sliced;
        track.raycastTarget = true;

        Image knob = Img("Knob", root.transform, toggleKnob, Color.white, false, true);
        Place(Rect(knob.gameObject), Mid, Mid, new Vector2(-24f, 0f), new Vector2(36f, 36f));

        Toggle toggle = root.AddComponent<Toggle>();
        toggle.targetGraphic = track;
        toggle.graphic = null;
        toggle.isOn = true;

        UIToggleVisual visual = root.AddComponent<UIToggleVisual>();
        Set(visual, "toggle", toggle);
        Set(visual, "knob", Rect(knob.gameObject));
        Set(visual, "track", track);
        Set(visual, "offSprite", toggleOff);
        Set(visual, "onSprite", toggleOn);
        Set(visual, "offX", -24f);
        Set(visual, "onX", 24f);

        return toggle;
    }

    private static void AddDivider(Transform parent, float y)
    {
        Image line = Img("Divisor", parent, divider, new Color(0.56f, 0.64f, 0.82f, 0.28f), false);
        Place(Rect(line.gameObject), Mid, Mid, new Vector2(0f, y), new Vector2(780f, 1f));
    }

    private static Button IconButton(string name, Transform parent, Sprite icon, Vector2 position, AjustesController controller)
    {
        GameObject go = New(name, parent);
        Place(Rect(go), Mid, Mid, position, new Vector2(48f, 48f));

        Image image = go.AddComponent<Image>();
        image.sprite = buttonGhost;
        image.type = Image.Type.Sliced;
        image.raycastTarget = true;

        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;

        Image iconImage = Img("Icono", go.transform, icon, new Color(0.82f, 0.87f, 0.98f), false, true);
        Stretch(Rect(iconImage.gameObject), 10f, 10f, 10f, 10f);

        Image halo = Img("Halo", go.transform, glow, new Color(Cyan.r, Cyan.g, Cyan.b, 0f), false);
        Stretch(Rect(halo.gameObject), -6f, -6f, -6f, -6f);

        UIButtonFeedback feedback = go.AddComponent<UIButtonFeedback>();
        Set(feedback, "target", image);
        Set(feedback, "normalSprite", buttonGhost);
        Set(feedback, "hoverSprite", buttonHover);
        Set(feedback, "pressedSprite", buttonPressed);
        Set(feedback, "disabledSprite", buttonDisabled);
        Set(feedback, "glow", halo);
        Set(feedback, "hoverScale", 1.08f);
        Set(feedback, "pressScale", 0.96f);
        Set(feedback, "glowAlpha", 0.22f);

        return button;
    }

    // ------------------------------------------------------------------
    // Game over
    // ------------------------------------------------------------------

    private static void BuildGameOver()
    {
        Scene scene = Open("Assets/Scenes/GameOver.unity");
        Canvas canvas = SetupCanvas(scene);
        Clear(canvas.transform, "GameOverController");
        BuildBackground(canvas.transform, 0.58f);

        GameOverController controller = UnityEngine.Object.FindFirstObjectByType<GameOverController>();

        Image title = Img("Titulo", canvas.transform, titleGameOver, Color.white, false, true);
        Place(Rect(title.gameObject), Mid, Mid, new Vector2(0f, 250f), new Vector2(900f, 160f));

        TextMeshProUGUI subtitle = Txt(
            "Subtitulo", canvas.transform, "no todo sueño se puede despertar",
            24f, Muted, TextAlignmentOptions.Center, 3f);
        Place(Rect(subtitle.gameObject), Mid, Mid, new Vector2(0f, 148f), new Vector2(900f, 32f));

        TextMeshProUGUI level = Txt(
            "Nivel", canvas.transform, "NIVEL 5",
            28f, Cyan, TextAlignmentOptions.Center, 6f);
        Place(Rect(level.gameObject), Mid, Mid, new Vector2(0f, 92f), new Vector2(500f, 40f));

        Button retry = Btn("BotonReintentar", canvas.transform, "Reintentar", iconRestart,
            new Vector2(380f, 68f), null);
        Place(Rect(retry.gameObject), Mid, Mid, new Vector2(0f, 8f), new Vector2(380f, 68f));

        Button selection = Btn("BotonSeleccion", canvas.transform, "Elegir nivel", iconMenu,
            new Vector2(380f, 68f), null);
        Place(Rect(selection.gameObject), Mid, Mid, new Vector2(0f, -82f), new Vector2(380f, 68f));

        Button menu = Btn("BotonMenu", canvas.transform, "Menú", iconBack,
            new Vector2(380f, 68f), null);
        Place(Rect(menu.gameObject), Mid, Mid, new Vector2(0f, -172f), new Vector2(380f, 68f));

        Image footerLogo = Img("Marca", canvas.transform, logo, new Color(1f, 1f, 1f, 0.28f), false, true);
        Place(Rect(footerLogo.gameObject), Bottom, Bottom, new Vector2(0f, 34f), new Vector2(170f, 43f));

        if (controller != null)
        {
            Set(controller, "textoNivel", level);
            Set(controller, "botonReintentar", retry);
            Set(controller, "botonSeleccion", selection);
            Set(controller, "botonMenu", menu);
        }

        SetFirstSelected(retry);
        Save(scene);
    }

    // ------------------------------------------------------------------
    // Pause prefab
    // ------------------------------------------------------------------

    private static void BuildPausePrefab()
    {
        const string path = "Assets/UI/Pausa.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        if (root == null)
        {
            Debug.LogError("LUCID UI: no se pudo abrir " + path);
            return;
        }

        Canvas canvas = root.GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
        }

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        Transform panel = Find(root.transform, "Panel");
        if (panel == null)
        {
            panel = new GameObject("Panel", typeof(RectTransform)).transform;
            panel.SetParent(root.transform, false);
        }

        Clear(panel);
        panel.gameObject.SetActive(true);

        Image overlay = panel.gameObject.GetComponent<Image>();
        if (overlay == null)
            overlay = panel.gameObject.AddComponent<Image>();
        overlay.color = new Color(0.02f, 0.03f, 0.06f, 0.82f);
        overlay.raycastTarget = true;
        Stretch(Rect(panel.gameObject));

        GameObject card = New("Tarjeta", panel);
        Image cardImage = card.AddComponent<Image>();
        cardImage.sprite = panel2();
        cardImage.type = Image.Type.Sliced;
        cardImage.raycastTarget = true;
        Place(Rect(card), Mid, Mid, Vector2.zero, new Vector2(560f, 560f));

        Image title = Img("Titulo", card.transform, titlePausa, Color.white, false, true);
        Place(Rect(title.gameObject), TopCenter, TopCenter, new Vector2(0f, -34f), new Vector2(320f, 96f));

        TextMeshProUGUI subtitle = Txt(
            "Subtitulo", card.transform, "el sueño puede esperar",
            20f, Muted, TextAlignmentOptions.Center, 3f);
        Place(Rect(subtitle.gameObject), TopCenter, TopCenter, new Vector2(0f, -132f), new Vector2(480f, 26f));

        Button resume = Btn("BotonReanudar", card.transform, "Reanudar", iconPlay,
            new Vector2(360f, 64f), null);
        Place(Rect(resume.gameObject), Mid, Mid, new Vector2(0f, 50f), new Vector2(360f, 64f));

        Button restart = Btn("BotonReiniciar", card.transform, "Reiniciar", iconRestart,
            new Vector2(360f, 64f), null);
        Place(Rect(restart.gameObject), Mid, Mid, new Vector2(0f, -30f), new Vector2(360f, 64f));

        Button selection = Btn("BotonSeleccion", card.transform, "Elegir nivel", iconMenu,
            new Vector2(360f, 64f), null);
        Place(Rect(selection.gameObject), Mid, Mid, new Vector2(0f, -110f), new Vector2(360f, 64f));

        Button menu = Btn("BotonMenu", card.transform, "Menú", iconBack,
            new Vector2(360f, 64f), null);
        Place(Rect(menu.gameObject), Mid, Mid, new Vector2(0f, -190f), new Vector2(360f, 64f));

        TextMeshProUGUI hint = Txt(
            "Pista", card.transform, "Esc · reanudar",
            15f, new Color(0.50f, 0.57f, 0.72f, 0.65f), TextAlignmentOptions.Center, 2f);
        Place(Rect(hint.gameObject), BottomCenter, BottomCenter, new Vector2(0f, 30f), new Vector2(400f, 24f));

        PausaController controller = root.GetComponent<PausaController>();
        if (controller != null)
        {
            Set(controller, "panel", panel.gameObject);
            Set(controller, "botonReanudar", resume);
            Set(controller, "botonReiniciar", restart);
            Set(controller, "botonSeleccion", selection);
            Set(controller, "botonMenu", menu);
        }

        panel.gameObject.SetActive(false);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("LUCID UI: Pausa actualizada.");
    }

    private static Sprite panel2() => panel;

    // ------------------------------------------------------------------
    // HUD prefab
    // ------------------------------------------------------------------

    private static void BuildHudPrefab()
    {
        const string path = "Assets/UI/HUDPlataformas.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        if (root == null)
        {
            Debug.LogError("LUCID UI: no se pudo abrir " + path);
            return;
        }

        Canvas canvas = root.GetComponent<Canvas>();
        if (canvas != null)
            canvas.sortingOrder = 10;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        Transform existingBar = Find(root.transform, "BarraSuperior");
        if (existingBar != null)
            UnityEngine.Object.DestroyImmediate(existingBar.gameObject);

        Image bar = Img("BarraSuperior", root.transform, topBar, new Color(1f, 1f, 1f, 0.9f), false);
        RectTransform barRect = Rect(bar.gameObject);
        barRect.anchorMin = new Vector2(0f, 1f);
        barRect.anchorMax = new Vector2(1f, 1f);
        barRect.pivot = new Vector2(0.5f, 1f);
        barRect.anchoredPosition = Vector2.zero;
        barRect.sizeDelta = new Vector2(0f, 120f);
        bar.transform.SetAsFirstSibling();

        SetHudImage(root.transform, "Hp0", dot, Cyan, true);
        SetHudImage(root.transform, "Hp1", dot, Cyan, true);
        SetHudImage(root.transform, "Hp2", dot, Cyan, true);

        Image progress = FindComponent<Image>(root.transform, "Progress");
        if (progress != null)
        {
            progress.sprite = sliderTrack;
            progress.type = Image.Type.Sliced;
            progress.color = new Color(0.05f, 0.08f, 0.15f, 0.9f);
        }

        Image fill = FindComponent<Image>(root.transform, "Progress/Fill");
        if (fill != null)
        {
            fill.sprite = sliderFill;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.color = Color.white;
        }

        Image mark = FindComponent<Image>(root.transform, "Progress/CheckpointMark");
        if (mark != null)
        {
            mark.sprite = dot;
            mark.color = Bone;
        }

        SetText(root.transform, "TituloNivel", Pale, 28f);
        SetText(root.transform, "Hint", new Color(0.50f, 0.57f, 0.72f, 0.9f), 18f);

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("LUCID UI: HUD actualizado.");
    }

    private static void SetHudImage(Transform root, string name, Sprite sprite, Color color, bool circle)
    {
        Image image = FindComponent<Image>(root, name);
        if (image == null)
            return;

        image.sprite = sprite;
        image.color = color;
        image.type = Image.Type.Simple;
        RectTransform rt = Rect(image.gameObject);
        rt.sizeDelta = circle ? new Vector2(22f, 22f) : rt.sizeDelta;
    }

    private static void SetText(Transform root, string name, Color color, float size)
    {
        Text text = FindComponent<Text>(root, name);
        if (text == null)
            return;

        text.color = color;
        text.fontSize = Mathf.RoundToInt(size);
    }

    // ------------------------------------------------------------------
    // Shared UI helpers
    // ------------------------------------------------------------------

    private static readonly Vector2 Mid = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
    private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
    private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 TopStretch = new Vector2(0.5f, 1f);

    private static Scene Open(string path)
    {
        Scene active = SceneManager.GetActiveScene();
        if (active.IsValid() && active.isDirty)
            EditorSceneManager.SaveScene(active);

        return EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
    }

    private static void Save(Scene scene)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static Canvas SetupCanvas(Scene scene)
    {
        Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = go.GetComponent<Canvas>();
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        if (canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();

        return canvas;
    }

    private static void BuildBackground(Transform parent, float overlayAlpha)
    {
        Image bg = Img("Fondo", parent, background, Color.white, false);
        Stretch(Rect(bg.gameObject));
        AspectRatioFitter fitter = bg.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f / 9f;

        Image overlay = Img("Sombra", parent, null, new Color(0.02f, 0.03f, 0.06f, overlayAlpha), false);
        Stretch(Rect(overlay.gameObject));

        Image vig = Img("Vineta", parent, vignette, new Color(1f, 1f, 1f, 0.9f), false);
        Stretch(Rect(vig.gameObject));
    }

    private static GameObject New(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static RectTransform Rect(GameObject go) => go.GetComponent<RectTransform>();

    private static void Stretch(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    private static Image Img(string name, Transform parent, Sprite sprite, Color color, bool sliced, bool preserve = false)
    {
        GameObject go = New(name, parent);
        Image image = go.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        image.preserveAspect = preserve;
        image.raycastTarget = false;
        return image;
    }

    private static TextMeshProUGUI Txt(
        string name, Transform parent, string content, float size,
        Color color, TextAlignmentOptions align, float tracking = 0f)
    {
        GameObject go = New(name, parent);
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = align;
        text.characterSpacing = tracking;
        text.raycastTarget = false;
        return text;
    }

    private static Button Btn(
        string name, Transform parent, string label, Sprite icon,
        Vector2 size, UnityAction action, bool ghost = false, float fontSize = 27f,
        TextAlignmentOptions align = TextAlignmentOptions.Left)
    {
        GameObject go = New(name, parent);
        Place(Rect(go), Mid, Mid, Vector2.zero, size);

        Image image = go.AddComponent<Image>();
        image.sprite = ghost ? buttonGhost : buttonNormal;
        image.type = Image.Type.Sliced;
        image.raycastTarget = true;

        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;

        if (action != null)
            UnityEventTools.AddPersistentListener(button.onClick, action);

        Image halo = Img("Halo", go.transform, glow, new Color(Cyan.r, Cyan.g, Cyan.b, 0f), false);
        Stretch(Rect(halo.gameObject), -4f, -4f, -4f, -4f);

        float textLeft = 24f;
        if (icon != null)
        {
            Image iconImage = Img("Icono", go.transform, icon, new Color(0.78f, 0.84f, 0.96f), false, true);
            Place(Rect(iconImage.gameObject), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(28f, 0f), new Vector2(28f, 28f));
            textLeft = 72f;
        }

        TextMeshProUGUI text = Txt("Label", go.transform, label, fontSize,
            new Color(0.86f, 0.90f, 1f, 1f), align, 1f);
        Stretch(Rect(text.gameObject), textLeft, 0f, 24f, 0f);

        UIButtonFeedback feedback = go.AddComponent<UIButtonFeedback>();
        Set(feedback, "target", image);
        Set(feedback, "normalSprite", ghost ? buttonGhost : buttonNormal);
        Set(feedback, "hoverSprite", buttonHover);
        Set(feedback, "pressedSprite", buttonPressed);
        Set(feedback, "disabledSprite", buttonDisabled);
        Set(feedback, "glow", halo);
        Set(feedback, "hoverScale", 1.025f);
        Set(feedback, "pressScale", 0.985f);
        Set(feedback, "glowAlpha", 0.22f);

        return button;
    }

    private static void Clear(Transform parent, params string[] keep)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            bool protectedChild = false;
            foreach (string name in keep)
            {
                if (child.name == name)
                {
                    protectedChild = true;
                    break;
                }
            }

            if (!protectedChild)
                UnityEngine.Object.DestroyImmediate(child.gameObject);
        }
    }

    private static Transform Find(Transform root, string name)
    {
        if (root.name == name)
            return root;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = Find(root.GetChild(i), name);
            if (found != null)
                return found;
        }

        return null;
    }

    private static T FindComponent<T>(Transform root, string path) where T : Component
    {
        Transform target = root;
        string[] parts = path.Split('/');
        foreach (string part in parts)
        {
            target = target.Find(part);
            if (target == null)
                return null;
        }

        return target.GetComponent<T>();
    }

    private static void SetFirstSelected(Button button)
    {
        if (button == null)
            return;

        EventSystem system = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
        if (system == null)
            return;

        Set(system, "m_FirstSelected", button.gameObject);
    }

    private static void Set(UnityEngine.Object target, string field, object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogWarning("LUCID UI: campo '" + field + "' no encontrado en " + target.GetType().Name);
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
                Debug.LogWarning("LUCID UI: tipo no soportado para '" + field + "': " + value.GetType());
                return;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
