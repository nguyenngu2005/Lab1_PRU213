using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Lab1FeatureSetup
{
    private const string GameplayScene = "Assets/Scenes/Gameplay.unity";

    public static void Apply()
    {
        EditorSceneManager.OpenScene(GameplayScene, OpenSceneMode.Single);

        ApplyBackgroundMotion();
        ApplyMovingStarfield();
        ApplyGameplayHud();
        ApplyShieldSpawner();
        ApplyPlayerShieldSettings();

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), GameplayScene);
        AssetDatabase.SaveAssets();
        Debug.Log("Lab 1 feature setup completed.");
    }

    private static void ApplyBackgroundMotion()
    {
        GameObject background = GameObject.Find("Background");
        if (background == null)
        {
            Debug.LogError("Gameplay background object was not found.");
            return;
        }

        GameplayBackgroundMotion motion = background.GetComponent<GameplayBackgroundMotion>();
        if (motion == null)
        {
            motion = background.AddComponent<GameplayBackgroundMotion>();
        }

        motion.driftAmplitude = new Vector2(1.2f, 0.75f);
        motion.driftSpeed = new Vector2(0.42f, 0.3f);
        motion.baseScaleMultiplier = 1.09f;
        motion.scalePulse = 0.018f;
        motion.rotationAmplitude = 0.35f;
        motion.rotationSpeed = 0.18f;

        EditorUtility.SetDirty(background);
        EditorUtility.SetDirty(motion);
    }

    private static void ApplyMovingStarfield()
    {
        GameObject starfieldObject = GameObject.Find("Moving Starfield");
        if (starfieldObject == null)
        {
            starfieldObject = new GameObject("Moving Starfield");
        }

        MovingStarfield starfield = starfieldObject.GetComponent<MovingStarfield>();
        if (starfield == null)
        {
            starfield = starfieldObject.AddComponent<MovingStarfield>();
        }

        starfield.starCount = 95;
        starfield.xLimit = 11.5f;
        starfield.topY = 6.2f;
        starfield.bottomY = -6.4f;
        starfield.speedRange = new Vector2(0.35f, 1.15f);
        starfield.sizeRange = new Vector2(0.018f, 0.055f);

        EditorUtility.SetDirty(starfieldObject);
        EditorUtility.SetDirty(starfield);
    }

    private static void ApplyShieldSpawner()
    {
        GameObject shieldSpawnerObject = GameObject.Find("Shield Spawner");
        if (shieldSpawnerObject == null)
        {
            shieldSpawnerObject = new GameObject("Shield Spawner");
        }

        ShieldSpawner shieldSpawner = shieldSpawnerObject.GetComponent<ShieldSpawner>();
        if (shieldSpawner == null)
        {
            shieldSpawner = shieldSpawnerObject.AddComponent<ShieldSpawner>();
        }

        shieldSpawner.firstSpawnDelay = 6f;
        shieldSpawner.guaranteeFirstSpawn = true;
        shieldSpawner.spawnInterval = 12f;
        shieldSpawner.spawnChance = 0.2f;
        shieldSpawner.screenXLimit = 7.5f;
        shieldSpawner.spawnY = 6.4f;

        EditorUtility.SetDirty(shieldSpawnerObject);
        EditorUtility.SetDirty(shieldSpawner);
    }

    private static void ApplyGameplayHud()
    {
        GameObject canvasObject = GameObject.Find("GameplayCanvas");
        if (canvasObject == null)
        {
            Debug.LogWarning("GameplayCanvas was not found; timer and heat UI were not created.");
            return;
        }

        TextMeshProUGUI timerText = FindOrCreateText(canvasObject.transform, "SurvivalTimeText", "Time: 00:00");
        timerText.fontSize = 34f;
        timerText.fontStyle = FontStyles.Bold;
        timerText.alignment = TextAlignmentOptions.Right;
        timerText.color = Color.white;
        SetRect(timerText.rectTransform, Vector2.one, Vector2.one, Vector2.one, new Vector2(-32f, -24f), new Vector2(360f, 50f));
        AddTextShadow(timerText, new Vector2(2f, -2f), 0.65f);

        TextMeshProUGUI heatText = FindOrCreateText(canvasObject.transform, "HeatText", "Heat: 0%");
        heatText.fontSize = 26f;
        heatText.fontStyle = FontStyles.Bold;
        heatText.alignment = TextAlignmentOptions.Right;
        heatText.color = new Color(0.78f, 0.95f, 1f, 1f);
        SetRect(heatText.rectTransform, Vector2.one, Vector2.one, Vector2.one, new Vector2(-32f, -72f), new Vector2(360f, 42f));
        AddTextShadow(heatText, new Vector2(2f, -2f), 0.65f);

        GameObject gameManagerObject = GameObject.Find("GameManager");
        GameManager gameManager = gameManagerObject != null ? gameManagerObject.GetComponent<GameManager>() : Object.FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogWarning("GameManager was not found; timer and heat UI were not assigned.");
            return;
        }

        gameManager.timerText = timerText;
        gameManager.heatText = heatText;

        EditorUtility.SetDirty(timerText);
        EditorUtility.SetDirty(heatText);
        EditorUtility.SetDirty(gameManager);
    }

    private static void ApplyPlayerShieldSettings()
    {
        GameObject playerObject = GameObject.Find("Spaceship");
        if (playerObject == null)
        {
            Debug.LogWarning("Spaceship object was not found; shield duration was not serialized.");
            return;
        }

        PlayerController playerController = playerObject.GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogWarning("PlayerController was not found; shield duration was not serialized.");
            return;
        }

        playerController.shieldDuration = 10f;
        playerController.shieldBreakDuration = 0.5f;
        playerController.heatPerShot = 0.08f;
        playerController.heatCooldownRate = 0.22f;
        playerController.overheatThreshold = 0.65f;
        playerController.baseFireCooldown = 0.18f;
        playerController.overheatedFireCooldown = 0.65f;

        EditorUtility.SetDirty(playerObject);
        EditorUtility.SetDirty(playerController);
    }

    private static TextMeshProUGUI FindOrCreateText(Transform parent, string name, string text)
    {
        GameObject existingObject = GameObject.Find(name);
        if (existingObject != null)
        {
            TextMeshProUGUI existingText = existingObject.GetComponent<TextMeshProUGUI>();
            if (existingText != null)
            {
                existingText.text = text;
                return existingText;
            }
        }

        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI textComponent = textObject.AddComponent<TextMeshProUGUI>();
        textComponent.text = text;
        textComponent.raycastTarget = false;
        return textComponent;
    }

    private static void SetRect(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.pivot = pivot;
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = size;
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
}
