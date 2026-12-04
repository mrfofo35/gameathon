using UnityEngine;

public class HeroCameraFollow : MonoBehaviour
{
    [Header("Temel Takip Ayarları")]
    public Transform hedef; 
    public float yumusaklik = 0.15f;
    public Vector3 mesafe = new Vector3(0f, 1.5f, -10f);

    [Header("Yürüme Sallantısı (Head Bob)")]
    public bool yurumeSallantisiAktif = true;
    public float sallantiHizi = 12f;
    public float sallantiMiktari = 0.08f;

    [Header("Dinamik Zoom (Hızlanınca Uzaklaşma)")]
    public bool dinamikZoomAktif = false; // AŞIRI ZOOM YAPIYORSA BURAYI 'false' YAPABİLİRSİN!
    public float hareketKameraBoyutu = 5.4f;  
    public float zoomHizi = 4f;

    [Header("Kamera Sınırları")]
    public bool sinirKullan = true;
    public float minX = -3.59f;
    public float maxX = 25f;
    public float minY = 0f;
    public float maxY = 10f;

    private Vector3 hiz = Vector3.zero;
    private Rigidbody2D hedefRb;
    private Camera cam;
    private float normalKameraBoyutu = 5f;
    private float sallantiZamanlayici = 0f;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam != null)
        {
            // Kameranın Unity Inspector'da o an ne boyuttaca onu baz alır
            normalKameraBoyutu = cam.orthographicSize;
        }

        if (hedef == null)
        {
            GameObject bulunanHero = GameObject.Find("hero");
            if (bulunanHero != null) hedef = bulunanHero.transform;
        }

        if (hedef != null)
        {
            hedefRb = hedef.GetComponent<Rigidbody2D>();
        }
    }

    void LateUpdate()
    {
        if (hedef == null) return;

        float karakterHizi = 0f;
        if (hedefRb != null)
        {
            karakterHizi = Mathf.Abs(hedefRb.linearVelocity.x);
        }

        Vector3 sallantiOfseti = Vector3.zero;
        if (yurumeSallantisiAktif && karakterHizi > 0.1f && Mathf.Abs(hedefRb.linearVelocity.y) < 0.1f)
        {
            sallantiZamanlayici += Time.deltaTime * sallantiHizi;
            float dikeySallanti = Mathf.Sin(sallantiZamanlayici) * sallantiMiktari;
            float yataySallanti = Mathf.Cos(sallantiZamanlayici * 0.5f) * (sallantiMiktari * 0.5f);
            sallantiOfseti = new Vector3(yataySallanti, dikeySallanti, 0f);
        }
        else
        {
            sallantiZamanlayici = 0f;
        }

        Vector3 hedefPozisyon = hedef.position + mesafe + sallantiOfseti;

        if (sinirKullan)
        {
            hedefPozisyon.x = Mathf.Clamp(hedefPozisyon.x, minX, maxX);
            hedefPozisyon.y = Mathf.Clamp(hedefPozisyon.y, minY, maxY);
        }

        transform.position = Vector3.SmoothDamp(transform.position, hedefPozisyon, ref hiz, yumusaklik);

        // Dinamik zoom kontrolü
        if (dinamikZoomAktif && cam != null && cam.orthographic)
        {
            float hedefZoom = (karakterHizi > 0.5f) ? hareketKameraBoyutu : normalKameraBoyutu;
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, hedefZoom, Time.deltaTime * zoomHizi);
        }
        else if (!dinamikZoomAktif && cam != null && cam.orthographic)
        {
            // Eğer zoom istemiyorsan kamerayı orijinal boyutunda sabit tutar
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, normalKameraBoyutu, Time.deltaTime * zoomHizi);
        }
    }

    public void SinirlariGuncelle(float yeniMinX, float yeniMaxX, float yeniMinY, float yeniMaxY)
    {
        minX = yeniMinX;
        maxX = yeniMaxX;
        minY = yeniMinY;
        maxY = yeniMaxY;
    }
}