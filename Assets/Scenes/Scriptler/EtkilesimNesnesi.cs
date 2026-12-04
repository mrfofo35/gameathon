using UnityEngine;
using UnityEngine.Events;

public class EtkilesimNesnesi : MonoBehaviour
{
    [Header("Görev / Etkileşim Ayarları")]
    public string gorevMesaji = "Etkileşime geçmek için E'ye bas";
    public UnityEvent etkilesimGerceklesti; // Inspector'dan ödül, kapı açma vb. bağlamak için
    
    private bool menzildeMi = false;

    void Update()
    {
        if (menzildeMi && (Input.GetKeyDown(KeyCode.E)))
        {
            etkilesimGerceklesti?.Invoke();
            // Görev tamamlandıktan sonra bu nesnenin tekrar tetiklenmesini istemiyorsan kapatabilirsin:
            // gameObject.SetActive(false); 
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            menzildeMi = true;
            Debug.Log(gorevMesaji); // Burayı UI Text ile ekrana yazdırabilirsin
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            menzildeMi = false;
        }
    }
}