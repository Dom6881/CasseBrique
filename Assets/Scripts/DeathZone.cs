using UnityEngine;

/// <summary>
/// Zone de mort en bas de l'écran : la balle qui y entre fait perdre une vie.
/// </summary>
public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Ball>() != null && GameManager.Instance != null)
            GameManager.Instance.LoseLife();
    }
}
