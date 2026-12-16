using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Balle du casse-brique : posée sur la raquette au départ, lancée avec Espace.
/// Rebonds gérés par la physique 2D (matériau rebondissant), vitesse maintenue constante.
/// L'angle de rebond sur la raquette dépend du point d'impact.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Ball : MonoBehaviour
{
    [Tooltip("Vitesse constante de la balle (unités/s)")]
    public float speed = 8f;

    [Tooltip("Angle max de rebond sur la raquette (degrés)")]
    public float maxBounceAngle = 60f;

    [Tooltip("Composante verticale minimale (évite les trajectoires purement horizontales qui bloquent la balle)")]
    public float minVerticalSpeed = 2.5f;

    [Tooltip("Raquette de départ (la balle y est collée avant le lancement)")]
    public Transform paddle;

    [Tooltip("Décalage de la balle au-dessus de la raquette quand elle est collée")]
    public Vector2 stuckOffset = new Vector2(0f, 0.45f);

    private Rigidbody2D rb;
    private bool stuck = true;

    public bool IsStuck => stuck;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
    }

    void Start()
    {
        StickToPaddle();
    }

    void Update()
    {
        if (stuck)
        {
            // La balle collée suit la raquette en temps réel
            if (paddle != null)
                transform.position = (Vector2)paddle.position + stuckOffset;
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                Launch();
        }
    }

    void FixedUpdate()
    {
        if (stuck) return;
        // Vitesse constante + composante verticale minimale (anti-blocage horizontal)
        Vector2 v = rb.linearVelocity;
        if (v.sqrMagnitude > 0.01f)
        {
            v = v.normalized * speed;
            if (Mathf.Abs(v.y) < minVerticalSpeed)
            {
                v.y = (v.y >= 0f ? 1f : -1f) * minVerticalSpeed;
                v = v.normalized * speed;
            }
            rb.linearVelocity = v;
        }
    }

    /// <summary>Colle la balle sur la raquette et l'immobilise.</summary>
    public void StickToPaddle()
    {
        stuck = true;
        rb.linearVelocity = Vector2.zero;
        if (paddle != null)
            transform.position = (Vector2)paddle.position + stuckOffset;
    }

    /// <summary>Lance la balle vers le haut (légèrement aléatoire).</summary>
    public void Launch()
    {
        if (!stuck) return;
        stuck = false;
        Sfx.Play(440f, 0.1f); // son de lancement
        if (GameManager.Instance != null) GameManager.Instance.ClearMessage();
        float angle = Random.Range(-20f, 20f) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
        rb.linearVelocity = dir * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (stuck) return;

        var paddleCtrl = collision.collider.GetComponent<Paddle>();
        if (paddleCtrl != null)
        {
            Sfx.Play(300f); // rebond raquette : grave
            // Angle de rebond selon le point d'impact sur la raquette.
            float halfWidth = 1f;
            var box = collision.collider.GetComponent<BoxCollider2D>();
            if (box != null) halfWidth = box.size.x * 0.5f * collision.transform.lossyScale.x;

            float rel = Mathf.Clamp((transform.position.x - collision.transform.position.x) / halfWidth, -1f, 1f);
            float angle = rel * maxBounceAngle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)); // toujours vers le haut
            rb.linearVelocity = dir * speed;
        }
        else if (collision.collider.GetComponent<Brick>() == null)
        {
            Sfx.Play(700f); // rebond mur : aigu (les briques ont leur propre son)
        }
    }
}
