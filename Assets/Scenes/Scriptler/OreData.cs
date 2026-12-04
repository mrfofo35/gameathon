using UnityEngine;

public enum OreRarity { Normal, Altin, Elmas }

public class OreData : MonoBehaviour
{
    public OreRarity rarity = OreRarity.Normal;
    
    [Header("Maden Özellikleri")]
    public int scoreValue = 1;      // Teslim edildiğinde vereceği skor
    public int requiredSuccess = 3; // QTE için gereken tuş sayısı
    public float timeLimit = 3f;    // QTE süresi
}