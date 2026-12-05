using UnityEngine;

/// <summary>Kalp / kıvılcım gibi küçük efekt parçacıkları. HitEffects tarafından oluşturulur.</summary>
public class HitParticle : MonoBehaviour
{
    private Vector2 velocity;
    private float gravity;
    private float life;
    private float spin;
    private float timer;
    private bool shrink;
    private Vector3 baseScale;
    private Color baseColor;
    private SpriteRenderer sr;

    public static void Spawn(Sprite sprite, Vector3 position, Vector2 velocity, float gravity,
                             float life, float scale, Color color, float spin,
                             SpriteRenderer reference, bool shrink)
    {
        GameObject go = new GameObject("FX");
        go.transform.position = position;
        go.transform.localScale = Vector3.one * scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        if (reference != null)
        {
            sr.sortingLayerID = reference.sortingLayerID;
            sr.sortingOrder = reference.sortingOrder + 30;
        }
        else sr.sortingOrder = 150;

        HitParticle p = go.AddComponent<HitParticle>();
        p.sr = sr;
        p.velocity = velocity;
        p.gravity = gravity;
        p.life = Mathf.Max(0.05f, life);
        p.spin = spin;
        p.shrink = shrink;
        p.baseScale = go.transform.localScale;
        p.baseColor = color;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        timer += dt;

        velocity.y -= gravity * dt;
        transform.position += (Vector3)(velocity * dt);
        transform.Rotate(0f, 0f, spin * dt);

        float k = Mathf.Clamp01(timer / life);
        if (shrink)
        {
            transform.localScale = baseScale * (1f - k);
        }
        else
        {
            Color c = baseColor;
            c.a = baseColor.a * (1f - k * k * k);   // son anlarda hızla sönsün
            sr.color = c;
        }

        if (timer >= life) Destroy(gameObject);
    }
}