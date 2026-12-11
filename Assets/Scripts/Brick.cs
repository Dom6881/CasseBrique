using UnityEngine;

/// <summary>
/// Brique destructible : disparaît au contact de la balle et rapporte des points.
/// </summary>
public class Brick : MonoBehaviour
{
    [Tooltip("Points rapportés par cette brique")]
    public int points = 10;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Ball>() != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.AddScore(points);
            Destroy(gameObject);
        }
    }
}
