using UnityEngine;

/// <summary>
/// Designer-authored fish template. Create via: Assets > Create > Fishing > Fish Data
/// </summary>
[CreateAssetMenu(fileName = "NewFish", menuName = "Fishing/Fish Data")]
public class FishData : ScriptableObject
{
    [Header("Identity")]
    public string fishName = "Minnow";
    [TextArea] public string description;
    public Sprite icon;
    public GameObject fishPrefab;  // 3D model for trophy/slab display

    [Header("Economy")]
    public int baseValue = 10;

    [Header("Size (meters)")]
    public float minSize = 0.1f;
    public float maxSize = 0.3f;
    [Tooltip("Monster-size multiplier range (3x-5x normal size)")]
    public Vector2 monsterSizeMultiplier = new Vector2(3f, 5f);
    [Range(0f, 1f)] public float monsterChance = 0.02f;

    [Header("Rarity Chances (must sum to ~1.0)")]
    [Range(0f, 1f)] public float normalChance = 0.75f;
    [Range(0f, 1f)] public float silverChance = 0.20f;
    [Range(0f, 1f)] public float goldChance = 0.05f;

    [Header("Minigame Difficulty")]
    [Range(1f, 10f)] public float barRotationSpeed = 3f;
    [Range(0.05f, 0.5f)] public float greenZoneSize = 0.12f;
    [Range(0.1f, 0.7f)] public float yellowZoneSize = 0.3f;
    [Tooltip("How much the reel meter drains per second while missing")]
    public float reelDrainRate = 0.05f;
}