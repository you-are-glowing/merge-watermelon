using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MergeWatermelonBuilder
{
    private const string FruitConfigPath = "Assets/ScriptableObjects/Fruit/FruitConfig.asset";
    private const string FruitPrefabPath = "Assets/Prefabs/Fruits/Fruit.prefab";
    private const string FruitPhysicsPath = "Assets/Materials/FruitPhysics.physicsMaterial2D";
    private const string MergeEffectPrefabPath = "Assets/Prefabs/Effects/MergePopEffect.prefab";
    private const string MainScenePath = "Assets/Scenes/MainScene.unity";
    private const string SquareSpritePath = "Assets/Art/UI/square_soft.png";
    private const string BackgroundPath = "Assets/Art/Backgrounds/bg_game_beautified.png";
    private const float WallX = 2.42f;
    private const float WallCenterY = -0.7f;
    private const float WallHeight = 6.45f;
    private const float WallThickness = 0.22f;
    private const float BottomY = -3.98f;
    private const float BottomWidth = 5.05f;
    private const float DangerLineY = 2.32f;

    private static readonly string[] FruitNames =
    {
        "cherry",
        "strawberry",
        "grape",
        "orange",
        "lemon",
        "kiwi",
        "peach",
        "apple",
        "pineapple",
        "melon",
        "watermelon"
    };

    private static readonly string[] FruitDisplayNames =
    {
        "Cherry",
        "Strawberry",
        "Grape",
        "Orange",
        "Lemon",
        "Kiwi",
        "Peach",
        "Apple",
        "Pineapple",
        "Melon",
        "Watermelon"
    };

    private static readonly float[] FruitRadii =
    {
        0.28f, 0.34f, 0.42f, 0.52f, 0.62f, 0.74f, 0.88f, 1.04f, 1.22f, 1.42f, 1.66f
    };

    private static readonly int[] FruitScores =
    {
        1, 3, 6, 10, 15, 21, 28, 36, 45, 55, 66
    };

    private static readonly float[] FruitColliderRadiusScales =
    {
        0.74f, 0.82f, 0.84f, 0.9f, 0.91f, 0.94f, 0.84f, 0.88f, 0.78f, 0.88f, 0.89f
    };

    private static readonly Vector2[] FruitColliderOffsetRatios =
    {
        new Vector2(0f, -0.16f),
        new Vector2(0f, -0.08f),
        new Vector2(0f, -0.05f),
        new Vector2(0f, -0.03f),
        new Vector2(0f, -0.02f),
        Vector2.zero,
        new Vector2(0f, -0.06f),
        new Vector2(0f, -0.05f),
        new Vector2(0f, -0.12f),
        new Vector2(0f, -0.04f),
        new Vector2(0f, -0.04f)
    };

    [MenuItem("Tools/Merge Watermelon/Build Playable Prototype")]
    public static void BuildPlayablePrototype()
    {
        EnsureFolders();
        EnsureUtilityTextures();
        ConfigureSpriteImports();

        PhysicsMaterial2D fruitPhysics = EnsureFruitPhysics();
        Fruit fruitPrefab = EnsureFruitPrefab(fruitPhysics);
        FruitConfig fruitConfig = EnsureFruitConfig(fruitPrefab);
        GameObject mergeEffectPrefab = EnsureMergeEffectPrefab();
        BuildMainScene(fruitConfig, mergeEffectPrefab);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Merge Watermelon", "Playable prototype generated.\nOpen Assets/Scenes/MainScene.unity and press Play.", "OK");
    }

    [MenuItem("Tools/Merge Watermelon/Configure Fruit Sprites Only")]
    public static void ConfigureFruitSpritesOnly()
    {
        ConfigureSpriteImports();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void EnsureFolders()
    {
        string[] folders =
        {
            "Assets/Art/Fruits",
            "Assets/Art/Backgrounds",
            "Assets/Art/UI",
            "Assets/Art/Effects",
            "Assets/Audio/SFX",
            "Assets/Audio/Music",
            "Assets/Materials",
            "Assets/Prefabs/Fruits",
            "Assets/Prefabs/Board",
            "Assets/Prefabs/Effects",
            "Assets/Prefabs/UI",
            "Assets/Scenes",
            "Assets/ScriptableObjects/Fruit"
        };

        for (int i = 0; i < folders.Length; i++)
        {
            Directory.CreateDirectory(folders[i]);
        }
    }

    private static void EnsureUtilityTextures()
    {
        if (!File.Exists(SquareSpritePath))
        {
            Texture2D square = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            Color color = new Color(1f, 1f, 1f, 1f);
            for (int y = 0; y < square.height; y++)
            {
                for (int x = 0; x < square.width; x++)
                {
                    square.SetPixel(x, y, color);
                }
            }

            File.WriteAllBytes(SquareSpritePath, square.EncodeToPNG());
            Object.DestroyImmediate(square);
        }

        if (!File.Exists(BackgroundPath))
        {
            Texture2D background = new Texture2D(512, 768, TextureFormat.RGBA32, false);
            Color top = new Color(0.72f, 0.9f, 1f, 1f);
            Color bottom = new Color(1f, 0.86f, 0.64f, 1f);
            for (int y = 0; y < background.height; y++)
            {
                float t = y / (float)(background.height - 1);
                Color row = Color.Lerp(bottom, top, t);
                for (int x = 0; x < background.width; x++)
                {
                    background.SetPixel(x, y, row);
                }
            }

            File.WriteAllBytes(BackgroundPath, background.EncodeToPNG());
            Object.DestroyImmediate(background);
        }

        AssetDatabase.Refresh();
        ConfigureSingleSprite(SquareSpritePath, 100f);
        ConfigureSingleSprite(BackgroundPath, 100f);
    }

    private static void ConfigureSpriteImports()
    {
        for (int i = 0; i < FruitNames.Length; i++)
        {
            ConfigureSingleSprite(GetFruitPath(i), 256f);
        }

        ConfigureSingleSprite(SquareSpritePath, 100f);
        ConfigureSingleSprite(BackgroundPath, 100f);
    }

    private static void ConfigureSingleSprite(string assetPath, float pixelsPerUnit)
    {
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            return;
        }

        bool changed = false;
        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            changed = true;
        }

        if (importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.spriteImportMode = SpriteImportMode.Single;
            changed = true;
        }

        if (importer.mipmapEnabled)
        {
            importer.mipmapEnabled = false;
            changed = true;
        }

        if (!importer.alphaIsTransparency)
        {
            importer.alphaIsTransparency = true;
            changed = true;
        }

        if (!Mathf.Approximately(importer.spritePixelsPerUnit, pixelsPerUnit))
        {
            importer.spritePixelsPerUnit = pixelsPerUnit;
            changed = true;
        }

        if (importer.filterMode != FilterMode.Bilinear)
        {
            importer.filterMode = FilterMode.Bilinear;
            changed = true;
        }

        if (importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            changed = true;
        }

        if (changed)
        {
            importer.SaveAndReimport();
        }
    }

    private static PhysicsMaterial2D EnsureFruitPhysics()
    {
        PhysicsMaterial2D material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(FruitPhysicsPath);
        if (material == null)
        {
            material = new PhysicsMaterial2D("FruitPhysics")
            {
                friction = 0.45f,
                bounciness = 0.02f
            };
            AssetDatabase.CreateAsset(material, FruitPhysicsPath);
        }
        else
        {
            material.friction = 0.45f;
            material.bounciness = 0.02f;
            EditorUtility.SetDirty(material);
        }

        return material;
    }

    private static Fruit EnsureFruitPrefab(PhysicsMaterial2D fruitPhysics)
    {
        Fruit prefab = AssetDatabase.LoadAssetAtPath<Fruit>(FruitPrefabPath);
        if (prefab != null)
        {
            return prefab;
        }

        GameObject fruitObject = new GameObject("Fruit");
        SpriteRenderer spriteRenderer = fruitObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 10;

        Rigidbody2D rigidbody = fruitObject.AddComponent<Rigidbody2D>();
        rigidbody.gravityScale = 1f;
        rigidbody.linearDamping = 0.12f;
        rigidbody.angularDamping = 0.12f;
        rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;

        CircleCollider2D collider = fruitObject.AddComponent<CircleCollider2D>();
        collider.sharedMaterial = fruitPhysics;

        fruitObject.AddComponent<Fruit>();

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(fruitObject, FruitPrefabPath);
        Object.DestroyImmediate(fruitObject);
        return savedPrefab.GetComponent<Fruit>();
    }

    private static FruitConfig EnsureFruitConfig(Fruit fruitPrefab)
    {
        FruitConfig config = AssetDatabase.LoadAssetAtPath<FruitConfig>(FruitConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<FruitConfig>();
            AssetDatabase.CreateAsset(config, FruitConfigPath);
        }

        config.fruitPrefab = fruitPrefab;
        config.fruits = new List<FruitDefinition>();

        for (int i = 0; i < FruitNames.Length; i++)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(GetFruitPath(i));
            config.fruits.Add(new FruitDefinition
            {
                displayName = FruitDisplayNames[i],
                sprite = sprite,
                tint = Color.white,
                radius = FruitRadii[i],
                colliderRadiusScale = FruitColliderRadiusScales[i],
                colliderOffsetRatio = FruitColliderOffsetRatios[i],
                mass = Mathf.Lerp(0.6f, 4.5f, i / (float)(FruitNames.Length - 1)),
                score = FruitScores[i]
            });
        }

        EditorUtility.SetDirty(config);
        return config;
    }

    private static GameObject EnsureMergeEffectPrefab()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MergeEffectPrefabPath);
        if (prefab != null)
        {
            return prefab;
        }

        GameObject effect = new GameObject("MergePopEffect");
        ParticleSystem particleSystem = effect.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particleSystem.main;
        main.duration = 0.35f;
        main.loop = false;
        main.startLifetime = 0.28f;
        main.startSpeed = 2.2f;
        main.startSize = 0.16f;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.84f, 0.18f, 1f), new Color(1f, 0.45f, 0.32f, 1f));

        ParticleSystem.EmissionModule emission = particleSystem.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });

        ParticleSystem.ShapeModule shape = particleSystem.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.45f;

        ParticleSystemRenderer renderer = effect.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = 30;

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(effect, MergeEffectPrefabPath);
        Object.DestroyImmediate(effect);
        return savedPrefab;
    }

    private static void BuildMainScene(FruitConfig fruitConfig, GameObject mergeEffectPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = CreateCamera();
        CreateGlobalLight();

        Sprite squareSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SquareSpritePath);
        Sprite backgroundSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);

        CreateBackground(backgroundSprite);

        GameObject gameRoot = new GameObject("GameRoot");
        SimpleAudioPlayer audioPlayer = gameRoot.AddComponent<SimpleAudioPlayer>();
        GameManager gameManager = gameRoot.AddComponent<GameManager>();
        FruitSpawner fruitSpawner = gameRoot.AddComponent<FruitSpawner>();
        MergeController mergeController = gameRoot.AddComponent<MergeController>();

        GameObject board = new GameObject("Board");
        board.transform.SetParent(gameRoot.transform);

        Transform fruitContainer = new GameObject("FruitContainer").transform;
        fruitContainer.SetParent(gameRoot.transform);

        Transform effectsContainer = new GameObject("EffectsContainer").transform;
        effectsContainer.SetParent(gameRoot.transform);

        CreateBoardDecorations(board.transform, squareSprite);
        CreateWall("LeftWall", board.transform, squareSprite, new Vector3(-WallX, WallCenterY, 0f), new Vector3(WallThickness, WallHeight, 1f), new Color(0.48f, 0.29f, 0.13f, 1f));
        CreateWall("RightWall", board.transform, squareSprite, new Vector3(WallX, WallCenterY, 0f), new Vector3(WallThickness, WallHeight, 1f), new Color(0.48f, 0.29f, 0.13f, 1f));
        CreateWall("BottomWall", board.transform, squareSprite, new Vector3(0f, BottomY, 0f), new Vector3(BottomWidth, 0.24f, 1f), new Color(0.48f, 0.29f, 0.13f, 1f));

        GameObject dangerLineObject = CreateVisualLine("DangerLine", board.transform, squareSprite, new Vector3(0f, DangerLineY, 0f), new Vector3(4.45f, 0.03f, 1f), new Color(1f, 0.29f, 0.18f, 0.48f), 6);
        DangerLine dangerLine = dangerLineObject.AddComponent<DangerLine>();

        GameUI gameUI = CreateCanvasUi(fruitConfig, squareSprite);

        SetObject(gameManager, "fruitSpawner", fruitSpawner);
        SetObject(gameManager, "dangerLine", dangerLine);
        SetObject(gameManager, "gameUI", gameUI);
        SetObject(gameManager, "audioPlayer", audioPlayer);

        SetObject(fruitSpawner, "fruitConfig", fruitConfig);
        SetObject(fruitSpawner, "mergeController", mergeController);
        SetObject(fruitSpawner, "gameManager", gameManager);
        SetObject(fruitSpawner, "fruitContainer", fruitContainer);
        SetObject(fruitSpawner, "targetCamera", camera);
        SetObject(fruitSpawner, "audioPlayer", audioPlayer);
        SetFloat(fruitSpawner, "spawnY", 3.05f);
        SetFloat(fruitSpawner, "minX", -1.98f);
        SetFloat(fruitSpawner, "maxX", 1.98f);
        SetFloat(fruitSpawner, "dropCooldown", 0.45f);
        SetInt(fruitSpawner, "maxInitialLevel", 4);

        SetObject(mergeController, "fruitConfig", fruitConfig);
        SetObject(mergeController, "fruitContainer", fruitContainer);
        SetObject(mergeController, "gameManager", gameManager);
        SetObject(mergeController, "mergeEffectPrefab", mergeEffectPrefab);
        SetObject(mergeController, "audioPlayer", audioPlayer);

        SetObject(dangerLine, "gameManager", gameManager);
        SetFloat(dangerLine, "lineY", DangerLineY);
        SetFloat(dangerLine, "triggerSeconds", 1.5f);

        EditorSceneManager.SaveScene(scene, MainScenePath);
        AddSceneToBuildSettings(MainScenePath);
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath);
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.68f, 0.88f, 1f, 1f);
        camera.orthographic = true;
        camera.orthographicSize = 5.2f;
        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<CameraFitter>();
        return camera;
    }

    private static void CreateGlobalLight()
    {
        GameObject lightObject = new GameObject("Global Light 2D");
        Light2D light2D = lightObject.AddComponent<Light2D>();
        light2D.lightType = Light2D.LightType.Global;
        light2D.intensity = 1f;
    }

    private static void CreateBackground(Sprite backgroundSprite)
    {
        if (backgroundSprite == null)
        {
            return;
        }

        GameObject background = new GameObject("Background");
        SpriteRenderer renderer = background.AddComponent<SpriteRenderer>();
        renderer.sprite = backgroundSprite;
        renderer.sortingOrder = -50;
        renderer.drawMode = SpriteDrawMode.Sliced;
        background.transform.position = new Vector3(0f, -0.35f, 1f);
        background.transform.localScale = new Vector3(1.35f, 1.45f, 1f);
    }

    private static void CreateBoardDecorations(Transform parent, Sprite sprite)
    {
        CreateVisualLine("PlayAreaTint", parent, sprite, new Vector3(0f, -0.72f, 0.03f), new Vector3(4.85f, 6.35f, 1f), new Color(0.95f, 0.99f, 1f, 0.2f), -4);
        CreateVisualLine("BoardShadow", parent, sprite, new Vector3(0f, -4.08f, 0f), new Vector3(5.18f, 0.18f, 1f), new Color(0.24f, 0.14f, 0.07f, 0.45f), -1);
        CreateVisualLine("BottomHighlight", parent, sprite, new Vector3(0f, -3.84f, 0f), new Vector3(4.76f, 0.055f, 1f), new Color(0.95f, 0.68f, 0.38f, 0.78f), 5);
        CreateVisualLine("LeftWallHighlight", parent, sprite, new Vector3(-2.34f, WallCenterY, 0f), new Vector3(0.045f, 6.1f, 1f), new Color(0.91f, 0.62f, 0.34f, 0.62f), 5);
        CreateVisualLine("RightWallHighlight", parent, sprite, new Vector3(2.34f, WallCenterY, 0f), new Vector3(0.045f, 6.1f, 1f), new Color(0.91f, 0.62f, 0.34f, 0.62f), 5);
        CreateVisualLine("LeftWallCap", parent, sprite, new Vector3(-WallX, 2.55f, 0f), new Vector3(0.36f, 0.16f, 1f), new Color(0.56f, 0.34f, 0.16f, 1f), 6);
        CreateVisualLine("RightWallCap", parent, sprite, new Vector3(WallX, 2.55f, 0f), new Vector3(0.36f, 0.16f, 1f), new Color(0.56f, 0.34f, 0.16f, 1f), 6);
    }

    private static void CreateWall(string name, Transform parent, Sprite sprite, Vector3 position, Vector3 scale, Color color)
    {
        GameObject wall = CreateVisualLine(name, parent, sprite, position, scale, color, 4);
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
    }

    private static GameObject CreateVisualLine(string name, Transform parent, Sprite sprite, Vector3 position, Vector3 scale, Color color, int sortingOrder = 0)
    {
        GameObject line = new GameObject(name);
        line.transform.SetParent(parent);
        line.transform.position = position;
        line.transform.localScale = scale;

        if (sprite != null)
        {
            SpriteRenderer renderer = line.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
        }

        return line;
    }

    private static GameUI CreateCanvasUi(FruitConfig fruitConfig, Sprite uiSprite)
    {
        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();

        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 1f;
        canvasObject.AddComponent<GraphicRaycaster>();

        GameUI gameUI = canvasObject.AddComponent<GameUI>();
        Font font = GetBuiltinFont();

        RectTransform topHud = CreateRect("TopHud", canvasObject.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -105f), new Vector2(900f, 160f));

        Image scorePanel = CreateImage("ScorePanel", topHud, uiSprite, new Color(1f, 0.97f, 0.88f, 0.78f), new Vector2(-270f, 0f), new Vector2(390f, 130f));
        Image nextPanel = CreateImage("NextPanel", topHud, uiSprite, new Color(1f, 0.97f, 0.88f, 0.78f), new Vector2(310f, 0f), new Vector2(230f, 150f));

        Text scoreText = CreateText("ScoreText", scorePanel.rectTransform, font, "Score 0", 48, TextAnchor.MiddleLeft, new Vector2(18f, 22f), new Vector2(320f, 62f));
        Text bestText = CreateText("BestScoreText", scorePanel.rectTransform, font, "Best 0", 31, TextAnchor.MiddleLeft, new Vector2(18f, -34f), new Vector2(320f, 46f));
        Text nextLabel = CreateText("NextLabel", nextPanel.rectTransform, font, "Next", 28, TextAnchor.MiddleCenter, new Vector2(0f, 47f), new Vector2(180f, 42f));
        nextLabel.color = new Color(0.39f, 0.28f, 0.18f, 1f);

        Image nextImage = CreateImage("NextFruitPreview", nextPanel.rectTransform, null, Color.white, new Vector2(0f, -26f), new Vector2(92f, 92f));
        nextImage.preserveAspect = true;
        if (fruitConfig != null)
        {
            nextImage.sprite = fruitConfig.GetSprite(0);
        }

        Image hintPanel = CreateImage("HintPanel", canvasObject.transform, uiSprite, new Color(1f, 0.96f, 0.82f, 0.48f), new Vector2(0f, 78f), new Vector2(600f, 52f));
        RectTransform hintPanelRect = hintPanel.rectTransform;
        hintPanelRect.anchorMin = new Vector2(0.5f, 0f);
        hintPanelRect.anchorMax = new Vector2(0.5f, 0f);
        Text hint = CreateText("ControlHint", hintPanel.rectTransform, font, "Move mouse, click to drop", 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(560f, 44f));
        hint.color = new Color(0.32f, 0.24f, 0.18f, 0.75f);

        GameObject panel = CreateGameOverPanel(canvasObject.transform, font, uiSprite, out Text finalScore, out Text finalBest, out Button restartButton);

        SetObject(gameUI, "scoreText", scoreText);
        SetObject(gameUI, "bestScoreText", bestText);
        SetObject(gameUI, "finalScoreText", finalScore);
        SetObject(gameUI, "finalBestScoreText", finalBest);
        SetObject(gameUI, "nextFruitImage", nextImage);
        SetObject(gameUI, "gameOverPanel", panel);
        SetObject(gameUI, "restartButton", restartButton);

        return gameUI;
    }

    private static GameObject CreateGameOverPanel(Transform parent, Font font, Sprite uiSprite, out Text finalScore, out Text finalBest, out Button restartButton)
    {
        Image panelImage = CreateImage("GameOverPanel", parent, uiSprite, new Color(0.22f, 0.16f, 0.11f, 0.9f), Vector2.zero, new Vector2(680f, 500f), true);
        RectTransform panelRect = panelImage.rectTransform;
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);

        Text title = CreateText("TitleText", panelRect, font, "Game Over", 68, TextAnchor.MiddleCenter, new Vector2(0f, 150f), new Vector2(600f, 96f));
        title.color = new Color(1f, 0.9f, 0.66f, 1f);
        finalScore = CreateText("FinalScoreText", panelRect, font, "Score 0", 46, TextAnchor.MiddleCenter, new Vector2(0f, 52f), new Vector2(540f, 72f));
        finalBest = CreateText("FinalBestScoreText", panelRect, font, "Best 0", 32, TextAnchor.MiddleCenter, new Vector2(0f, -6f), new Vector2(540f, 54f));
        finalScore.color = new Color(1f, 0.97f, 0.9f, 1f);
        finalBest.color = new Color(1f, 0.88f, 0.68f, 0.92f);

        Image buttonImage = CreateImage("RestartButton", panelRect, uiSprite, new Color(1f, 0.69f, 0.22f, 1f), new Vector2(0f, -128f), new Vector2(330f, 88f), true);
        restartButton = buttonImage.gameObject.AddComponent<Button>();
        restartButton.targetGraphic = buttonImage;
        Text buttonText = CreateText("Text", buttonImage.rectTransform, font, "Restart", 36, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(310f, 78f));
        buttonText.color = new Color(0.24f, 0.16f, 0.08f, 1f);

        panelImage.gameObject.SetActive(false);
        return panelImage.gameObject;
    }

    private static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject gameObject = new GameObject(name);
        gameObject.transform.SetParent(parent, false);
        RectTransform rect = gameObject.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        return rect;
    }

    private static Text CreateText(string name, Transform parent, Font font, string text, int size, TextAnchor alignment, Vector2 anchoredPosition, Vector2 rectSize)
    {
        GameObject gameObject = new GameObject(name);
        gameObject.transform.SetParent(parent, false);
        RectTransform rect = gameObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = rectSize;

        Text label = gameObject.AddComponent<Text>();
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.alignment = alignment;
        label.color = new Color(0.24f, 0.17f, 0.1f, 1f);
        label.raycastTarget = false;
        return label;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color, Vector2 anchoredPosition, Vector2 rectSize, bool raycastTarget = false)
    {
        GameObject gameObject = new GameObject(name);
        gameObject.transform.SetParent(parent, false);
        RectTransform rect = gameObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = rectSize;

        Image image = gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = raycastTarget;
        return image;
    }

    private static Font GetBuiltinFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        return font;
    }

    private static string GetFruitPath(int index)
    {
        return $"Assets/Art/Fruits/fruit_{index:00}_{FruitNames[index]}.png";
    }

    private static void AddSceneToBuildSettings(string scenePath)
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        bool hasMainScene = false;

        for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
        {
            EditorBuildSettingsScene scene = EditorBuildSettings.scenes[i];
            if (scene.path == scenePath)
            {
                scene.enabled = true;
                hasMainScene = true;
            }

            scenes.Add(scene);
        }

        if (!hasMainScene)
        {
            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void SetObject(Object target, string propertyName, Object value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property != null)
        {
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }

    private static void SetFloat(Object target, string propertyName, float value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property != null)
        {
            property.floatValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }

    private static void SetInt(Object target, string propertyName, int value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property != null)
        {
            property.intValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }
}
