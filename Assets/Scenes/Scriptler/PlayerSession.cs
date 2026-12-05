using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sahneler arası taşınacak oyuncu verisi. Bir objeye eklenmez.
/// </summary>
public static class PlayerSession
{
    public static bool hasHealth;
    public static float health;

    private static readonly Dictionary<string, float> values = new Dictionary<string, float>();

    // Editörde Play'e her basışta temiz başlasın
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => ResetAll();

    public static void ResetAll()
    {
        hasHealth = false;
        health = 0f;
        values.Clear();
    }

    public static void SetValue(string key, float value) => values[key] = value;
    public static bool TryGetValue(string key, out float value) => values.TryGetValue(key, out value);
}