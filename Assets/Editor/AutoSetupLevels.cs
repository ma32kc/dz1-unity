using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AutoSetupLevels
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string Level1Path = "Assets/Scenes/Level1.unity";
    private const string Level2Path = "Assets/Scenes/Level2.unity";
    private const string GeneratedMaterialsFolder = "Assets/Generated/Materials";

    private static Material _groundMaterial;
    private static Material _wallMaterial;
    private static Material _platformMaterial;
    private static Material _playerMaterial;
    private static Material _exitMaterial;
    private static Material _coinMaterial;
    private static Material _hazardMaterial;

    [MenuItem("Tools/Auto Setup Levels (3D)")]
    public static void BuildLevels()
    {
        EnsureFolder(ScenesFolder);
        EnsureFolder("Assets/Generated");
        EnsureFolder(GeneratedMaterialsFolder);
        EnsureTagExists("Player");
        EnsureMaterials();

        BuildLevel(Level1Path, "Level2", 1);
        BuildLevel(Level2Path, "Menu", 2);
    }

    private static void BuildLevel(string scenePath, string nextSceneName, int levelIndex)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateLight();
        CreateEventSystem();
        CreateGameSession();
        CreateUIHud();

        CreateGround();
        CreateBoundaries();

        CreatePlatforms(levelIndex);

        CreatePlayer(new Vector3(0f, 1.1f, -8f));
        CreateExit(new Vector3(0f, 1.1f, 16f), nextSceneName);

        CreateCoins(levelIndex);
        CreateHazards(levelIndex);

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    private static void CreateLight()
    {
        var lightObject = new GameObject("Directional Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.color = new Color(1f, 0.97f, 0.9f, 1f);
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static void CreateEventSystem()
    {
        var eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        eventSystemObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        eventSystemObject.AddComponent<StandaloneInputModule>();
#endif
    }

    private static void CreateGameSession()
    {
        var sessionObject = new GameObject("GameSession");
        sessionObject.AddComponent<GameSession>();
    }

    private static void CreateUIHud()
    {
        var canvasObject = new GameObject("Canvas");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        var hud = canvasObject.AddComponent<UIHud>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var leftPanel = CreatePanel(canvasObject.transform, "HudLeft", new Vector2(0.0f, 0.0f));
        var leftRect = leftPanel.GetComponent<RectTransform>();
        leftRect.anchorMin = new Vector2(0f, 1f);
        leftRect.anchorMax = new Vector2(0f, 1f);
        leftRect.pivot = new Vector2(0f, 1f);
        leftRect.anchoredPosition = new Vector2(16f, -16f);
        leftRect.sizeDelta = new Vector2(360f, 80f);
        leftPanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
        leftPanel.SetActive(true);

        var rightPanel = CreatePanel(canvasObject.transform, "HudRight", new Vector2(0.0f, 0.0f));
        var rightRect = rightPanel.GetComponent<RectTransform>();
        rightRect.anchorMin = new Vector2(1f, 1f);
        rightRect.anchorMax = new Vector2(1f, 1f);
        rightRect.pivot = new Vector2(1f, 1f);
        rightRect.anchoredPosition = new Vector2(-16f, -16f);
        rightRect.sizeDelta = new Vector2(300f, 110f);
        rightPanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
        rightPanel.SetActive(true);

        var rightLayout = rightPanel.AddComponent<VerticalLayoutGroup>();
        rightLayout.childAlignment = TextAnchor.UpperRight;
        rightLayout.childControlWidth = true;
        rightLayout.childControlHeight = true;
        rightLayout.childForceExpandWidth = true;
        rightLayout.childForceExpandHeight = false;
        rightLayout.spacing = 6f;
        rightLayout.padding = new RectOffset(12, 12, 12, 12);

        var healthSlider = CreateSlider(leftPanel.transform, "HealthSlider", new Vector2(300, 18), new Vector2(160, -22));
        var healthRect = healthSlider.GetComponent<RectTransform>();
        healthRect.anchorMin = new Vector2(0f, 1f);
        healthRect.anchorMax = new Vector2(0f, 1f);
        healthRect.pivot = new Vector2(0f, 1f);
        healthRect.anchoredPosition = new Vector2(16f, -16f);
        hud.healthSlider = healthSlider;

        var healthText = CreateText(leftPanel.transform, "HealthText", "Здоровье: 100/100", font, new Vector2(260, 20), new Vector2(16, -46));
        var healthTextRect = healthText.GetComponent<RectTransform>();
        healthTextRect.anchorMin = new Vector2(0.5f, 0.5f);
        healthTextRect.anchorMax = new Vector2(0.5f, 0.5f);
        healthTextRect.pivot = new Vector2(0.5f, 0.5f);
        healthTextRect.anchoredPosition = new Vector2(0f, -22f);
        healthText.alignment = TextAnchor.MiddleCenter;
        hud.healthText = healthText;

        var coinsText = CreateText(rightPanel.transform, "CoinsText", "Монеты: 0", font, new Vector2(0, 24), Vector2.zero);
        var coinsRect = coinsText.GetComponent<RectTransform>();
        coinsRect.anchorMin = new Vector2(0f, 1f);
        coinsRect.anchorMax = new Vector2(1f, 1f);
        coinsRect.pivot = new Vector2(0.5f, 1f);
        coinsRect.sizeDelta = new Vector2(0f, 24f);
        coinsText.alignment = TextAnchor.MiddleRight;
        hud.coinsText = coinsText;

        var healButton = CreateButton(rightPanel.transform, "HealButton", "ЛЕЧЕНИЕ (-10)", font, new Vector2(0, 36), Vector2.zero);
        var healRect = healButton.GetComponent<RectTransform>();
        healRect.anchorMin = new Vector2(0f, 1f);
        healRect.anchorMax = new Vector2(1f, 1f);
        healRect.pivot = new Vector2(0.5f, 1f);
        healRect.sizeDelta = new Vector2(0f, 36f);
        var healLayout = healButton.gameObject.AddComponent<LayoutElement>();
        healLayout.preferredHeight = 36f;
        healLayout.minHeight = 36f;
        hud.healButton = healButton;

        var gameOverPanel = CreatePanel(canvasObject.transform, "GameOverPanel", new Vector2(0.8f, 0.3f));
        hud.gameOverPanel = gameOverPanel;

        var gameOverText = CreateText(gameOverPanel.transform, "GameOverText", "Game Over", font, new Vector2(400, 80), new Vector2(0, 0));
        gameOverText.alignment = TextAnchor.MiddleCenter;
        gameOverText.fontSize = 48;
        gameOverText.color = new Color(1f, 0.3f, 0.3f, 1f);
        hud.gameOverText = gameOverText;
    }

    private static void CreateGround()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(4f, 1f, 6f);
        ground.GetComponent<Renderer>().sharedMaterial = _groundMaterial;
    }

    private static void CreateBoundaries()
    {
        CreateWall(new Vector3(-10f, 1f, 0f), new Vector3(1f, 3f, 40f));
        CreateWall(new Vector3(10f, 1f, 0f), new Vector3(1f, 3f, 40f));
        CreateWall(new Vector3(0f, 1f, -22f), new Vector3(20f, 3f, 1f));
        CreateWall(new Vector3(0f, 1f, 22f), new Vector3(20f, 3f, 1f));
    }

    private static void CreateWall(Vector3 position, Vector3 scale)
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = _wallMaterial;
    }

    private static void CreatePlatforms(int levelIndex)
    {
        var platforms = levelIndex == 1
            ? new[]
            {
                new Vector3(0f, 2f, -2f),
                new Vector3(-4f, 3f, 4f),
                new Vector3(4f, 4f, 8f)
            }
            : new[]
            {
                new Vector3(0f, 2f, -4f),
                new Vector3(5f, 3.5f, 4f),
                new Vector3(-5f, 5f, 10f),
                new Vector3(0f, 6.5f, 14f)
            };

        foreach (var pos in platforms)
        {
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = "Platform";
            platform.transform.position = pos;
            platform.transform.localScale = new Vector3(5f, 1f, 5f);
            platform.GetComponent<Renderer>().sharedMaterial = _platformMaterial;
        }
    }

    private static void CreatePlayer(Vector3 position)
    {
        var player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = position;

        var controller = player.AddComponent<CharacterController>();
        controller.center = new Vector3(0f, 1.0f, 0f);
        controller.height = 2.0f;
        controller.radius = 0.4f;
        controller.skinWidth = 0.08f;
        controller.stepOffset = 0.35f;
        controller.slopeLimit = 50f;

        var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "Visual";
        visual.transform.SetParent(player.transform, false);
        visual.transform.localPosition = new Vector3(0f, 1.0f, 0f);
        visual.GetComponent<Renderer>().sharedMaterial = _playerMaterial;
        var visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null)
        {
            Object.DestroyImmediate(visualCollider);
        }

        var existingCamera = GameObject.FindWithTag("MainCamera");
        if (existingCamera != null)
        {
            Object.DestroyImmediate(existingCamera);
        }

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cameraObject.transform.localRotation = Quaternion.identity;
        camera.clearFlags = CameraClearFlags.Skybox;

        player.AddComponent<PlayerController3D>();
        player.AddComponent<PlayerHealth>();
    }

    private static void CreateExit(Vector3 position, string nextSceneName)
    {
        var exit = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        exit.name = "LevelExit";
        exit.transform.position = position;
        exit.transform.localScale = new Vector3(1.5f, 0.2f, 1.5f);
        exit.GetComponent<Renderer>().sharedMaterial = _exitMaterial;

        var collider = exit.GetComponent<Collider>();
        collider.isTrigger = true;

        var levelExit = exit.AddComponent<LevelExit3D>();
        levelExit.nextSceneName = nextSceneName;
    }

    private static void CreateCoins(int levelIndex)
    {
        var coins = levelIndex == 1
            ? new[]
            {
                new Vector3(-4f, 4.5f, 4f),
                new Vector3(0f, 3.2f, -2f),
                new Vector3(4f, 5.5f, 8f),
                new Vector3(0f, 1.5f, 6f),
                new Vector3(-2f, 1.5f, -6f)
            }
            : new[]
            {
                new Vector3(0f, 1.5f, -6f),
                new Vector3(5f, 4.8f, 4f),
                new Vector3(-5f, 6.2f, 10f),
                new Vector3(0f, 7.6f, 14f),
                new Vector3(2f, 1.5f, 12f),
                new Vector3(-2f, 1.5f, 16f)
            };

        foreach (var pos in coins)
        {
            var coin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            coin.name = "Coin";
            coin.transform.position = pos;
            coin.transform.localScale = Vector3.one * 0.6f;
            coin.GetComponent<Renderer>().sharedMaterial = _coinMaterial;
            var collider = coin.GetComponent<Collider>();
            collider.isTrigger = false;
            coin.AddComponent<Coin3D>();
        }
    }

    private static void CreateHazards(int levelIndex)
    {
        var hazards = levelIndex == 1
            ? new[]
            {
                new Vector3(-3f, 0.5f, 2f),
                new Vector3(3f, 0.5f, 0f),
                new Vector3(0f, 0.5f, -6f)
            }
            : new[]
            {
                new Vector3(-4f, 0.5f, -2f),
                new Vector3(4f, 0.5f, 2f),
                new Vector3(0f, 0.5f, 6f),
                new Vector3(0f, 0.5f, 10f)
            };

        foreach (var pos in hazards)
        {
            var hazard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hazard.name = "Hazard";
            hazard.transform.position = pos;
            hazard.transform.localScale = new Vector3(1.5f, 1f, 1.5f);
            hazard.GetComponent<Renderer>().sharedMaterial = _hazardMaterial;
            var collider = hazard.GetComponent<Collider>();
            collider.isTrigger = false;
            hazard.AddComponent<Hazard3D>();
        }
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 size, Vector2 anchoredPos)
    {
        var sliderObject = new GameObject(name);
        sliderObject.transform.SetParent(parent, false);
        var rect = sliderObject.AddComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPos;

        var slider = sliderObject.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.value = 100f;

        var background = new GameObject("Background");
        background.transform.SetParent(sliderObject.transform, false);
        var bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        var bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        var fillArea = new GameObject("FillArea");
        fillArea.transform.SetParent(sliderObject.transform, false);
        var fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRect.offsetMin = new Vector2(5f, 0f);
        fillAreaRect.offsetMax = new Vector2(-5f, 0f);

        var fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        var fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.1f, 0.8f, 0.2f, 1f);
        var fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        slider.targetGraphic = bgImage;
        slider.fillRect = fillRect;
        slider.handleRect = null;

        return slider;
    }

    private static Text CreateText(Transform parent, string name, string text, Font font, Vector2 size, Vector2 anchoredPos)
    {
        var textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        var rect = textObject.AddComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPos;

        var uiText = textObject.AddComponent<Text>();
        uiText.text = text;
        uiText.font = font;
        uiText.color = Color.white;
        uiText.fontSize = 18;
        uiText.alignment = TextAnchor.MiddleLeft;

        return uiText;
    }

    private static Button CreateButton(Transform parent, string name, string label, Font font, Vector2 size, Vector2 anchoredPos)
    {
        var buttonObject = new GameObject(name);
        buttonObject.transform.SetParent(parent, false);
        var rect = buttonObject.AddComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPos;

        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.9f, 0.2f, 0.2f, 1f);

        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;

        var textObject = new GameObject("Text");
        textObject.transform.SetParent(buttonObject.transform, false);
        var textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var text = textObject.AddComponent<Text>();
        text.text = label;
        text.font = font;
        text.color = Color.white;
        text.fontSize = 16;
        text.alignment = TextAnchor.MiddleCenter;

        return button;
    }

    private static GameObject CreatePanel(Transform parent, string name, Vector2 sizePercent)
    {
        var panelObject = new GameObject(name);
        panelObject.transform.SetParent(parent, false);
        var rect = panelObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f - sizePercent.x / 2f, 0.5f - sizePercent.y / 2f);
        rect.anchorMax = new Vector2(0.5f + sizePercent.x / 2f, 0.5f + sizePercent.y / 2f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = panelObject.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.6f);

        panelObject.SetActive(false);
        return panelObject;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        var parent = System.IO.Path.GetDirectoryName(path);
        var folder = System.IO.Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, folder);
    }

    private static void EnsureTagExists(string tag)
    {
        var tagsManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tagsProperty = tagsManager.FindProperty("tags");

        for (var i = 0; i < tagsProperty.arraySize; i++)
        {
            if (tagsProperty.GetArrayElementAtIndex(i).stringValue == tag)
            {
                return;
            }
        }

        tagsProperty.InsertArrayElementAtIndex(tagsProperty.arraySize);
        tagsProperty.GetArrayElementAtIndex(tagsProperty.arraySize - 1).stringValue = tag;
        tagsManager.ApplyModifiedProperties();
    }

    private static void EnsureMaterials()
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        }

        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        if (shader == null)
        {
            shader = Shader.Find("Unlit/Color");
        }

        _groundMaterial = EnsureMaterialAsset("Ground", shader, new Color(0.36f, 0.34f, 0.3f, 1f));
        _wallMaterial = EnsureMaterialAsset("Wall", shader, new Color(0.22f, 0.2f, 0.18f, 1f));
        _platformMaterial = EnsureMaterialAsset("Platform", shader, new Color(0.42f, 0.4f, 0.35f, 1f));
        _playerMaterial = EnsureMaterialAsset("Player", shader, new Color(0.15f, 0.78f, 0.32f, 1f));
        _exitMaterial = EnsureMaterialAsset("Exit", shader, new Color(0.2f, 0.55f, 0.85f, 1f));
        _coinMaterial = EnsureMaterialAsset("Coin", shader, new Color(0.95f, 0.8f, 0.2f, 1f));
        _hazardMaterial = EnsureMaterialAsset("Hazard", shader, new Color(0.85f, 0.22f, 0.2f, 1f));
    }

    private static Material EnsureMaterialAsset(string name, Shader shader, Color color)
    {
        var path = $"{GeneratedMaterialsFolder}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }

        ApplyColor(mat, color);
        mat.enableInstancing = true;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static void ApplyColor(Material mat, Color color)
    {
        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", color);
        }
        else if (mat.HasProperty("_Color"))
        {
            mat.SetColor("_Color", color);
        }
        else
        {
            mat.color = color;
        }
    }
}
