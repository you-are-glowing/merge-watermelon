using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class Fruit : MonoBehaviour
{
    private const float DefaultBodyRadiusScale = 0.9f;
    private const float MaxColliderLocalRadius = 0.52f;

    [SerializeField] private int level;

    private MergeController mergeController;
    private float worldRadius = 0.5f;
    private float graceTimer;

    public int Level => level;
    public bool IsMerging { get; private set; }
    public bool IsReleased { get; private set; }
    public Rigidbody2D Body { get; private set; }
    public CircleCollider2D CircleCollider { get; private set; }
    public SpriteRenderer SpriteRenderer { get; private set; }
    public float GraceTimer => graceTimer;

    private void Awake()
    {
        CacheComponents();
    }

    private void Update()
    {
        if (graceTimer > 0f)
        {
            graceTimer -= Time.deltaTime;
        }
    }

    public void Initialize(int newLevel, FruitDefinition definition, MergeController controller)
    {
        CacheComponents();
        level = newLevel;
        mergeController = controller;
        ApplyDefinition(definition);
        IsMerging = false;
    }

    public void ApplyDefinition(FruitDefinition definition)
    {
        if (definition == null)
        {
            return;
        }

        worldRadius = Mathf.Max(0.05f, definition.radius);
        transform.localScale = Vector3.one;

        if (SpriteRenderer != null)
        {
            SpriteRenderer.sprite = definition.sprite;
            SpriteRenderer.color = definition.tint;
        }

        float localSpriteRadius = GetLocalSpriteRadius();
        float bodyRadiusScale = definition.colliderRadiusScale > 0f
            ? definition.colliderRadiusScale
            : DefaultBodyRadiusScale;
        float localBodyRadius = localSpriteRadius * bodyRadiusScale;
        float visualScale = worldRadius / localBodyRadius;
        transform.localScale = Vector3.one * visualScale;

        if (CircleCollider != null)
        {
            CircleCollider.radius = Mathf.Min(localBodyRadius, MaxColliderLocalRadius);
            CircleCollider.offset = definition.colliderOffsetRatio * localSpriteRadius;
        }

        if (Body != null)
        {
            Body.mass = Mathf.Max(0.01f, definition.mass);
        }
    }

    public void SetHeld(bool held)
    {
        CacheComponents();
        IsReleased = !held;

        if (CircleCollider != null)
        {
            CircleCollider.enabled = !held;
        }

        if (Body != null)
        {
            Body.simulated = !held;
            Body.bodyType = RigidbodyType2D.Dynamic;
            Body.linearVelocity = Vector2.zero;
            Body.angularVelocity = 0f;
        }
    }

    public void Release(Vector2 initialVelocity)
    {
        SetHeld(false);
        SetGrace(1.1f);

        if (Body != null)
        {
            Body.linearVelocity = initialVelocity;
            Body.WakeUp();
        }
    }

    public void SetGrace(float seconds)
    {
        graceTimer = Mathf.Max(graceTimer, seconds);
    }

    public void MarkMerging()
    {
        IsMerging = true;

        if (CircleCollider != null)
        {
            CircleCollider.enabled = false;
        }
    }

    public float GetTopY()
    {
        if (CircleCollider != null && CircleCollider.enabled)
        {
            return CircleCollider.bounds.max.y;
        }

        return transform.position.y + worldRadius;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryRequestMerge(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryRequestMerge(collision);
    }

    private void TryRequestMerge(Collision2D collision)
    {
        if (!IsReleased || IsMerging)
        {
            return;
        }

        Fruit other = collision.collider.GetComponent<Fruit>();
        if (other == null || other == this)
        {
            return;
        }

        if (mergeController == null)
        {
            mergeController = FindFirstObjectByType<MergeController>();
        }

        if (mergeController != null)
        {
            mergeController.TryMerge(this, other);
        }
    }

    private void CacheComponents()
    {
        if (Body == null)
        {
            Body = GetComponent<Rigidbody2D>();
        }

        if (CircleCollider == null)
        {
            CircleCollider = GetComponent<CircleCollider2D>();
        }

        if (SpriteRenderer == null)
        {
            SpriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private float GetLocalSpriteRadius()
    {
        if (SpriteRenderer == null || SpriteRenderer.sprite == null)
        {
            return 0.5f;
        }

        Vector2 spriteSize = SpriteRenderer.sprite.bounds.size;
        return Mathf.Max(0.05f, Mathf.Max(spriteSize.x, spriteSize.y) * 0.5f);
    }
}
