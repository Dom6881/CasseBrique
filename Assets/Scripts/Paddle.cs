using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Raquette du casse-brique : se déplace horizontalement au clavier (flèches ou Q/D),
/// déplacée via le Rigidbody2D (kinematic) pour des collisions propres avec la balle.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Paddle : MonoBehaviour
{
    [Tooltip("Vitesse horizontale de la raquette (unités/s)")]
    public float speed = 12f;

    [Tooltip("Bornes de déplacement (les murs intérieurs sont à x = ±9.5)")]
    public float minX = -8.5f;
    public float maxX = 8.5f;

    private Rigidbody2D rb;
    private float moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        moveInput = 0f;
        if (kb.leftArrowKey.isPressed || kb.qKey.isPressed) moveInput -= 1f;
        if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) moveInput += 1f;
    }

    void FixedUpdate()
    {
        float x = Mathf.Clamp(rb.position.x + moveInput * speed * Time.fixedDeltaTime, minX, maxX);
        rb.MovePosition(new Vector2(x, rb.position.y));
    }
}
