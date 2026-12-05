using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class KizCutsceneYazi : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI yazi;
    [TextArea(2, 4)]
    [SerializeField] private string[] satirlar =
    {
        "Onu görünce yumruğumu tuttum...",
        "Ama gücümü ben seçmemiştim.",
        "Kimse bana sarılmayı öğretmemişti."
    };
    [SerializeField] private float harfSuresi = 0.05f;
    [SerializeField] private float satirBeklemeSuresi = 2f;
    [SerializeField] private string sonrakiSahne = "Main";

    private void Start()
    {
        if (yazi != null) yazi.alpha = 0f;
    }

    // Timeline Signal buraya bağlanacak
    public void YazilariBaslat()
    {
        StartCoroutine(YaziAkisi());
    }

    private IEnumerator YaziAkisi()
    {
        foreach (string satir in satirlar)
        {
            yazi.text = satir;
            yazi.maxVisibleCharacters = 0;
            yield return FadeYazi(0f, 1f, 0.4f);

            for (int i = 1; i <= satir.Length; i++)
            {
                yazi.maxVisibleCharacters = i;
                yield return new WaitForSeconds(harfSuresi);
            }

            yield return new WaitForSeconds(satirBeklemeSuresi);
            yield return FadeYazi(1f, 0f, 0.4f);
        }

        Kapat();
    }

    private IEnumerator FadeYazi(float from, float to, float sure)
    {
        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            yazi.alpha = Mathf.Lerp(from, to, t / sure);
            yield return null;
        }
        yazi.alpha = to;
    }
     private void Kapat()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
