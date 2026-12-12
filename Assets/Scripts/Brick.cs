using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Brick : MonoBehaviour
{
    [Tooltip("Nombre de coups avant destruction")]
    public int hitPoints = 2;

    [Tooltip("Points rapportés à la destruction")]
    public int points = 10;

    private SpriteRenderer sr;

    void Awake()
    {
        // On garde une référence vers le SpriteRenderer pour changer sa couleur
        sr = GetComponent<SpriteRenderer>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Ball>() != null)
        {
            hitPoints--;
            if (hitPoints <= 0)
            {
                if (GameManager.Instance != null) GameManager.Instance.AddScore(points);
                SpawnBurst(sr.color); // particules de la couleur de la brique
                Sfx.Play(180f, 0.15f); // destruction : son grave
                Destroy(gameObject);
            }
            else
            {
                // Premier coup : la brique change de couleur (assombrie) + bip
                sr.color = Color.Lerp(sr.color, Color.gray, 0.5f);
                Sfx.Play(240f, 0.06f);
            }
        }
    }

    /// <summary>Explosion de particules de la couleur de la brique.</summary>
    private void SpawnBurst(Color color)
    {
        var go = new GameObject("Burst");
        go.transform.position = transform.position;
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startColor = color;
        main.startLifetime = 0.6f;
        main.startSpeed = 5f;
        main.startSize = 0.25f;
        main.gravityModifier = 0.5f;
        main.maxParticles = 30;

        // Taille décroissante pendant la vie de la particule
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 30) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(2f, 0.8f, 0.1f);

        // Texture "cercle dégradé" pour des particules douces (générée à la volée)
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material.mainTexture = GetSoftCircleTexture();

        ps.Play();
        Destroy(go, 1.5f); // nettoie le GameObject après la fin des particules
    }

    private static Texture2D softCircleTexture;

    private static Texture2D GetSoftCircleTexture()
    {
        if (softCircleTexture != null) return softCircleTexture;
        const int size = 64;
        softCircleTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x - size / 2f + 0.5f) / (size / 2f);
                float dy = (y - size / 2f + 0.5f) / (size / 2f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d); // dégradé radial
                pixels[y * size + x] = new Color(1f, 1f, 1f, a * a);
            }
        softCircleTexture.SetPixels(pixels);
        softCircleTexture.Apply();
        return softCircleTexture;
    }
}