using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Lab1SceneSetup
{
    private const string MainMenuScene = "Assets/Scenes/MainMenu.unity";
    private const string GameplayScene = "Assets/Scenes/Gameplay.unity";
    private const string EndGameScene = "Assets/Scenes/EndGame.unity";

    public static void Run()
    {
        SetupMainMenu();
        SetupGameplay();
        SetupEndGame();
        ConfigureBuildSettings();
        ConfigureFullHdPlayerSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("Lab 1 scene setup completed.");
    }

    private static void SetupMainMenu()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = CreateCamera("Main Camera", new Color(0.02f, 0.04f, 0.11f, 1f));
        camera.orthographic = true;
        camera.orthographicSize = 5f;

        Canvas canvas = CreateCanvas("Canvas");
        CreateEventSystem();

        Image background = CreatePanel(canvas.transform, "Background", Color.white);
        StretchToParent(background.rectTransform);
        background.raycastTarget = false;
        Sprite backgroundSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/2D Space Kit/Backgrounds/1.png");
        if (backgroundSprite != null)
        {
            background.sprite = backgroundSprite;
            background.type = Image.Type.Simple;
            background.color = new Color(0.62f, 0.68f, 0.78f, 1f);
        }
        else
        {
            background.color = new Color(0.02f, 0.04f, 0.11f, 1f);
        }

        Image overlay = CreatePanel(canvas.transform, "Dark Overlay", new Color(0f, 0f, 0f, 0.58f));
        StretchToParent(overlay.rectTransform);
        overlay.raycastTarget = false;

        MainMenuManager manager = new GameObject("MainMenuManager").AddComponent<MainMenuManager>();
        FindOrCreateComponent<SceneTransitionManager>("SceneTransitionManager");

        TextMeshProUGUI title = CreateText(canvas.transform, "Title", "SPACE EXPLORER", 60, FontStyles.Bold, TextAlignmentOptions.Center);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 230), new Vector2(930, 92));
        title.color = Color.white;

        TextMeshProUGUI subtitle = CreateText(canvas.transform, "Subtitle", "Avoid asteroids, collect stars, and survive as long as you can.", 24, FontStyles.Normal, TextAlignmentOptions.Center);
        SetRect(subtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 178), new Vector2(900, 48));
        subtitle.color = new Color(0.96f, 0.99f, 1f, 1f);

        Button playButton = CreateButton(canvas.transform, "Play Button", "Play", new Vector2(0, 70), new Vector2(270, 58));
        Button instructionsButton = CreateButton(canvas.transform, "Instructions Button", "Instructions", new Vector2(0, 0), new Vector2(270, 58));
        Button quitButton = CreateButton(canvas.transform, "Quit Button", "Quit", new Vector2(0, -70), new Vector2(270, 58));

        Image instructionsPanel = CreatePanel(canvas.transform, "Instructions Panel", new Color(0.02f, 0.05f, 0.12f, 0.94f));
        SetRect(instructionsPanel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 430));
        manager.instructionsPanel = instructionsPanel.gameObject;

        TextMeshProUGUI instructionsTitle = CreateText(instructionsPanel.transform, "Instructions Title", "HOW TO PLAY", 34, FontStyles.Bold, TextAlignmentOptions.Center);
        SetRect(instructionsTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -58), new Vector2(680, 58));
        instructionsTitle.color = Color.white;
        AddTextShadow(instructionsTitle, new Vector2(2f, -2f), 0.75f);

        TextMeshProUGUI instructionsBody = CreateText(
            instructionsPanel.transform,
            "Instructions Text",
            "Arrow keys or WASD: move the spaceship\nSpace: shoot lasers\nCollect stars: +10 points\nHit an asteroid: -10 points and game over\nUse lasers to destroy asteroids before they reach you.",
            22,
            FontStyles.Normal,
            TextAlignmentOptions.Left);
        SetRect(instructionsBody.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(620, 230));
        instructionsBody.color = Color.white;
        AddTextShadow(instructionsBody, new Vector2(1.5f, -1.5f), 0.55f);

        Button closeButton = CreateButton(instructionsPanel.transform, "Close Button", "Close", new Vector2(0, -170), new Vector2(220, 52));

        ClearAndAdd(playButton, manager.PlayGame);
        ClearAndAdd(instructionsButton, manager.ShowInstructions);
        ClearAndAdd(quitButton, manager.QuitGame);
        ClearAndAdd(closeButton, manager.HideInstructions);

        instructionsPanel.gameObject.SetActive(false);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), MainMenuScene);
    }

    private static void SetupGameplay()
    {
        EditorSceneManager.OpenScene(GameplayScene, OpenSceneMode.Single);

        Canvas canvas = EnsureCanvas("GameplayCanvas");
        TextMeshProUGUI scoreText = FindObjectByName<TextMeshProUGUI>("ScoreText");
        if (scoreText == null)
        {
            scoreText = CreateText(canvas.transform, "ScoreText", "Score: 0", 30, FontStyles.Bold, TextAlignmentOptions.Left);
        }

        scoreText.color = Color.white;
        scoreText.fontSize = 40;
        SetRect(scoreText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(230, -58), new Vector2(420, 76));

        GameManager gameManager = FindOrCreateComponent<GameManager>("GameManager");
        gameManager.scoreText = scoreText;
        FindOrCreateComponent<SceneTransitionManager>("SceneTransitionManager");
        FindOrCreateComponent<SoundManager>("SoundManager");

        EditorUtility.SetDirty(gameManager);
        EditorUtility.SetDirty(scoreText);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
    }

    private static void SetupEndGame()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = CreateCamera("Main Camera", new Color(0.02f, 0.04f, 0.11f, 1f));
        camera.orthographic = true;
        camera.orthographicSize = 5f;

        Canvas canvas = CreateCanvas("Canvas");
        CreateEventSystem();

        Image background = CreatePanel(canvas.transform, "Background", Color.white);
        StretchToParent(background.rectTransform);
        background.raycastTarget = false;
        Sprite backgroundSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/2D Space Kit/Backgrounds/2.png");
        if (backgroundSprite != null)
        {
            background.sprite = backgroundSprite;
            background.type = Image.Type.Simple;
            background.color = new Color(0.6f, 0.65f, 0.75f, 1f);
        }
        else
        {
            background.color = new Color(0.02f, 0.04f, 0.11f, 1f);
        }

        Image overlay = CreatePanel(canvas.transform, "Dark Overlay", new Color(0f, 0f, 0f, 0.66f));
        StretchToParent(overlay.rectTransform);
        overlay.raycastTarget = false;

        EndGameManager manager = new GameObject("EndGameManager").AddComponent<EndGameManager>();
        FindOrCreateComponent<SceneTransitionManager>("SceneTransitionManager");
        FindOrCreateComponent<SoundManager>("SoundManager");

        TextMeshProUGUI title = CreateText(canvas.transform, "GameOverTitle", "GAME OVER", 62, FontStyles.Bold, TextAlignmentOptions.Center);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 205), new Vector2(720, 86));
        title.color = Color.white;

        TextMeshProUGUI finalScoreText = CreateText(canvas.transform, "FinalScoreText", "Your Score: 0", 40, FontStyles.Bold, TextAlignmentOptions.Center);
        SetRect(finalScoreText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 128), new Vector2(520, 64));
        finalScoreText.color = new Color(0.8f, 1f, 1f, 1f);
        manager.finalScoreText = finalScoreText;

        Button playAgainButton = CreateButton(canvas.transform, "Play Again", "Play Again", new Vector2(0, 35), new Vector2(270, 58));
        Button homeButton = CreateButton(canvas.transform, "Home", "Home", new Vector2(0, -35), new Vector2(270, 58));
        Button quitButton = CreateButton(canvas.transform, "Quit", "Quit", new Vector2(0, -105), new Vector2(270, 58));

        ClearAndAdd(playAgainButton, manager.PlayAgain);
        ClearAndAdd(homeButton, manager.GoToHome);
        ClearAndAdd(quitButton, manager.QuitGame);

        EditorUtility.SetDirty(manager);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), EndGameScene);
    }

    private static void ConfigureBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuScene, true),
            new EditorBuildSettingsScene(GameplayScene, true),
            new EditorBuildSettingsScene(EndGameScene, true)
        };
    }

    private static void ConfigureFullHdPlayerSettings()
    {
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = false;
    }

    private static Camera CreateCamera(string name, Color backgroundColor)
    {
        GameObject cameraObject = new GameObject(name);
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = backgroundColor;
        camera.orthographic = true;

        cameraObject.AddComponent<AudioListener>();
        return camera;
    }

    private static Canvas CreateCanvas(string name)
    {
        GameObject canvasObject = new GameObject(name);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        ConfigureCanvas(canvas);
        return canvas;
    }

    private static Canvas EnsureCanvas(string name)
    {
        GameObject canvasObject = GameObject.Find(name);
        if (canvasObject != null && canvasObject.TryGetComponent(out Canvas existingCanvas))
        {
            ConfigureCanvas(existingCanvas);
            return existingCanvas;
        }

        return CreateCanvas(name);
    }

    private static void ConfigureCanvas(Canvas canvas)
    {
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        }

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1366f, 768f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        if (canvas.GetComponent<GraphicRaycaster>() == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        }
    }

    private static void CreateEventSystem()
    {
        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();
    }

    private static Image CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panelObject = new GameObject(name);
        panelObject.transform.SetParent(parent, false);
        Image image = panelObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size, FontStyles fontStyle, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI textComponent = textObject.AddComponent<TextMeshProUGUI>();
        textComponent.text = text;
        textComponent.fontSize = size;
        textComponent.fontStyle = fontStyle;
        textComponent.alignment = alignment;
        textComponent.textWrappingMode = TextWrappingModes.Normal;
        textComponent.color = Color.white;
        return textComponent;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject buttonObject = new GameObject(name);
        buttonObject.transform.SetParent(parent, false);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.02f, 0.46f, 0.68f, 0.98f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetRect(buttonRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPosition, size);

        TextMeshProUGUI labelText = CreateText(buttonObject.transform, "Text (TMP)", label, 24, FontStyles.Bold, TextAlignmentOptions.Center);
        labelText.color = Color.white;
        StretchToParent(labelText.rectTransform);

        return button;
    }

    private static void SetRect(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size)
    {
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = size;
    }

    private static void StretchToParent(RectTransform rectTransform)
    {
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    private static void AddTextShadow(TextMeshProUGUI text, Vector2 distance, float alpha)
    {
        Shadow shadow = text.gameObject.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = text.gameObject.AddComponent<Shadow>();
        }

        shadow.effectColor = new Color(0f, 0f, 0f, alpha);
        shadow.effectDistance = distance;
        shadow.useGraphicAlpha = true;
    }

    private static T FindObjectByName<T>(string name) where T : Component
    {
        GameObject found = GameObject.Find(name);
        return found != null ? found.GetComponent<T>() : null;
    }

    private static T FindOrCreateComponent<T>(string objectName) where T : Component
    {
        GameObject gameObject = GameObject.Find(objectName);
        if (gameObject == null)
        {
            gameObject = new GameObject(objectName);
        }

        T component = gameObject.GetComponent<T>();
        return component != null ? component : gameObject.AddComponent<T>();
    }

    private static Button FindButton(string objectName)
    {
        GameObject gameObject = GameObject.Find(objectName);
        return gameObject != null ? gameObject.GetComponent<Button>() : null;
    }

    private static void ClearAndAdd(Button button, UnityEngine.Events.UnityAction action)
    {
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            UnityEventTools.RemovePersistentListener(button.onClick, i);
        }

        UnityEventTools.AddPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }
}
