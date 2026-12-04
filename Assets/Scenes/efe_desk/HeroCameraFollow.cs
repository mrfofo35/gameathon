using UnityEngine;

public class HeroCameraFollow : MonoBehaviour
{
    public Transform hedef;
    public float yumusaklik = 0.15f;
    public Vector3 mesafe = new Vector3(0f, 1.5f, -10f);

    [Header("Kamera Sınırları")]
    public bool sinirKullan = true;
    public float minX = -3.59f;  // Kameranın gidebileceği en sol nokta
    public float maxX = 25f;  // Kameranın gidebileceği en sağ nokta
    public float minY = 0f;   // Kameranın inebileceği en alt nokta
    public float maxY = 10f;  // Kameranın çıkabileceği en üst nokta

    Vector3 hiz = Vector3.zero;

    void LateUpdate()
    {
        if (hedef == null) return;

        Vector3 hedefPozisyon = hedef.position + mesafe;

        if (sinirKullan)
        {
            hedefPozisyon.x = Mathf.Clamp(hedefPozisyon.x, minX, maxX);
            hedefPozisyon.y = Mathf.Clamp(hedefPozisyon.y, minY, maxY);
        }

        transform.position = Vector3.SmoothDamp(transform.position, hedefPozisyon, ref hiz, yumusaklik);
    }
}