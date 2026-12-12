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
        // Le message de lancement est géré par LevelManager (niveau 1)
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Application.Quit(); // quitte le jeu (dans l'éditeur : quitte le mode Play)
        if (Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateHUD();

        if (LevelManager.Instance != null && LevelManager.Instance.remainingBricks <= 0)
            LevelManager.Instance.NextLevel(); // plus de briques -> niveau suivant (issue #4)
    }

    public void LoseLife()
    {
        lives--;
        UpdateHUD();
        ball.StickToPaddle(); // la balle retourne sur la raquette

        if (lives <= 0)
        {
            SetMessage($"PERDU ! Score : {score} — R pour rejouer");
            Sfx.Play(140f, 0.4f); // défaite : grave long
        }
        else
        {
            Sfx.Play(200f, 0.15f); // perte de vie : mi-grave
        }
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

    public void ClearMessage()
    {
        SetMessage("");
    }
}
