public enum FishRarity
{
    Normal,   // 1x
    Silver,   // 1.5x
    Gold      // 2x
}

public static class FishRarityExtensions
{
    public static float GetMultiplier(this FishRarity rarity)
    {
        return rarity switch
        {
            FishRarity.Normal => 1f,
            FishRarity.Silver => 1.5f,
            FishRarity.Gold => 2f,
            _ => 1f
        };
    }

    public static UnityEngine.Color GetColor(this FishRarity rarity)
    {
        return rarity switch
        {
            FishRarity.Normal => UnityEngine.Color.white,
            FishRarity.Silver => new UnityEngine.Color(0.75f, 0.75f, 0.8f),
            FishRarity.Gold => new UnityEngine.Color(1f, 0.84f, 0f),
            _ => UnityEngine.Color.white
        };
    }
}