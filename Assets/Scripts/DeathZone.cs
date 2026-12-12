using UnityEngine;

/// <summary>
/// Zone de mort en bas de l'écran : la balle qui y entre fait perdre une vie.
/// </summary>
public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        var ball = other.GetComponent<Ball>();
        // On ignore la balle tant qu'elle est collée à la raquette (évite les triggers en boucle au reset).
        if (ball != null && !ball.IsStuck && GameManager.Instance != null)
            GameManager.Instance.LoseLife();
    }
}
