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
                Destroy(gameObject);
            }
            else
            {
                // Premier coup : la brique change de couleur (assombrie)
                sr.color = Color.Lerp(sr.color, Color.gray, 0.5f);
            }
        }
    }
}