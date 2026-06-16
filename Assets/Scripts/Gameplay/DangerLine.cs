using UnityEngine;

public class DangerLine : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float lineY = 3.55f;
    [SerializeField] private float triggerSeconds = 2f;
    [SerializeField] private float topBuffer = 0f;

    private float timer;

    public float Progress => triggerSeconds <= 0f ? 0f : Mathf.Clamp01(timer / triggerSeconds);

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (Mathf.Approximately(lineY, 0f))
        {
            lineY = transform.position.y;
        }
    }

    private void Update()
    {
        if (gameManager != null && !gameManager.IsPlaying)
        {
            return;
        }

        bool hasFruitOverLine = false;
        Fruit[] fruits = FindObjectsByType<Fruit>(FindObjectsSortMode.None);
        for (int i = 0; i < fruits.Length; i++)
        {
            Fruit fruit = fruits[i];
            if (fruit == null || fruit.IsMerging || !fruit.IsReleased || fruit.GraceTimer > 0f)
            {
                continue;
            }

            if (fruit.GetTopY() + topBuffer >= lineY)
            {
                hasFruitOverLine = true;
                break;
            }
        }

        timer = hasFruitOverLine ? timer + Time.deltaTime : 0f;

        if (timer >= triggerSeconds)
        {
            if (gameManager != null)
            {
                gameManager.EndGame();
            }
        }
    }

    public void ResetTimer()
    {
        timer = 0f;
    }

    private void OnDrawGizmos()
    {
        float y = Application.isPlaying ? lineY : transform.position.y;
        Gizmos.color = new Color(1f, 0.15f, 0.1f, 0.85f);
        Gizmos.DrawLine(new Vector3(-3.2f, y, 0f), new Vector3(3.2f, y, 0f));
    }
}
