using System;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Eski (Input Manager) ve yeni (Input System) girişlerin ikisiyle de çalışır.
/// Hangisi açıksa otomatik onu kullanır, hata vermez.
/// </summary>
public static class InputCompat
{
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    private static readonly Dictionary<KeyCode, Key> cache = new Dictionary<KeyCode, Key>();

    public static bool GetKeyDown(KeyCode code)
    {
        if (code >= KeyCode.Mouse0 && code <= KeyCode.Mouse2)
        {
            Mouse m = Mouse.current;
            if (m == null) return false;
            switch (code)
            {
                case KeyCode.Mouse0: return m.leftButton.wasPressedThisFrame;
                case KeyCode.Mouse1: return m.rightButton.wasPressedThisFrame;
                default: return m.middleButton.wasPressedThisFrame;
            }
        }

        Keyboard kb = Keyboard.current;
        if (kb == null) return false;

        if (!cache.TryGetValue(code, out Key key))
        {
            if (!Enum.TryParse(code.ToString(), true, out key)) key = Key.None;
            cache[code] = key;
        }
        return key != Key.None && kb[key].wasPressedThisFrame;
    }
#else
    public static bool GetKeyDown(KeyCode code) => Input.GetKeyDown(code);
#endif
}