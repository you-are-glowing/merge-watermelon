using System;
using UnityEngine;

[Serializable]
public class FruitDefinition
{
    public string displayName;
    public Sprite sprite;
    public Color tint = Color.white;
    public float radius = 0.5f;
    public float colliderRadiusScale = 0.9f;
    public Vector2 colliderOffsetRatio = Vector2.zero;
    public float mass = 1f;
    public int score = 1;
}
