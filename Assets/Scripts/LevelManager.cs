using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gestion des niveaux (issue #4) : génère la grille de briques du niveau courant,
/// passe au niveau suivant quand toutes les briques sont détruites,
/// avec difficulté progressive (plus de lignes, balle plus rapide).
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Références")]
    public Sprite brickSprite;
    public Sprite[] digitSprites; // 0-9, chargés depuis Assets/Sprites/Digits/
    public Ball ball;
    public Text messageText;

    [Header("Réglages")]
    public int level = 1;
    public int baseRows = 5;
    public int maxRows = 8;
    public int cols = 8;
    public float speedBonusPerLevel = 0.5f;
    public float maxBallSpeed = 14f;

    [Header("État")]
    public int remainingBricks; // compteur explicite (Destroy est différé : FindObjectsByType serait faux)

    private static readonly Vector2 BrickSize = new Vector2(2.18f, 0.57f);
    private const float BrickGap = 0.067f;
    private static readonly Color[] RowColors =
    {
        new Color(0.91f, 0.30f, 0.30f),   // rouge
        new Color(0.95f, 0.6f, 0.2f),   // orange
        new Color(0.95f, 0.82f, 0.24f),  // jaune
        new Color(0.35f, 0.85f, 0.4f),  // vert
        new Color(0.4f, 0.5f, 0.95f),   // bleu
        new Color(0.75f, 0.45f, 0.95f), // violet
        new Color(0.95f, 0.45f, 0.7f),  // rose
        new Color(0.45f, 0.9f, 0.9f),   // cyan
    };

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SpawnLevel();
    }

    /// <summary>Appelé quand il ne reste plus de briques : niveau suivant.</summary>
    public void NextLevel()
    {
        level++;
        ClearBricks();
        SpawnLevel();
        ball.speed = Mathf.Min(ball.speed + speedBonusPerLevel, maxBallSpeed);
        ball.StickToPaddle();
        if (messageText != null) messageText.text = $"Niveau {level} — Espace pour lancer";
        Sfx.Play(880f, 0.25f); // jingle de niveau
    }

    public void ClearBricks()
    {
        foreach (var b in FindObjectsByType<Brick>())
            Destroy(b.gameObject);
    }

    /// <summary>Appelé par chaque brique à sa destruction.</summary>
    public void BrickDestroyed()
    {
        remainingBricks--;
    }

    private void SpawnLevel()
    {
        int rows = Mathf.Min(baseRows + (level - 1), maxRows);
        var parent = new GameObject("Briques");
        float stepX = BrickSize.x + BrickGap;
        float stepY = BrickSize.y + BrickGap;
        float startX = -(cols - 1) * stepX * 0.5f;
        float startY = 4.5f;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                var pos = new Vector3(startX + col * stepX, startY - row * stepY, 0f);
                var go = new GameObject($"Brique_{row}_{col}");
                go.transform.SetParent(parent.transform, true);
                go.transform.position = pos;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = brickSprite;
                sr.color = RowColors[col % RowColors.Length]; // couleur par COLONNE (dégradé horizontal, conforme maquette)
                Vector2 spriteUnits = brickSprite.rect.size / brickSprite.pixelsPerUnit;
                go.transform.localScale = new Vector3(BrickSize.x / spriteUnits.x, BrickSize.y / spriteUnits.y, 1f);
                go.AddComponent<BoxCollider2D>();
                var brick = go.AddComponent<Brick>();
                brick.points = (rows - row) * 10;
                // Distribution aléatoire des coups selon le niveau (issue #13)
                // Niveau 1: 1-3, puis la plage s'élargit jusqu'à 1-10
                int maxHits = Mathf.Min(3 + (level - 1) * 2, 10);
                int minHits = 1;
                brick.hitPoints = Random.Range(minHits, maxHits + 1);
                brick.maxHitPoints = brick.hitPoints;
                brick.RefreshVisual();
            }
        }

        remainingBricks = rows * cols;

        if (messageText != null && level == 1)
            messageText.text = "Niveau 1 — Appuie sur Espace pour lancer";
    }
}
