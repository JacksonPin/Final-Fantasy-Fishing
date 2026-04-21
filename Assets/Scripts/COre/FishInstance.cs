using UnityEngine;

/// <summary>
/// Runtime instance of a caught fish. Rolled at catch-time from FishData template.
/// Plain C# class - not a MonoBehaviour - so it's serializable and cheap.
/// </summary>
[System.Serializable]
public class FishInstance
{
    public FishData data;
    public float size;
    public FishRarity rarity;
    public bool isMonster;

    public FishInstance(FishData data)
    {
        this.data = data;
        RollAttributes();
    }

    private void RollAttributes()
    {
        // Rarity roll
        float r = Random.value;
        if (r < data.goldChance) rarity = FishRarity.Gold;
        else if (r < data.goldChance + data.silverChance) rarity = FishRarity.Silver;
        else rarity = FishRarity.Normal;

        // Size roll
        size = Random.Range(data.minSize, data.maxSize);

        // Monster roll
        if (Random.value < data.monsterChance)
        {
            isMonster = true;
            size *= Random.Range(data.monsterSizeMultiplier.x, data.monsterSizeMultiplier.y);
        }
    }

    /// <summary>Final sell value accounting for size, rarity, monster bonus.</summary>
    public int CalculateValue()
    {
        float sizeFactor = Mathf.Lerp(0.75f, 1.5f,
            Mathf.InverseLerp(data.minSize, data.maxSize, size));

        float value = data.baseValue * sizeFactor * rarity.GetMultiplier();

        if (isMonster) value *= Random.Range(3f, 5f);

        return Mathf.RoundToInt(value);
    }

    public string GetDisplayName()
    {
        string prefix = isMonster ? "MONSTER " : "";
        string rarityTag = rarity == FishRarity.Normal ? "" : $"[{rarity}] ";
        return $"{prefix}{rarityTag}{data.fishName}";
    }
}