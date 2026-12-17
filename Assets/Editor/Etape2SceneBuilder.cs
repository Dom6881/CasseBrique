using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

// (la refonte design #2 utilise les sprites importés RoundedWhite.png / Glow.png)

/// <summary>
/// Construit l'étape 2 du casse-brique dans SampleScene :
/// raquette, balle, grille de briques, GameManager + HUD, branchements physiques.
/// Lancer en batchmode :
/// Unity.exe -batchmode -quit -projectPath . -executeMethod Etape2SceneBuilder.Build
/// </summary>
public static class Etape2SceneBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    // Tailles
    private static readonly Vector2 PaddleSize = new Vector2(1.8f, 0.3f);
    private static readonly Vector2 BrickSize = new Vector2(2.18f, 0.57f);
    private const float BrickGap = 0.067f; // petite marge comme sur la maquette (coins arrondis)
    private const int BrickCols = 8;
    private const int BrickRows = 5;
    private const float BallDiameter = 0.33f;

    [MenuItem("CasseBrique/Build Etape 2 (raquette + balle + briques)")]
    public static void BuildMenu() => Build();

    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);

        // Idempotent : on supprime une éventuelle construction précédente.
        foreach (var n in new[] { "Raquette", "Balle", "Briques", "GameManager", "HUD" })
        {
            var existing = GameObject.Find(n);
            if (existing != null) Object.DestroyImmediate(existing);
        }

        // Le groupe "Murs" avait un offset (1.1, 0.4) : on le remet à zéro pour
        // des murs symétriques (faces intérieures à x = ±9.5, deathzone centrée).
        var murs = GameObject.Find("Murs");
        if (murs != null) murs.transform.localPosition = Vector3.zero;

        // --- Matériau physique rebondissant (perte d'énergie nulle) ---
        System.IO.Directory.CreateDirectory("Assets/Physics");
        var bouncy = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Physics/Bouncy.physicsMaterial2D");
        if (bouncy == null)
        {
            bouncy = new PhysicsMaterial2D("Bouncy") { bounciness = 1f, friction = 0f };
            AssetDatabase.CreateAsset(bouncy, "Assets/Physics/Bouncy.physicsMaterial2D");
        }

        // --- Sprites builtin persistants (blanc rectangulaire + cercle) ---
        var rectSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        var circleSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

        // Sprite blanc plein (pas de bordure 9-slice) pour que les briques se touchent visuellement.
        // On passe par un vrai PNG importe (pas un .asset Texture2D) pour etre sur que le build l'embarque.
        const string spritePath = "Assets/Sprites/White16.png";
        if (AssetDatabase.LoadAssetAtPath<Sprite>(spritePath) == null)
        {
            System.IO.Directory.CreateDirectory("Assets/Sprites");
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            System.IO.File.WriteAllBytes(spritePath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(spritePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16;
            importer.SaveAndReimport();
        }
        var plainSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (plainSprite == null)
        {
            Debug.LogError("Sprite blanc introuvable : " + spritePath);
            return;
        }

        // Sprites de la refonte design (issue #2) : coins arrondis + halo radial
        var roundedSprite = EnsureImportedSprite("Assets/Sprites/RoundedWhite.png", 64);
        var whiteSprite = EnsureImportedSprite("Assets/Sprites/White16.png", 16); // blanc pur pour les pastilles HUD
        var glowSprite = EnsureImportedSprite("Assets/Sprites/Glow.png", 128);

        // Fond sombre (maquette : #0b1026)
        var cam = Camera.main;
        if (cam != null) cam.backgroundColor = new Color32(24, 36, 80, 255); // #182450 stop haut dégradé maquette // fond v2 : #0b1830

        // Murs et deathzone : rebondissent / déclenchent
        var wallTexture = EnsureImportedSprite("Assets/Sprites/WallTexture.png", 64); // texture style A (issue #14), 64px = 1u
        // Tailles des murs en unités monde (1 tile = 1u avec PPU=64)
        var wallSizes = new Dictionary<string, Vector2> {
            { "MurHaut",   new Vector2(21f, 1f)  },
            { "MurGauche", new Vector2(1f, 14f)  },
            { "MurDroit",  new Vector2(1f, 14f)  },
        };
        // Positions Y des murs (caméra ortho 6 → écran de y=-6 à y=+6)
        // MurHaut: face inférieure à y=5.67 (visible en haut, comme maquette 20px/720px)
        var wallPosY = new Dictionary<string, float> {
            { "MurHaut",   6.17f },  // 5.67 + 0.5 (hauteur 1u)
            { "MurGauche", 0f },
            { "MurDroit",  0f },
        };
        foreach (var wallName in new[] { "MurHaut", "MurGauche", "MurDroit" })
        {
            var wall = GameObject.Find(wallName);
            if (wall == null) { Debug.LogError("Mur introuvable : " + wallName); continue; }
            var col = wall.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                col.sharedMaterial = bouncy;
                col.size = wallSizes[wallName]; // collider = taille réelle du mur (avant: dépendait du localScale)
            }
            // Repositionne le mur pour qu'il soit visible dans le champ caméra
            var wp = wall.transform.position;
            wall.transform.position = new Vector3(wp.x, wallPosY[wallName], wp.z);
            var sr = wall.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = wallTexture;
                sr.color = Color.white;
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = wallSizes[wallName]; // taille en unités monde → tiling propre
                wall.transform.localScale = Vector3.one; // neutralise l'ancien scale
            }
        }

        // A4: Liseré cyan #39d0ff α0.22 sur les faces intérieures des 3 murs (maquette refonte-v2)
        var lisereSprite = whiteSprite;
        foreach (var wallName in new[] { "MurHaut", "MurGauche", "MurDroit" })
        {
            var wall = GameObject.Find(wallName);
            if (wall == null) continue;
            var lis = new GameObject(wallName + "_Lisere");
            lis.transform.SetParent(wall.transform, false);
            var lsr = lis.AddComponent<SpriteRenderer>();
            lsr.sprite = lisereSprite;
            lsr.color = new Color32(57, 208, 255, 56); // #39d0ff α0.22
            lsr.sortingOrder = 5;
            lsr.drawMode = SpriteDrawMode.Tiled;
            if (wallName == "MurHaut") { lis.transform.localPosition = new Vector3(0, -0.48f, 0); lsr.size = new Vector2(21.34f, 0.05f); }
            else { lis.transform.localPosition = new Vector3(wallName == "MurGauche" ? 0.48f : -0.48f, 0, 0); lsr.size = new Vector2(0.05f, 12f); }
        }

        var deathZone = GameObject.Find("DeathZone");
        if (deathZone != null)
        {
            var dzCol = deathZone.GetComponent<BoxCollider2D>();
            if (dzCol != null) dzCol.isTrigger = true;
            if (deathZone.GetComponent<DeathZone>() == null) deathZone.AddComponent<DeathZone>();
            var dzSr = deathZone.GetComponent<SpriteRenderer>();
            if (dzSr != null) dzSr.color = new Color(1f, 0.36f, 0.36f, 0.4f); // ligne rouge discrète
        }

        // --- Raquette ---
        var paddle = CreateSprite("Raquette", roundedSprite, new Vector3(0f, -5f, 0f), PaddleSize,
            new Color32(90, 162, 255, 255)); // #5aa2ff stop haut dégradé maquette
        paddle.AddComponent<BoxCollider2D>();
        var paddleRb = paddle.AddComponent<Rigidbody2D>();
        paddleRb.bodyType = RigidbodyType2D.Kinematic;
        paddleRb.gravityScale = 0f;
        paddle.AddComponent<Paddle>();

        // --- Balle ---
        var ball = CreateSprite("Balle", circleSprite, new Vector3(0f, -4.2f, 0f),
            new Vector2(BallDiameter, BallDiameter), Color.white);
        var ballCol = ball.AddComponent<CircleCollider2D>();
        // Le rayon du collider est en unités locales : on le divise par l'échelle
        // pour obtenir un rayon monde = BallDiameter / 2 (le sprite fait 0.6, pas 3).
        ballCol.radius = (BallDiameter * 0.5f) / ball.transform.localScale.x;
        ballCol.sharedMaterial = bouncy;
        var ballRb = ball.AddComponent<Rigidbody2D>();
        ballRb.bodyType = RigidbodyType2D.Dynamic;
        ballRb.gravityScale = 0f;
        ballRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var ballCtrl = ball.AddComponent<Ball>();
        ballCtrl.paddle = paddle.transform;
        ballCtrl.stuckOffset = new Vector2(0f, PaddleSize.y * 0.5f + BallDiameter * 0.5f);

        // Halo lumineux autour de la balle (maquette : dégradé radial)
        var halo = new GameObject("Halo");
        halo.transform.SetParent(ball.transform, false);
        halo.transform.localPosition = Vector3.zero;
        halo.transform.localScale = new Vector3(0.5f, 0.5f, 1f); // halo réduit (maquette v2, résout #10)
        var haloSr = halo.AddComponent<SpriteRenderer>();
        haloSr.sprite = glowSprite;
        haloSr.color = new Color(1f, 1f, 1f, 0.55f); // cœur blanc #ffffff α0.55
        haloSr.sortingOrder = -1;

        // --- Briques : générées au runtime par LevelManager (niveaux, issue #4) ---

        // --- GameManager + LevelManager + HUD ---
        var gmGo = new GameObject("GameManager");
        var fx = gmGo.AddComponent<FxAssets>();
        fx.softTexture = glowSprite != null ? glowSprite.texture : null;
        var gm = gmGo.AddComponent<GameManager>();
        gm.ball = ballCtrl;
        var lm = gmGo.AddComponent<LevelManager>();
        lm.brickSprite = EnsureImportedSprite("Assets/Sprites/BrickShape.png", 64); // coins R=13px comme maquette (rx=7/34px)
        lm.digitSprites = new Sprite[10];
        for (int i = 0; i < 10; i++)
            lm.digitSprites[i] = EnsureImportedSprite($"Assets/Sprites/Digits/{i}.png", 32); // sprites chiffres pixel-perfect
        lm.ball = ballCtrl;

        var canvasGo = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Police embarquée dans le projet (Assets/Fonts) : les ressources builtin
        // (LegacyRuntime.ttf) ne sont PAS incluses dans les builds player.
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Inter-Regular.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        // HUD v2 — valeurs exactes maquette refonte-v2-visuel.svg panneau APRÈS (1280x720 -> canvas 1920x1080, x1.5)
        // Pastille 196x30@720p = 294x45@1080p, pos x=84 y=26@720p = offset (126,-39)@1080p
        gm.scoreText = CreateText(canvasGo.transform, whiteSprite, font, "ScoreText", "Score : 0", 27,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(183f, -61.5f), new Vector2(294f, 45f), new Vector2(0f, 0.5f), TextAnchor.MiddleLeft, withBackground: true, fontStyle: FontStyle.Bold, textColor: ColorUtility.TryParseHtmlString("#E8EEFC", out var colText) ? colText : Color.white);
        gm.livesText = CreateText(canvasGo.transform, whiteSprite, font, "LivesText", "Vies : 3", 27,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-183f, -61.5f), new Vector2(294f, 45f), new Vector2(1f, 0.5f), TextAnchor.MiddleRight, withBackground: true, fontStyle: FontStyle.Bold, textColor: ColorUtility.TryParseHtmlString("#E8EEFC", out var colText2) ? colText2 : Color.white);
        // Icônes: ★ x=102@720p -> 153@1080p, ♥ x=1178@720p -> 1767@1080p (depuis bord droit: 153)
        // Pastille score: x=84..280@720p = 126..420@1080p, centre y=41@720p = 61.5@1080p -> offset -61.5
        CreateText(canvasGo.transform, null, font, "ScoreIcon", "★", 22,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(153f, -61.5f), new Vector2(24f, 24f), new Vector2(0f, 0.5f), TextAnchor.MiddleLeft, withBackground: false, fontStyle: FontStyle.Bold, textColor: ColorUtility.TryParseHtmlString("#FFD166", out var colStar) ? colStar : Color.yellow);
        CreateText(canvasGo.transform, null, font, "LivesIcon", "♥", 22,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-153f, -61.5f), new Vector2(24f, 24f), new Vector2(1f, 0.5f), TextAnchor.MiddleRight, withBackground: false, fontStyle: FontStyle.Bold, textColor: ColorUtility.TryParseHtmlString("#FF6B81", out var colHeart) ? colHeart : Color.red);
        gm.messageText = CreateText(canvasGo.transform, roundedSprite, font, "MessageText", "", 48,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(1200f, 100f), new Vector2(0.5f, 0.5f), TextAnchor.MiddleCenter, withBackground: false, fontStyle: FontStyle.Bold, textColor: new Color32(234, 244, 255, 230)); // #eaf4ff α0.9 bold
        lm.messageText = gm.messageText;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Etape 2 construite : raquette, balle, " + (BrickCols * BrickRows) + " briques, HUD.");
    }

    /// <summary>Importe un PNG en sprite (type Sprite, PPU) s'il ne l'est pas déjà, et le charge.</summary>
    private static Sprite EnsureImportedSprite(string path, int ppu)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null && (importer.textureType != TextureImporterType.Sprite || Mathf.Abs(importer.spritePixelsPerUnit - ppu) > 0.01f))
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = ppu;
            importer.SaveAndReimport();
        }
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) Debug.LogError("Sprite introuvable : " + path);
        return s;
    }

    private static GameObject CreateSprite(string name, Sprite sprite, Vector3 pos, Vector2 size, Color color)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        // Le sprite builtin fait 1 unité : on scale pour obtenir la taille voulue.
        Vector2 spriteUnits = sprite.rect.size / sprite.pixelsPerUnit;
        go.transform.localScale = new Vector3(size.x / spriteUnits.x, size.y / spriteUnits.y, 1f);
        return go;
    }

    private static Text CreateText(Transform parent, Sprite pillSprite, Font font, string name, string content, int fontSize,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Vector2 pivot, TextAnchor alignment, bool withBackground = true, FontStyle fontStyle = FontStyle.Normal, Color? textColor = null)
    {
        // Pastille sombre derrière le texte (maquette v2 : 294×45, pos x=126 y=-39, #0e1830 α0.55)
        if (pillSprite != null && withBackground)
        {
            var bg = new GameObject(name + "Bg", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(parent, false);
            var brt = (RectTransform)bg.transform;
            brt.anchorMin = anchorMin;
            brt.anchorMax = anchorMax;
            // Position pastille = position maquette (x=84@720p=126@1080p, y=26@720p=39@1080p)
            // Score: (0,1) ancré → (126, -39) ; Vies: (1,1) ancré → (-126, -39)
            brt.anchoredPosition = new Vector2(anchoredPos.x > 0 ? 126f : -126f, -39f);
            brt.pivot = new Vector2(anchoredPos.x > 0 ? 0f : 1f, 1f);
            brt.sizeDelta = new Vector2(294f, 45f); // 196×30@720p × 1.5
            var img = bg.GetComponent<Image>();
            img.sprite = pillSprite; // sprite arrondi rx=15 (maquette)
            img.color = new Color32(14, 24, 48, 140); // #0e1830 α0.55 (maquette)
            img.type = Image.Type.Sliced;
            var outline = bg.AddComponent<Outline>();
            outline.effectColor = new Color32(255, 255, 255, 20); // blanc α0.08
            outline.effectDistance = new Vector2(1.5f, 1.5f);
        }

        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta; // indispensable : un RectTransform créé en code fait 0x0 sinon
        rt.pivot = pivot; // pivot dans le coin pour les textes ancrés aux bords, sinon ils débordent hors écran
        var text = go.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.color = textColor ?? Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }
}
