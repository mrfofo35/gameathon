using UnityEngine;
using UnityEngine.SceneManagement;

public class MagaraGirisi : MonoBehaviour
{
    public string sahneAdi = "MagaraIci";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            SceneManager.LoadScene(sahneAdi);
    }
}