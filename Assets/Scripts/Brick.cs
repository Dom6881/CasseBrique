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
                if (LevelManager.Instance != null) LevelManager.Instance.BrickDestroyed();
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

    /// <summary>Explosion de particules multi-couleurs (couleur brique ↔ blanc), texture douce.</summary>
    private void SpawnBurst(Color color)
    {
        var go = new GameObject("Burst");
        go.transform.position = transform.position;
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = 0.7f;
        main.startSpeed = 6f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.38f); // tailles variées
        main.gravityModifier = 0.4f;
        main.maxParticles = 60;
        // Multi-couleur : chaque particule démarre entre la couleur de la brique et le blanc
        main.startColor = new ParticleSystem.MinMaxGradient(Color.white, color);

        // Fondu en fin de vie (alpha 1 -> 0)
        var colOverLifetime = ps.colorOverLifetime;
        colOverLifetime.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(color, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
        colOverLifetime.color = grad;

        // Taille décroissante pendant la vie de la particule
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 45) }); // 45 particules en un éclair

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(1.6f, 0.6f, 0.1f);

        // Texture douce (cercle dégradé) via FxAssets (assignée dans la scène, donc OK en build)
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (FxAssets.Instance != null && FxAssets.Instance.softTexture != null)
            renderer.material.mainTexture = FxAssets.Instance.softTexture;

        ps.Play();
        Destroy(go, 2f); // nettoie le GameObject après la fin des particules
    }
}