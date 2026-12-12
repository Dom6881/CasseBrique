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
        SetMessage("Appuie sur Espace pour lancer");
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

        if (FindObjectsByType<Brick>(FindObjectsSortMode.None).Length == 0)
        {
            SetMessage("GAGNÉ ! Appuie sur R pour rejouer");
            Sfx.Play(880f, 0.3f); // victoire : aigu
        }
    }

    public void LoseLife()
    {
        lives--;
        UpdateHUD();
        ball.StickToPaddle(); // la balle retourne sur la raquette

        if (lives <= 0)
        {
            SetMessage("PERDU ! Appuie sur R pour rejouer");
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
