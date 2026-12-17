# Rapport conjoint QA 🧪 / DA 🎨 — Conformité production vs maquette `issue-13-briques-multicoups.svg` (issue #13)

**Date :** 2026-12-17 · **Branche :** `main` @ `c4b7e0c` (revue conjointe avec `da-conformite-13` ; fix #63 teinte + fix #64 label TextMesh intégrés pendant la revue) · **Verdict global : ❌ NON CONFORME — 1 test ❌ (CA-16) + 1 écart de teinte (E2), corrections exactes ci-dessous**

## 1. Build local frais

```bash
./tools/build-and-test.sh   # scène régénérée + build Windows + DiagRunner
```

```
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod Etape2SceneBuilder.Build   → ✅ (log : SceneRegen.txt)
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod BuildPlayerScript.Build    → ✅ Build réussi : 134 807 289 octets en 00:00:07.8 — 0 erreur CS (log : BuildFinal.txt)
   Builds/CasseBrique.exe régénéré
```

## 2. Tests headless (DiagRunner — 16 scénarios)

```
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod DiagRunner.RunAll
→ 15 ✅ PASS / 1 ❌ FAIL — exit 1   (log : DiagFinal.txt)
```

| # | Scénario | Résultat |
|---|---|---|
| CA-1 | Scène SampleScene chargeable | ✅ |
| CA-2 | Raquette présente (Paddle + Collider2D) | ✅ |
| CA-3 | Balle présente (Ball + Rigidbody2D) | ✅ |
| CA-4 | 40 briques présentes | ✅ |
| CA-5 | GameManager présent | ✅ |
| CA-6 | HUD présent (score/vies/message) | ✅ |
| CA-7 | Murs + plafond (3 murs + plafond) | ✅ |
| CA-8 | DeathZone présente | ✅ |
| CA-9 | AddScore incrémente + HUD | ✅ |
| CA-10 | LoseLife décrémente les vies | ✅ |
| CA-11 | Toutes briques détruites → GAGNÉ | ✅ |
| CA-12 | Sprites embarqués (5 sprites) | ✅ |
| CA-13 | Police Inter embarquée | ✅ |
| CA-14 | Sprite briques = BrickShape.png (R=13 px) | ✅ |
| CA-15 | hitPoints entre 1 et 10 (issue #13) | ✅ |
| CA-16 | Chaque brique affiche son nombre de coups (label) | ❌ |

## 3. Méthode de comparaison

- Maquette : `docs/maquettes/issue-13-briques-multicoups.svg`, échelle **1 u = 60 px**, option D retenue (chiffre + teinte).
- Scène : `Assets/Scenes/SampleScene.unity` (caméra ortho size 6 → 12 u visibles, Canvas Scaler ref 1920×1080) ; les briques sont générées au runtime par `LevelManager.SpawnLevel()` (non sérialisées) → comparaison via code + sondes headless temporaires (40 briques inspectées : composants, texte, teinte mesurée `sr.color / baseColor` ; sondes supprimées après usage).

## 4. ✅ Conformités constatées

| Élément | Maquette #13 | Production (valeur exacte) | Résultat |
|---|---|---|---|
| Grille | 8 colonnes × 5 rangées = 40 briques | `cols=8`, `baseRows=5`, `level=1` → 40 briques (CA-4) | ✅ |
| Taille brique | 131×34 px = 2.18×0.57 u | `BrickSize = (2.18, 0.57)`, gap 0.067 u → pas 134.8 px | ✅ |
| Position rangée haute | y0 = 90 px du haut | `startY = 4.5f`, ortho 6 → (6−4.5)×60 = **90 px** | ✅ |
| Sprite brique | BrickShape.png 64×64, coins R=13 px | `brickSprite` = guid `b267df8d…` = `Assets/Sprites/BrickShape.png` (CA-14) | ✅ |
| Palette colonnes | #E84D4D #F29933 #F2D13D #59D966 #6680F2 #BF73F2 #F273B3 #73E6E6 | `RowColors` = (0.91,0.30,0.30) (0.95,0.60,0.20) (0.95,0.82,0.24) (0.35,0.85,0.40) (0.40,0.50,0.95) (0.75,0.45,0.95) (0.95,0.45,0.70) (0.45,0.90,0.90) → hex identiques | ✅ |
| hitPoints aléatoires 1–10 | plage du niveau, 1–10 max | `Random.Range(1, min(3+2·(niveau−1), 10)+1)` inclusif ; bornes 1–10 respectées (CA-15) ; distribution observée niveau 1 : 1→9 briques, 2→9, 3→22 | ✅ |
| Mise à jour à chaque impact | hits−1 → nouveau chiffre + nouvelle teinte | `OnCollisionEnter2D` → `hitPoints--` → `RefreshVisual()` (CA-1 issue #13) | ✅ |
| Label par brique (composant) | chiffre blanc centré + contour sombre | `HitsLabel` TextMesh + MeshRenderer présents **40/40**, + `HitsLabelOutline` (noir α0.45) | ✅ composant |
| Non-régression | aucun ❌ hors #13 | CA-1…CA-14 ✅, build 0 erreur CS | ✅ |

## 5. ❌ Écarts constatés (valeurs exactes)

| # | Élément | Maquette #13 | Production (mesuré) | Correction exacte |
|---|---|---|---|---|
| E1 | **Label : texte vide au spawn → CA-16 ❌** | chiffre = coups restants affiché sur chaque brique | `HitsLabel` TextMesh créé **sans police** (`font == null`) : lors du `RefreshVisual()` du spawn, une exception est levée dans le bloc de création et **avallée par le `catch` silencieux** → `label.text` reste `''` (mesuré : 0/40 textes corrects après `SpawnLevel` ; un appel manuel ultérieur pose le texte). Sans font, le TextMesh ne rend pas non plus en playmode → chiffres invisibles | Dans le bloc de création de `Brick.RefreshVisual()` : `label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");` (ou Inter via ref sérialisée) + `mr.material = label.font.material ;` — idem pour `label2`/`mr2` ; et logger l'exception au lieu de l'avaler. Maquette : Inter Bold 20 px blanc, contour #000 α0.45 |
| E2 | **Teinte : mauvais facteur effectif** | `f(h) = 0.5 + (h−1)/18` appliqué **directement** : 10→×1.0 (#E84D4D), 1→×0.5 (#742626) | code : `f` calculé conforme ✅ mais appliqué via `Color.Lerp(baseColor*0.5, baseColor, f)` → facteur effectif **0.5+0.5·f** : mesuré h=1 → ratio **0.750** (au lieu de 0.500), h=3 → **0.806** ; alpha également réduite (0.75) | `sr.color = baseColor * f;` à la place du `Lerp` |

## 6. Synthèse

- **Build frais : ✅** (0 erreur CS, `Builds/CasseBrique.exe` régénéré). **Tests headless : 15/16 ✅, 1 ❌ (CA-16).**
- Géométrie, grille, palette colonnes, sprite, distribution aléatoire des coups et mise à jour à chaque impact sont **conformes** à la maquette ; pas de régression sur CA-1…CA-14.
- **2 écarts restants, tous deux localisés dans `Brick.RefreshVisual()`** : E1 (label TextMesh sans police → texte vide, CA-16 ❌, chiffres non rendus) et E2 (teinte ×(0.5+0.5f) au lieu de ×f). Corrections exactes fournies ci-dessus — à intégrer **dans la même PR** selon la DoD §6, puis régénérer ce rapport qui doit afficher **0 ❌** avant merge.
