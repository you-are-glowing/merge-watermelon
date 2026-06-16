using UnityEngine;

public class MergeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FruitConfig fruitConfig;
    [SerializeField] private Transform fruitContainer;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject mergeEffectPrefab;
    [SerializeField] private SimpleAudioPlayer audioPlayer;

    [Header("Feedback")]
    [SerializeField] private float mergeImpulse = 1.2f;
    [SerializeField] private float mergeGraceSeconds = 0.8f;

    private void Awake()
    {
        ResolveReferences();
    }

    public bool TryMerge(Fruit first, Fruit second)
    {
        if (!CanMerge(first, second))
        {
            return false;
        }

        // Only the smaller instance id resolves the pair, which prevents double merges
        // when Unity sends collision callbacks to both objects.
        if (first.GetInstanceID() > second.GetInstanceID())
        {
            return false;
        }

        int nextLevel = first.Level + 1;
        if (nextLevel > fruitConfig.MaxLevel)
        {
            return false;
        }

        first.MarkMerging();
        second.MarkMerging();

        Vector3 mergePosition = (first.transform.position + second.transform.position) * 0.5f;
        Vector2 inheritedVelocity = Vector2.zero;
        if (first.Body != null)
        {
            inheritedVelocity += first.Body.linearVelocity;
        }

        if (second.Body != null)
        {
            inheritedVelocity += second.Body.linearVelocity;
        }

        inheritedVelocity *= 0.5f;

        Fruit mergedFruit = fruitConfig.CreateFruit(nextLevel, mergePosition, fruitContainer, this, false);
        if (mergedFruit != null)
        {
            mergedFruit.name = $"Fruit L{nextLevel}";
            mergedFruit.SetGrace(mergeGraceSeconds);
            mergedFruit.Release(inheritedVelocity + Vector2.up * mergeImpulse);
        }

        FruitDefinition definition = fruitConfig.GetDefinition(nextLevel);
        if (gameManager != null && definition != null)
        {
            gameManager.AddScore(definition.score);
        }

        SpawnMergeEffect(mergePosition);

        if (audioPlayer != null)
        {
            audioPlayer.PlayMerge();
        }

        Destroy(first.gameObject);
        Destroy(second.gameObject);
        return true;
    }

    private bool CanMerge(Fruit first, Fruit second)
    {
        if (first == null || second == null || first == second)
        {
            return false;
        }

        if (fruitConfig == null || fruitConfig.Count == 0)
        {
            return false;
        }

        if (gameManager != null && !gameManager.IsPlaying)
        {
            return false;
        }

        if (first.IsMerging || second.IsMerging)
        {
            return false;
        }

        if (!first.IsReleased || !second.IsReleased)
        {
            return false;
        }

        return first.Level == second.Level;
    }

    private void SpawnMergeEffect(Vector3 position)
    {
        if (mergeEffectPrefab == null)
        {
            return;
        }

        GameObject effect = Instantiate(mergeEffectPrefab, position, Quaternion.identity);
        Destroy(effect, 2f);
    }

    private void ResolveReferences()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (audioPlayer == null)
        {
            audioPlayer = FindFirstObjectByType<SimpleAudioPlayer>();
        }
    }
}
