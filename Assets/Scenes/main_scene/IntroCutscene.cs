using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class IntroCutscene : MonoBehaviour
{
    [Header("Hikaye")]
    [TextArea(2, 4)]
    [SerializeField] private string[] satirlar =
    {
        "Çok eski zamanlarda, dağların derinliklerinde bir krallık vardı...",
        "Kristaller onun kalbiydi. Kristaller söndüğünde, krallık da söndü.",
        "Geriye tek bir madenci kaldı."
    };
    [SerializeField] private string sonrakiSahne = "Level1";

    [Header("Yazı")]
    [SerializeField] private TextMeshProUGUI hikayeYazisi;
    [SerializeField] private float harfSuresi = 0.04f;
    [SerializeField] private float satirBeklemeSuresi = 1.8f;
    [SerializeField] private float yaziFadeSuresi = 0.6f;

    [Header("Karakter")]
    [SerializeField] private Transform karakter;
    [SerializeField] private float suzulmeHizi = 1.2f;
    [SerializeField] private float suzulmeGenligi = 0.25f;
    [SerializeField] private float yanSalinim = 2f; // derece

    [Header("Geçiş")]
    [SerializeField] private CanvasGroup siyahPerde; // tam ekran siyah Image
    [SerializeField] private float perdeFadeSuresi = 1.2f;

    private Vector3 karakterBaslangic;
    private bool devamBasildi;

    private void Start()
    {
        if (karakter != null) karakterBaslangic = karakter.position;
        if (hikayeYazisi != null) hikayeYazisi.alpha = 0f;
        if (siyahPerde != null) siyahPerde.alpha = 1f;
        StartCoroutine(Akis());
        Debug.Log("Intro başladı, satır sayısı: " + satirlar.Length);
    }

    private void Update()
    {
        if (karakter != null)
        {
            float t = Time.time * suzulmeHizi;
            karakter.position = karakterBaslangic + Vector3.up * Mathf.Sin(t) * suzulmeGenligi;
            karakter.rotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 0.7f) * yanSalinim);
        }

        if (TusaBasildi()) devamBasildi = true;
    }

    private bool TusaBasildi()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null &&
                (Keyboard.current.spaceKey.wasPressedThisFrame ||
                 Keyboard.current.enterKey.wasPressedThisFrame)) ||
               (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0);
#endif
    }

    private IEnumerator Akis()
    {
        // Siyah perde açılır, karakter görünür
        yield return Fade(siyahPerde, 1f, 0f, perdeFadeSuresi);

        foreach (string satir in satirlar)
        {
            hikayeYazisi.text = satir;
            hikayeYazisi.maxVisibleCharacters = 0;
            yield return FadeYazi(0f, 1f, yaziFadeSuresi);

            // Daktilo efekti (tuşa basılırsa satır hemen tamamlanır)
            devamBasildi = false;
            for (int i = 1; i <= satir.Length; i++)
            {
                hikayeYazisi.maxVisibleCharacters = i;
                if (devamBasildi) { hikayeYazisi.maxVisibleCharacters = satir.Length; break; }
                yield return new WaitForSeconds(harfSuresi);
            }

            // Bekle (tuşa basılırsa geç)
            devamBasildi = false;
            float bekle = 0f;
            while (bekle < satirBeklemeSuresi && !devamBasildi)
            {
                bekle += Time.deltaTime;
                yield return null;
            }

            yield return FadeYazi(1f, 0f, yaziFadeSuresi);
        }

        // Siyaha kapan ve sahneyi yükle
        FindFirstObjectByType<MuzikFade>()?.FadeOutBaslat(perdeFadeSuresi);
        yield return Fade(siyahPerde, 0f, 1f, perdeFadeSuresi);
        SceneManager.LoadScene(sonrakiSahne);
    }

    private IEnumerator FadeYazi(float from, float to, float sure)
    {
        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            hikayeYazisi.alpha = Mathf.Lerp(from, to, t / sure);
            yield return null;
        }
        hikayeYazisi.alpha = to;
    }

    private IEnumerator Fade(CanvasGroup cg, float from, float to, float sure)
    {
        if (cg == null) yield break;
        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / sure);
            yield return null;
        }
        cg.alpha = to;
    }
}
