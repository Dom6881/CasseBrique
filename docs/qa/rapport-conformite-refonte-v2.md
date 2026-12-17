# Rapport conjoint QA 🧪 / DA 🎨 — Conformité production vs maquette `refonte-v2-visuel.svg`

**Date :** 2025-12-17 · **Branche :** état du working tree · **Verdict global : ⚠️ NON CONFORME (écarts visuels majeurs restants)**

## 1. Build local frais

```
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod BuildPlayerScript.Build
→ ✅ Build réussi : 134 798 149 octets en 00:00:04.1483810 — 0 erreur CS — exit 0
   log : Logs/qa-build-frais.log
```

## 2. Tests headless

```
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod DiagRunner.RunAll
→ 13 ✅ PASS / 0 ❌ FAIL — exit 0   (log : Logs/qa-diagrunner.log)
```

## 3. Méthode de comparaison

- Maquette : canvas 1280×720 px, **1 u = 60 px** (mur haut y=0..20 px, zone de jeu 12 u de haut).
- Scène : caméra ortho size 6 (12 u visibles), Canvas Scaler ref **1920×1080** → facteur **× 2/3** pour comparer en px maquette.
- Briques générées au runtime par `LevelManager.SpawnLevel()` (pas d'objets sérialisés).

## 4. ✅ Conformités constatées

| Élément | Maquette v2 | Scène / runtime | Résultat |
|---|---|---|---|
| Briques y0 | 90 px (1,5 u) | `startY = 4.5f` → (6−4,5)×60 = **90 px** | ✅ |
| Chevauchement HUD/briques | aucun (HUD finit à 56 px < 90 px) | HUD bas à **55 px**, briques à **90 px** | ✅ (problème 4 résolu) |
| Taille brique | 131×34 px | 2,18×0,57 u = **130,8×34,2 px** | ✅ |
| Pas briques | 135 / 38 px | step 2,247 / 0,637 u = **134,8 / 38,2 px** | ✅ |
| Grille | 8×5 | `cols=8`, `baseRows=5` | ✅ |
| Teintes briques (stop milieu) | #e84d4d, #f29a38, #f2d13d, #59d668, #6680f2 | `RowColors` = **(0.91,0.30,0.30), (0.95,0.6,0.2), (0.95,0.82,0.24), (0.35,0.85,0.4), (0.4,0.5,0.95)** | ✅ |
| Halo balle (issue #10) | r = 15 px, α 0,55 | scale 0,5 × sprite 0,96875 u → r = **14,5 px**, m_Color **{0.81, 0.91, 1, 0.55}** = #cfe8ff α0.55 | ✅ |
| Taille raquette | 108×18 px | scale **1,8×0,3 u** = 108×18 px | ✅ |
| Pos. raquette | y ≈ 652 px | y = −5 u → **660 px** du haut | ✅ |
| Largeur murs latéraux | 64 px | scale x = 1 u = 60 px (+liseré) | ✅ |
| Ligne mort | #ff5d5d α0.4 | DeathZone m_Color **{1, 0.36, 0.36, 0.4}** = #ff5d5d α0.4 | ✅ |
| Texte HUD | #e8eefc, 18 px | m_Color **{0.9098, 0.9333, 0.9882, 1}** = #e8eefc, m_FontSize 27 → **18 px** | ✅ |
| Icônes | ★ #ffd166 / ♥ #ff6b81, 15 px | **{1, 0.8196, 0.4, 1}** / **{1, 0.4196, 0.5059, 1}**, 22 → **14,7 px** | ✅ |
| Pos. icônes | x = 102 / 1178 px | 153 / −153 ref → **102 / 1178 px** | ✅ |
| Pos. textes | x = 122 / droite 1158 px | pos (183 / −183) → **122 / 1158 px** | ✅ |
| Message central | y = 400 px, 32 px | pos (0,−60), size 1200×100, font 48 → **y 400 px, 32 px** | ✅ |
| Police | Inter | `Inter-Regular.ttf` embarquée | ✅ |

## 5. ❌ Écarts constatés (valeurs exactes)

### MAJEURS

| # | Élément | Maquette v2 | Scène (valeur exacte) | Écart |
|---|---|---|---|---|
| E1 | **Fond** | dégradé 3 stops #182450 → #111a3c (55 %) → #0b1026 + vignette radiale α0.32 + trame points α0.04 | Camera `m_BackGroundColor: {r: 0.043, g: 0.063, b: 0.149, a: 1}` = **#0b1026 uni** (seul le stop bas), aucune vignette, aucune trame | fond plat, profondeur perdue (problème 5 non résolu) |
| E2 | **Liseré cyan des murs** | 3 px #39d0ff **α0.22** sur les 3 murs | **aucun objet liseré dans la scène** (ni α0.22 ni l'ancien α0.9 5 px) | liseré totalement absent |
| E3 | **Pastilles HUD — opacité** | #0e1830 **α0.55** | `ScoreTextBg` / `LivesTextBg` m_Color **{r: 0.0549, g: 0.0941, b: 0.1882, a: 1}** = #0e1830 **α1** | pastilles opaques au lieu de translucides |
| E4 | **Pastilles HUD — position/taille gauche** | x 84..280, y 26..56, **196×30 px** | pos (183,−61.5) size **288×42** ref → **x 122..314, y 27..55, 192×28 px** | décalée de **+38 px** en x, **−4 px** en largeur, −2 px en hauteur |
| E5 | **Pastilles HUD — position droite** | x 1000..1196, 196×30 px | pos (−183,−61.5) size 288×42 → **966..1158, 192×28 px** | décalée de **−34 px**, −4 px en largeur |
| E6 | **Icônes hors des pastilles** | ★ dans 84..280, ♥ dans 1000..1196 | icônes à **102..118** et **1162..1178**, pastilles à **122..314** et **966..1158** | icône **20 px à l'extérieur** de chaque pastille (bg commence à 122 / finit à 1158) |

### MINEURS

| # | Élément | Maquette v2 | Scène | Écart |
|---|---|---|---|---|
| E7 | Liseré pastille | stroke blanc α0.08, 1 px | aucun (Image sans contour) | absent |
| E8 | Murs — rendu | dégradé #22335c→#16223f, plafond 20 px | m_Color **{0.13, 0.2, 0.36, 1}** = #22335c plat, plafond scale y = **1 u = 60 px** | plat + plafond **3× trop épais** (60 vs 20 px) |
| E9 | Raquette — rendu | dégradé #5aa2ff→#2f6fe0 + reflet blanc haut α0.25 + ombre blur6 α0.35 | m_Color **{0.36, 0.64, 1, 1}** = #5aa2ff plat | pas de dégradé, pas de reflet, pas d'ombre |
| E10 | Briques — rendu | ombre portée (offset 3 px, blur 3, α0.35) + dégradé clair→foncé + reflet haut α0.28 | `SpriteRenderer.color` uni par ligne | briques plates (volume absent) |
| E11 | Cœur de balle | r = 10 px | scale 1,5 × sprite 0,2 u → r = **9 px** | −1 px |
| E12 | Message central | #eaf4ff α0.9 | m_Color **{1, 1, 1, 1}** blanc pur α1 | teinte/alpha légèrement différente |

## 6. Synthèse

- **Build & tests : 100 % verts** (build OK, 13/13 tests PASS).
- **Conformité visuelle : partielle.** La structure est conforme (géométrie briques, HUD non chevauchant, halo réduit #10, tailles raquette/briques, palette de base), mais **6 écarts majeurs** restent côté rendu : fond uni au lieu du dégradé+vignette+trame, liseré cyan absent, pastilles HUD opaques et décalées avec icônes hors pastille, et les effets de profondeur (dégradés murs/raquette/briques, ombres, reflets, liserés) non implémentés.
- **Recommandation DA/QA :** à valider côté DA que les écarts E1–E6 sont des choix d'implémentation acceptables (limites SpriteRenderer/UI Image sans shader custom) ou à corriger avant release.
