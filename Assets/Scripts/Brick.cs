using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Brick : MonoBehaviour
{
    [Tooltip("Nombre de coups restants avant destruction")]
    public int hitPoints = 2;

    [Tooltip("Nombre de coups max au départ (pour la teinte)")]
    public int maxHitPoints = 2;

    [Tooltip("Points rapportés à la destruction")]
    public int points = 10;

    private SpriteRenderer sr;
    private UnityEngine.UI.Text label; // chiffre des coups restants (option D maquette #13)
    private Color baseColor; // couleur de colonne (arc-en-ciel)

    void Awake()
    {
        // On garde une référence vers le SpriteRenderer pour changer sa couleur
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    /// <summary>Crée le label Text (chiffre) enfant de la brique et met à jour visuel (option D : chiffre + teinte).</summary>
    public void RefreshVisual()
    {
        try
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            if (baseColor == default(Color)) baseColor = sr.color;

            // Teinte : facteur linéaire f(h) = 0.5 + (h-1)/18  (10→1.0, 1→0.5) selon maquette #13
            float f = maxHitPoints > 1 ? 0.5f + (hitPoints - 1f) / (maxHitPoints - 1f) * 0.5f : 1f;
            f = Mathf.Clamp(f, 0.5f, 1f);
            sr.color = Color.Lerp(baseColor * 0.5f, baseColor, f);

            // Chiffre centré (créé lazily)
            if (label == null)
            {
                var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font == null) return;
                var go = new GameObject("HitsLabel");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = Vector3.zero;
                go.transform.localScale = Vector3.one * 0.02f;
                var rt = go.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(50f, 20f);
                label = go.AddComponent<UnityEngine.UI.Text>();
                label.font = font;
                label.fontSize = 18;
                label.fontStyle = FontStyle.Bold;
                label.alignment = TextAnchor.MiddleCenter;
                label.color = Color.white;
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                label.verticalOverflow = VerticalWrapMode.Overflow;
                var outline = go.AddComponent<UnityEngine.UI.Outline>();
                outline.effectColor = new Color(0f, 0f, 0f, 0.45f);
                outline.effectDistance = new Vector2(1.5f, 1.5f);
            }
            label.text = hitPoints.ToString();
        }
        catch (System.Exception) { /* batchmode: ignore */ }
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
                SpawnBurst(baseColor); // particules de la couleur de la brique
                Sfx.Play(180f, 0.15f); // destruction : son grave
                Destroy(gameObject);
            }
            else
            {
                RefreshVisual(); // met à jour chiffre + teinte à chaque impact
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