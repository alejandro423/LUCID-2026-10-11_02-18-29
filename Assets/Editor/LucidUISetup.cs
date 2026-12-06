#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class LucidUISetup
{
    [MenuItem("LUCID/2. Limpiar escenas de inicio", priority = 30)]
    public static void LimpiarEscenas()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Limpiar("Assets/Scenes/Menu.unity");
        Limpiar("Assets/Scenes/SeleccionNivel.unity");
        LucidAssets.ConfigurarBuildSettings();

        Debug.Log("LUCID: escenas de inicio limpias. El menú y la selección se construyen solos al dar Play.");
    }

    [MenuItem("LUCID/2b. Limpiar Ajustes, Game Over y Pausa", priority = 31)]
    public static void LimpiarPantallas()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        LimpiarAjustes();
        LimpiarGameOver();
        LimpiarPausa();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("LUCID: Ajustes, Game Over y Pausa limpios. Las tres pantallas se construyen solas al dar Play.");
    }

    private static void LimpiarAjustes()
    {
        UnityEngine.SceneManagement.Scene escena = EditorSceneManager.OpenScene("Assets/Scenes/Ajustes.unity");
        Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();

        if (canvas != null)
        {
            for (int i = canvas.transform.childCount - 1; i >= 0; i--)
                UnityEngine.Object.DestroyImmediate(canvas.transform.GetChild(i).gameObject);
        }

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
    }

    private static void LimpiarGameOver()
    {
        UnityEngine.SceneManagement.Scene escena = EditorSceneManager.OpenScene("Assets/Scenes/GameOver.unity");
        Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();

        if (canvas != null)
        {
            for (int i = canvas.transform.childCount - 1; i >= 0; i--)
            {
                Transform hijo = canvas.transform.GetChild(i);

                if (hijo.GetComponent<GameOverController>() != null)
                    continue;

                UnityEngine.Object.DestroyImmediate(hijo.gameObject);
            }
        }

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
    }

    private static void LimpiarPausa()
    {
        const string ruta = "Assets/UI/Pausa.prefab";
        GameObject raiz = PrefabUtility.LoadPrefabContents(ruta);

        Transform panel = raiz.transform.Find("Panel");

        if (panel != null)
            UnityEngine.Object.DestroyImmediate(panel.gameObject);

        PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
        PrefabUtility.UnloadPrefabContents(raiz);
    }

    private static void Limpiar(string ruta)
    {
        UnityEngine.SceneManagement.Scene escena = EditorSceneManager.OpenScene(ruta);

        Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();

        if (canvas != null)
        {
            for (int i = canvas.transform.childCount - 1; i >= 0; i--)
                UnityEngine.Object.DestroyImmediate(canvas.transform.GetChild(i).gameObject);

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            if (canvas.GetComponent<GraphicRaycaster>() == null)
                canvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule)
            );

            Undo.RegisterCreatedObjectUndo(eventSystem, "Crear EventSystem");
        }

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
    }
}
#endif
