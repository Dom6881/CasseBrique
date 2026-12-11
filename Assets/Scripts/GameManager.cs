using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Gestionnaire de partie : score, vies, HUD, fin de partie, relance (touche R).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("État de la partie")]
    public int score = 0;
    public int lives = 3;

    [Header("Références")]
    public Ball ball;
    public Text scoreText;
    public Text livesText;
    public Text messageText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateHUD();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateHUD();

        if (FindObjectsByType<Brick>(FindObjectsSortMode.None).Length == 0)
            SetMessage("GAGNÉ ! Appuie sur R pour rejouer");
    }

    public void LoseLife()
    {
        lives--;
        UpdateHUD();
        ball.StickToPaddle(); // la balle retourne sur la raquette

        if (lives <= 0)
            SetMessage("PERDU ! Appuie sur R pour rejouer");
    }

    public void Restart()
    {
        // Recharge la scène : score, vies et briques remis à zéro.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdateHUD()
    {
        if (scoreText != null) scoreText.text = "Score : " + score;
        if (livesText != null) livesText.text = "Vies : " + lives;
    }

    private void SetMessage(string msg)
    {
        if (messageText != null) messageText.text = msg;
    }
}
