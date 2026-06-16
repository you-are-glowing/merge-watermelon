using System;
using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FruitConfig fruitConfig;
    [SerializeField] private MergeController mergeController;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform fruitContainer;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private SimpleAudioPlayer audioPlayer;

    [Header("Spawn")]
    [SerializeField] private float spawnY = 4.25f;
    [SerializeField] private float minX = -2.7f;
    [SerializeField] private float maxX = 2.7f;
    [SerializeField] private float dropCooldown = 0.45f;
    [SerializeField] private int maxInitialLevel = 4;

    private Fruit heldFruit;
    private int currentLevel;
    private int upcomingLevel;
    private float cooldownTimer;
    private bool hasQueue;

    public event Action<int, Sprite> UpcomingFruitChanged;

    public int UpcomingLevel => upcomingLevel;
    public FruitConfig FruitConfig => fruitConfig;

    private void Awake()
    {
        ResolveReferences();
    }

    private void Update()
    {
        if (gameManager != null && !gameManager.IsPlaying)
        {
            return;
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (heldFruit == null)
        {
            if (cooldownTimer <= 0f && hasQueue)
            {
                SpawnHeldFruit();
            }

            return;
        }

        MoveHeldFruitToPointer();

        if (ShouldDrop())
        {
            DropHeldFruit();
        }
    }

    public void BeginGame()
    {
        ResolveReferences();
        ClearAllFruits();
        currentLevel = RollSpawnLevel();
        upcomingLevel = RollSpawnLevel();
        hasQueue = true;
        cooldownTimer = 0f;
        NotifyUpcomingChanged();
        SpawnHeldFruit();
    }

    public void StopSpawning()
    {
        if (heldFruit != null)
        {
            Destroy(heldFruit.gameObject);
            heldFruit = null;
        }
    }

    private void SpawnHeldFruit()
    {
        if (fruitConfig == null || fruitConfig.Count == 0)
        {
            Debug.LogError("FruitSpawner needs a FruitConfig with at least one definition.");
            return;
        }

        Vector3 position = new Vector3(GetPointerWorldX(), spawnY, 0f);
        heldFruit = fruitConfig.CreateFruit(currentLevel, position, fruitContainer, mergeController, true);

        if (heldFruit != null)
        {
            heldFruit.name = $"Held Fruit L{currentLevel}";
        }
    }

    private void DropHeldFruit()
    {
        if (heldFruit == null)
        {
            return;
        }

        heldFruit.name = $"Fruit L{heldFruit.Level}";
        heldFruit.Release(Vector2.zero);

        if (audioPlayer != null)
        {
            audioPlayer.PlayDrop();
        }

        heldFruit = null;
        cooldownTimer = dropCooldown;
        currentLevel = upcomingLevel;
        upcomingLevel = RollSpawnLevel();
        NotifyUpcomingChanged();
    }

    private void MoveHeldFruitToPointer()
    {
        if (heldFruit == null)
        {
            return;
        }

        float radius = 0.35f;
        FruitDefinition definition = fruitConfig == null ? null : fruitConfig.GetDefinition(heldFruit.Level);
        if (definition != null)
        {
            radius = definition.radius;
        }

        float x = Mathf.Clamp(GetPointerWorldX(), minX + radius, maxX - radius);
        heldFruit.transform.position = new Vector3(x, spawnY, 0f);
    }

    private bool ShouldDrop()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            return touch.phase == TouchPhase.Ended;
        }

        return Input.GetMouseButtonDown(0);
    }

    private float GetPointerWorldX()
    {
        Camera cameraToUse = targetCamera != null ? targetCamera : Camera.main;
        if (cameraToUse == null)
        {
            return transform.position.x;
        }

        Vector3 screenPosition = Input.mousePosition;
        if (Input.touchCount > 0)
        {
            screenPosition = Input.GetTouch(0).position;
        }

        screenPosition.z = Mathf.Abs(cameraToUse.transform.position.z);
        return cameraToUse.ScreenToWorldPoint(screenPosition).x;
    }

    private int RollSpawnLevel()
    {
        if (fruitConfig == null || fruitConfig.Count == 0)
        {
            return 0;
        }

        int max = Mathf.Clamp(maxInitialLevel, 0, fruitConfig.MaxLevel);
        return UnityEngine.Random.Range(0, max + 1);
    }

    private void NotifyUpcomingChanged()
    {
        Sprite sprite = fruitConfig == null ? null : fruitConfig.GetSprite(upcomingLevel);
        UpcomingFruitChanged?.Invoke(upcomingLevel, sprite);
    }

    private void ClearAllFruits()
    {
        if (fruitContainer == null)
        {
            return;
        }

        for (int i = fruitContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(fruitContainer.GetChild(i).gameObject);
        }
    }

    private void ResolveReferences()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (mergeController == null)
        {
            mergeController = FindFirstObjectByType<MergeController>();
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (audioPlayer == null)
        {
            audioPlayer = FindFirstObjectByType<SimpleAudioPlayer>();
        }
    }
}
