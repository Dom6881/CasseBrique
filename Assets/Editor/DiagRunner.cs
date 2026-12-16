using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Harnais de tests headless (QA) — CasseBrique.
/// Lancer en batchmode :
/// Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod DiagRunner.RunAll
///
/// Produit un rapport ✅ PASS / ❌ FAIL par scénario dans les logs Unity.
/// Code de sortie : 0 si tout passe, 1 sinon.
/// </summary>
public static class DiagRunner
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    private static int _passCount;
    private static int _failCount;
    private static readonly List<string> Failures = new List<string>();

    [MenuItem("CasseBrique/QA/Run DiagRunner (headless)")]
    public static void RunAllMenu() => RunAll();

    public static void RunAll()
    {
        _passCount = 0;
        _failCount = 0;
        Failures.Clear();

        Debug.Log("[DiagRunner] === DÉBUT DES TESTS HEADLESS ===");

        // 1. La scène s'ouvre et contient les objets essentiels
        Test("CA-1 Scène SampleScene chargeable", TestSceneLoads);
        Test("CA-2 Raquette présente avec Paddle + Collider2D", TestPaddleExists);
        Test("CA-3 Balle présente avec Ball + Rigidbody2D", TestBallExists);
        Test("CA-4 40 briques présentes", TestBricksCount);
        Test("CA-5 GameManager présent", TestGameManagerExists);
        Test("CA-6 HUD présent (score/vies/message)", TestHUDExists);
        Test("CA-7 Murs et plafond présents (3 murs + plafond)", TestWallsExist);
        Test("CA-8 DeathZone présente", TestDeathZoneExists);

        // 2. Logique GameManager (simulation sans playmode)
        Test("CA-9 AddScore incrémente le score et met à jour le HUD", TestAddScore);
        Test("CA-10 LoseLife décrémente les vies", TestLoseLife);
        Test("CA-11 Toutes les briques détruites = message GAGNÉ", TestWinCondition);

        // 3. Build player (vérification statique)
        Test("CA-12 Sprites embarqués (White16, RoundedWhite, Glow)", TestSpritesExist);
        Test("CA-13 Police Inter embarquée", TestFontExists);

        Debug.Log("[DiagRunner] === FIN DES TESTS HEADLESS ===");
        Debug.Log("[DiagRunner] Résultat : " + _passCount + " ✅ PASS / " + _failCount + " ❌ FAIL");

        if (Failures.Count > 0)
        {
            Debug.Log("[DiagRunner] Échecs :");
            foreach (var f in Failures) Debug.Log("  ❌ " + f);
        }

        EditorApplication.Exit(_failCount > 0 ? 1 : 0);
    }

    // --- Infrastructure de test ---

    private static void Test(string name, Func<bool> test)
    {
        bool ok;
        try { ok = test(); }
        catch (Exception e)
        {
            ok = false;
            Debug.Log("[DiagRunner] ❌ " + name + " — EXCEPTION: " + e.Message);
        }

        if (ok)
        {
            _passCount++;
            Debug.Log("[DiagRunner] ✅ " + name);
        }
        else
        {
            _failCount++;
            Failures.Add(name);
            Debug.Log("[DiagRunner] ❌ " + name);
        }
    }

    private static Scene OpenScene()
    {
        return EditorSceneManager.OpenScene(ScenePath);
    }

    // --- Scénarios ---

    private static bool TestSceneLoads()
    {
        var scene = OpenScene();
        return scene.IsValid() && scene.isLoaded;
    }

    private static bool TestPaddleExists()
    {
        var go = GameObject.Find("Raquette");
        return go != null && go.GetComponent<Paddle>() != null && go.GetComponent<Collider2D>() != null;
    }

    private static bool TestBallExists()
    {
        var go = GameObject.Find("Balle");
        return go != null && go.GetComponent<Ball>() != null && go.GetComponent<Rigidbody2D>() != null;
    }

    private static bool TestBricksCount()
    {
        // Les briques sont générées par LevelManager au Start : on le déclenche manuellement
        var lm = UnityEngine.Object.FindObjectsByType<LevelManager>();
        if (lm.Length > 0)
        {
            // Générer le niveau si pas encore fait
            var remaining = lm[0].remainingBricks;
            if (remaining == 0 || UnityEngine.Object.FindObjectsByType<Brick>().Length == 0)
            {
                // Appeler la génération via réflexion ou méthode publique si disponible
                var method = typeof(LevelManager).GetMethod("SpawnLevel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                method?.Invoke(lm[0], null);
            }
        }
        var bricks = UnityEngine.Object.FindObjectsByType<Brick>();
        return bricks.Length == 40;
    }

    private static bool TestGameManagerExists()
    {
        return GameObject.Find("GameManager")?.GetComponent<GameManager>() != null;
    }

    private static bool TestHUDExists()
    {
        var gm = GameObject.Find("GameManager")?.GetComponent<GameManager>();
        return gm != null && gm.scoreText != null && gm.livesText != null && gm.messageText != null;
    }

    private static bool TestWallsExist()
    {
        // 3 murs (gauche, droite, haut/plafond) — objets avec tag ou nommur
        int wallCount = 0;
        foreach (var col in UnityEngine.Object.FindObjectsByType<Collider2D>())
        {
            if (col.gameObject.name.Contains("Mur") || col.gameObject.name.Contains("Plafond"))
                wallCount++;
        }
        return wallCount >= 3;
    }

    private static bool TestDeathZoneExists()
    {
        return GameObject.Find("DeathZone")?.GetComponent<DeathZone>() != null;
    }

    private static bool TestAddScore()
    {
        var gm = GameObject.Find("GameManager")?.GetComponent<GameManager>();
        if (gm == null) return false;
        int before = gm.score;
        gm.AddScore(10);
        return gm.score == before + 10 && gm.scoreText != null && gm.scoreText.text.Contains((before + 10).ToString());
    }

    private static bool TestLoseLife()
    {
        var gm = GameObject.Find("GameManager")?.GetComponent<GameManager>();
        if (gm == null) return false;
        // LoseLife appelle ball.StickToPaddle() — il faut une balle avec un Ball
        if (gm.ball == null)
        {
            var ballGo = GameObject.Find("Balle");
            if (ballGo != null) gm.ball = ballGo.GetComponent<Ball>();
        }
        if (gm.ball == null)
        {
            var fakeBall = new GameObject("FakeBall");
            fakeBall.AddComponent<Rigidbody2D>();
            gm.ball = fakeBall.AddComponent<Ball>();
        }
        int before = gm.lives;
        try { gm.LoseLife(); } catch (System.Exception e) { Debug.Log("[DiagRunner] CA-10 exception: " + e.Message); return false; }
        Debug.Log("[DiagRunner] CA-10 debug: lives=" + gm.lives + " before=" + before + " text=" + (gm.livesText?.text ?? "null"));
        return gm.lives == before - 1;
    }

    private static bool TestWinCondition()
    {
        var gm = GameObject.Find("GameManager")?.GetComponent<GameManager>();
        if (gm == null) return false;
        // S'assurer que LevelManager a généré les briques
        var lm = UnityEngine.Object.FindObjectsByType<LevelManager>();
        if (lm.Length > 0 && UnityEngine.Object.FindObjectsByType<Brick>().Length == 0)
        {
            var method = typeof(LevelManager).GetMethod("SpawnLevel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            method?.Invoke(lm[0], null);
        }
        // Détruire toutes les briques et remettre le compteur à 0
        foreach (var brick in UnityEngine.Object.FindObjectsByType<Brick>())
            UnityEngine.Object.DestroyImmediate(brick.gameObject);
        if (lm.Length > 0) lm[0].remainingBricks = 0;
        gm.AddScore(0); // déclenche la vérification de victoire/niveau suivant
        return gm.messageText != null && (gm.messageText.text.Contains("GAGNÉ") || gm.messageText.text.Contains("Niveau"));
    }

    private static bool TestSpritesExist()
    {
        string[] sprites = { "White16", "RoundedWhite", "Glow" };
        foreach (var s in sprites)
        {
            var sprite = Resources.Load<Sprite>(s);
            if (sprite == null)
            {
                // Essayer via AssetDatabase (les sprites sont dans Assets/Sprites/)
                var path = "Assets/Sprites/" + s + ".png";
                sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null) return false;
            }
        }
        return true;
    }

    private static bool TestFontExists()
    {
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Inter-Regular.ttf");
        return font != null;
    }
}
