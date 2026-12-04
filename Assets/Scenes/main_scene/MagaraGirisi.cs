using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MagaraGirisi : MonoBehaviour
{
    public string sahneAdi = "MagaraIci";
    public GameObject soruPaneli;
    public TMP_Text soruYazisi;

    bool yakinda;

    void Start() => soruPaneli.SetActive(false);

    void Update()
    {
        if (!yakinda) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (soruPaneli.activeSelf)
            {
                SceneManager.LoadScene(sahneAdi);
            }
            else
            {
                soruYazisi.text = "Mağaraya girilsin mi?\n[E] Evet    [Q] Hayır";
                soruPaneli.SetActive(true);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            soruPaneli.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) yakinda = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        yakinda = false;
        soruPaneli.SetActive(false);
    }
}