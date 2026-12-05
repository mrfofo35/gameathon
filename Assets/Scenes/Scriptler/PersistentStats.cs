using System;
using System.Reflection;
using UnityEngine;

/// <summary>
/// Karakter objesine eklenir. Seçilen script'in belirtilen değişkenlerini
/// (örn. oreCount, weight) sahneler arasında taşır.
/// </summary>
[DefaultExecutionOrder(100)]
public class PersistentStats : MonoBehaviour
{
    public MonoBehaviour target;                              // oreCount/weight'in olduğu script
    public string[] memberNames = { "oreCount", "weight" };   // taşınacak değişkenlerin birebir adları

    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private void Start()
    {
        if (target == null) return;

        foreach (string name in memberNames)
        {
            if (PlayerSession.TryGetValue("stat_" + name, out float value))
                SetMember(target, name, value);
        }
    }

    private void OnDestroy()
    {
        if (target == null) return;

        foreach (string name in memberNames)
        {
            if (TryGetMember(target, name, out float value))
                PlayerSession.SetValue("stat_" + name, value);
        }
    }

    private static bool TryGetMember(object obj, string name, out float value)
    {
        value = 0f;
        Type type = obj.GetType();

        FieldInfo f = type.GetField(name, Flags);
        if (f != null) { value = Convert.ToSingle(f.GetValue(obj)); return true; }

        PropertyInfo p = type.GetProperty(name, Flags);
        if (p != null && p.CanRead) { value = Convert.ToSingle(p.GetValue(obj)); return true; }

        Debug.LogWarning($"PersistentStats: '{name}' bulunamadı ({type.Name}).");
        return false;
    }

    private static void SetMember(object obj, string name, float value)
    {
        Type type = obj.GetType();

        FieldInfo f = type.GetField(name, Flags);
        if (f != null) { f.SetValue(obj, Convert.ChangeType(value, f.FieldType)); return; }

        PropertyInfo p = type.GetProperty(name, Flags);
        if (p != null && p.CanWrite) { p.SetValue(obj, Convert.ChangeType(value, p.PropertyType)); return; }

        Debug.LogWarning($"PersistentStats: '{name}' yazılamadı ({type.Name}).");
    }
}