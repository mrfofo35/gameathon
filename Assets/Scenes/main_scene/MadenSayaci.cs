using UnityEngine;
using TMPro;

public class MadenSayaci : MonoBehaviour
{
    public static int teslimEdilen;     // sahne değişince silinmez
    [SerializeField] private int carpan = 10;   // göstergede çarpılır, 1 yaparsan düz sayı
    [SerializeField] private TextMeshProUGUI yazi;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Sifirla() { teslimEdilen = 0; }

    public static void Ekle() { teslimEdilen++; }

    private void Update()
    {
        if (yazi != null)
            yazi.text = "Teslim edilen maden: " + (teslimEdilen * carpan);
    }
}