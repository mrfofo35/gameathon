using UnityEngine;

public class TakipKamerasi : MonoBehaviour
{
    public Transform hedef;           // Takip edilecek karakter (Square)
    public float yumusaklik = 0.15f;  // Küçüldükçe daha hızlı takip eder
    public Vector3 mesafe = new Vector3(0f, 1.5f, -10f); // Z mutlaka -10 kalmalı

    Vector3 hiz = Vector3.zero;

    void LateUpdate()
    {
        if (hedef == null) return;

        Vector3 hedefPozisyon = hedef.position + mesafe;
        transform.position = Vector3.SmoothDamp(transform.position, hedefPozisyon, ref hiz, yumusaklik);
    }
}