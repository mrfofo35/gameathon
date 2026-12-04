using UnityEngine;

public enum OreRarity
{
    Normal,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public class OreData : MonoBehaviour
{
    public string oreName = "Maden";
    public OreRarity rarity = OreRarity.Normal;
    public int oreAmount = 1;
    public float weight = 1f;
}