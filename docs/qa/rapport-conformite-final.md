# Rapport de conformité FINAL 🧪/🎨 — Maquettes validées vs Production (main @ 3045bad)

**Date :** 2026-12-17 · **Portée :** revue DA après application des règles SPEC TECHNIQUE (`.vibe/agents/dev.toml` §SPEC TECHNIQUE : valeurs maquette appliquées à la lettre, sans interprétation) · **Règle métier :** aucun `.cs` modifié par le DA — les corrections sont fournies en code exact pour le dev.

**Maquettes de référence validées comparées :**
1. `docs/maquettes/refonte-v2-visuel.svg` (refonte globale — panneau APRÈS + panneau SPEC)
2. `docs/maquettes/issue-13-briques-multicoups.svg` (option D : chiffre + teinte)
3. `docs/maquettes/issue-14-texture-murs.svg` (style A)
4. `docs/maquettes/issue-30-hud-lisibilite.svg` (HUD — voir conflit §4)

**Méthode de comparaison (conversions exactes) :**
- Maquette 1280×720 px, **1 u = 60 px** ; caméra ortho size 6 → 12 u visibles = 720 px.
- Canvas HUD ref **1920×1080** → facteur **×1,5** maquette→canvas, **×2/3** canvas→maquette.
- Scène lue dans `Assets/Scenes/SampleScene.unity` (valeurs sérialisées exactes) + code `Assets/Scripts/*.cs` + pixels des PNG décodés (`Assets/Sprites/*.png`).

**Verdict global : ❌ NON CONFORME — 10 ❌ (dont 1 critique : le code ne compile plus), 14 ✅.**

> ⚠️ **Blocage critique :** `Assets/Scripts/Brick.cs` lignes 48 et 63 — `error CS0841: Cannot use local variable 'mr'/'mr2' before it is declared` (log `SceneRegen.txt`, 2026-12-17 02:16, après le commit `c5f09f2` « fix E1/E2 »). Le dernier build vert (`BuildFinal.txt`, 02:07) est antérieur à ce commit. **La production actuelle ne compile pas.**

---

## 1. Tableau de conformité (valeurs exactes)

### A. Refonte globale — `refonte-v2-visuel.svg`

| # | Élément | Spec maquette (valeur exacte) | Production (valeur exacte) | ✅/❌ | Correction exacte (code à écrire) |
|---|---|---|---|---|---|
| A1 | Fond scène | Dégradé vertical 3 stops `#182450` → `#111a3c` (offset 0,55) → `#0b1026` | `Camera.m_BackGroundColor = {0.043, 0.063, 0.149, 1}` = `#0b1026` **uni** (seul le stop bas) | ❌ | Fond plein écran derrière tout : `var fond = CreateSprite("Fond", plainSprite, new Vector3(0,0,-1), new Vector2(21.34f, 12f), Color.white); fond.GetComponent<SpriteRenderer>().sortingOrder = -100;` + Material shader dégradé 3 stops (#182450/#111a3c@0.55/#0b1026), ou à défaut `cam.backgroundColor = new Color(0.094f, 0.141f, 0.314f)` (#182450, stop haut) — mais le dégradé complet exige un shader |
| A2 | Vignette | Radiale cx 0,5 cy 0,45 r 0,85 : `#000` α0 → α0 (0,7) → **α0,32** (1) | Absente | ❌ | Même plan "Fond" : second sprite `Glow`-like inversé ou shader vignette `alpha = 0.32 * smoothstep(0.7, 1.0, dist)` |
| A3 | Trame de points | Pattern 48×48 px : cercle r=1,1 `#fff` α0,045 en (3,3) + r=0,8 α0,03 en (27,27) | Absente | ❌ | Tile 48×48 (PPU 48) en `SpriteDrawMode.Tiled` sur plan 21,34×12 u, sortingOrder -99, ou baked dans le PNG de fond |
| A4 | Liseré cyan murs | 3 px `#39d0ff` **α0,22** sur les 3 murs (x=64, x=1213, y=17) | **Aucun GameObject liseré dans la scène** | ❌ | 3 sprites `White16` enfants de chaque mur : G/D `size (0.05f, 12f)` pos x = ±9.525, y=0 ; Haut `size (21.34f, 0.05f)` pos y = 5.975 ; `sr.color = new Color32(57, 208, 255, 56)` (#39d0ff α0.22) |
| A5 | Murs — texture | Style A (issue #14) : tile 64×64, base `#22335c`, lignes `#141f3a` h=2 tous les 16 px, reflet `#3a5185` α0,55 h=1, joints verticaux décalés 1 rangée/2 | `WallTexture.png` 64×64 PPU 64, `drawMode=Tiled`, pixels mesurés : base (34,51,92)=`#22335c` ✅, lignes (20,31,58)=`#141f3a` ✅, reflet (47,67,114)=`#3a5185`α0,55 sur base ✅, joints décalés ✅ | ✅ | — (tile rendue à 1 u = 60 px vs 64 px maquette : écart prévu et accepté par la maquette elle-même, note bas de panneau issue-14) |
| A6 | Murs — géométrie | Plafond 20 px visible ; murs latéraux 64 px (≈1 u) | `MurHaut` pos y=6,17, size 21×1 → visible (6−5,67)×60 = **20 px** ✅ ; `MurGauche/Droit` size 1×14 à x=±10 ✅ | ✅ | — |
| A7 | Raquette — taille/pos | 108×18 px (1,8×0,3 u), rx=9, y≈652 px, centre x=640 | scale 1,8×0,3 u = **108×18 px** ✅, pos y=−5 → 651..669 px ✅ | ✅ | — |
| A8 | Raquette — rendu | Dégradé `#5aa2ff`→`#2f6fe0` + reflet haut blanc α0,25 (h=8 px) + ombre portée (offset 6 px, blur 6, α0,35) | `m_Color = {0.36, 0.64, 1, 1}` = `#5ca3ff` **plat** (écart même sur le stop haut : 0,36 vs 0,3529) ; pas de reflet, pas d'ombre ; coins : RoundedWhite R=13 px étiré → ~22 px horizontaux au lieu de rx=9 | ❌ | Couleur exacte `new Color(0.3529f, 0.6353f, 1f)` minimum ; pour le dégradé/reflet/ombre : sprite dédié 108×18 avec dégradé baked + reflet, ou ombre via sprite noir flouté enfant (offset (0,−0.1u), scale (1.8,0.3), color noir α0,35) |
| A9 | Balle — cœur | r = **10 px** (0,3333 u), dégradé `#ffffff`→`#bcd6ff` | `BallDiameter = 0.3f` → diamètre 18 px → **r = 9 px** ; sprite builtin Knob blanc uni | ❌ | `BallDiameter = 0.3333f` (et `ballCol.radius = (0.3333f*0.5f)/scale`) ; cœur dégradé via sprite radial blanc→#bcd6ff |
| A10 | Balle — halo (issue #10) | r = **15 px**, dégradé 3 stops : `#ffffff` α0,55 → `#cfe8ff` α0,22 (0,45) → α0 | scale 0,5 × Glow 1 u → diamètre 0,5 u = 30 px → **r = 15 px** ✅ ; mais teinte uniforme `m_Color = {0.81, 0.91, 1, 0.55}` = `#cfe8ff` α0,55 appliquée à un PNG blanc radial → centre effectif **`#cfe8ff` α0,54** au lieu de `#ffffff` α0,55 | ❌ (mineur) | Régénérer `Glow.png` 128×128 avec dégradé radial baked blanc→`#cfe8ff` (stops 0 / 0,45 / 1) et poser `haloSr.color = Color.white` ; radius ✅ déjà conforme |
| A11 | HUD — pastilles | 196×30 px, rx=15, `#0e1830` **α0,55**, liseré blanc α0,08 1 px, pos (84,26) et (1000,26) → canvas 294×45, offset (126,−39)/(−126,−39) | `ScoreTextBg`/`LivesTextBg`: pos (126,−39)/(−126,−39) ✅, size 294×45 ✅, pivot coin ✅ → **x 84..280 / 1000..1196, y 26..56 @720p** ✅ ; `m_Color = {0.0549, 0.0941, 0.1882, 0.549}` = `#0e1830` α0,55 ✅ ; Outline blanc α0,078 distance 1,5 ✅ — **mais `m_Sprite: {fileID: 0}` + `type Simple` → coins carrés, rx=15 absent** | ❌ | `img.sprite = roundedSprite; img.type = Image.Type.Sliced;` avec `spriteBorder` du RoundedWhite (9-slice) pour garder rx≈15 à 294×45, couleur unie conservée via `img.color` |
| A12 | HUD — textes score/vies | Inter Bold **18 px**, `#e8eefc`, x=122 (gauche) / 1158 (droite), y centré 41 px | `m_FontSize 27` → 18 px @720p ✅, `FontStyle 1` (Bold) ✅, `m_Color {0.9098, 0.9333, 0.9882}` = `#e8eefc` ✅, pos (183,−61,5)/(−183,−61,5) → x=122/1158 ✅, font = Inter-Regular.ttf (guid 43f5ba2a…) ✅ | ✅ | — |
| A13 | HUD — icônes | ★ `#ffd166` / ♥ `#ff6b81`, 15 px, x=102 / 1178 | `ScoreIcon` pos (153,−61,5) → x=102 ✅, `m_FontSize 22` → 14,7 px ✅, color `{1, 0.8196, 0.4}` = `#ffd166` ✅ ; `LivesIcon` → x=1178 ✅, `{1, 0.4196, 0.5059}` = `#ff6b81` ✅ | ✅ | — |
| A14 | HUD — non-chevauchement | Pastilles y 26..56 < briques y0=90 → marge 34 px | HUD bas 56 px, `startY = 4.5f` → (6−4,5)×60 = **90 px** ✅ | ✅ | — |
| A15 | Message central | 32 px **bold**, `#eaf4ff` **α0,9**, centré y=400 px | `m_FontSize 48` → 32 px ✅, pos (0,−60) → y=400 ✅, mais `m_Color = {1,1,1,1}` (blanc α1) et `FontStyle 0` (Normal) | ❌ | `text.color = new Color32(234, 244, 255, 229);` (#eaf4ff α0,9) + `fontStyle: FontStyle.Bold` dans le `CreateText(...)` de `MessageText` |
| A16 | Ligne de mort | 4 px `#ff5d5d` **α0,4** visible en bas (y 700..704 px) | `DeathZone` color `{1, 0.36, 0.36, 0.4}` = `#ff5d5d` α0,4 ✅, mais pos y=−6,5, hauteur 1 u → bord haut à y=−6 = **bord écran → 0 px visible** | ❌ | `deathZone.transform.position = new Vector3(0, -5.9667f, 0);` + `scale y = 0.0667f` (bande visible 4 px = 0,0667 u) — le trigger reste fonctionnel (la balle touche le bord bas) |
| A17 | Briques — géométrie | 131×34 px (2,18×0,57 u), gap → pas 135/38 px, 8×5, y0=90 px, rx=7 (sprite R=13 px) | `BrickSize (2.18, 0.57)`, gap 0,067 → pas 134,8/38,2 px ✅, `cols=8`, `baseRows=5` ✅, `startY=4.5` → 90 px ✅, `BrickShape.png` 64×64 PPU 64, alpha row0 → R=**13 px** ✅ | ✅ | — |
| A18 | Briques — rendu profondeur | Ombre portée (offset 3 px, blur 3, α0,35) + dégradé clair→foncé 3 stops + reflet haut blanc α0,28 (125×6 px, rx=3) | `BrickShape.png` = blanc **plat** (centre = (255,255,255,255) partout), `SpriteRenderer.color` uni par colonne | ❌ | Sprite overlay par brique (reflet) + ombre enfant, ou shader 2-stop ; voir B5 pour la teinte |

### B. Issue #13 — `issue-13-briques-multicoups.svg` (option D)

| # | Élément | Spec maquette (valeur exacte) | Production (valeur exacte) | ✅/❌ | Correction exacte |
|---|---|---|---|---|---|
| B1 | Palette colonnes | `#E84D4D #F29933 #F2D13D #59D966 #6680F2 #BF73F2 #F273B3 #73E6E6` | `RowColors` = (0.91,0.30,0.30) (0.95,0.60,0.20) (0.95,0.82,0.24) (0.35,0.85,0.40) (0.40,0.50,0.95) (0.75,0.45,0.95) (0.95,0.45,0.70) (0.45,0.90,0.90) → **hex identiques** ✅, couleur par colonne ✅ | ✅ | — |
| B2 | Coups par brique | 1–10 aléatoires, MAJ à chaque impact (CA-1) | `Random.Range(1, min(3+2·(niveau−1),10)+1)` ; `OnCollisionEnter2D` → `hitPoints--` → `RefreshVisual()` ✅ | ✅ | — |
| B3 | Teinte (option D) | `f(h) = 0.5 + (h−1)/18` appliqué directement : 10→×1,0, 1→×0,5 (ex. rouge : 7→`#C14040`, 3→`#8E2F2F`, 1→`#742626` — mesuré sur le dégradé, #742727 au stop bas) | `float f = 0.5f + (hitPoints-1f)/18f; sr.color = baseColor * f;` — formule ✅ et application directe ✅ (le `Lerp` de l'ancien E2 est corrigé) | ✅ | — |
| B4 | **Compilation** | — | `Brick.cs` L48 `if (label.font != null) mr.material = ...` **avant** `var mr = ...` (idem L63 `mr2`) → **CS0841 ×2**, build cassé (`SceneRegen.txt`) | ❌ **CRITIQUE** | Déplacer les déclarations avant usage : `var mr = go.AddComponent<MeshRenderer>(); if (label.font != null) mr.material = label.font.material;` (idem `mr2`) |
| B5 | Chiffre — police | Inter Bold 20 px, blanc, contour `#000` α0,45 stroke 3 px | `label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")` — **police builtin absente des builds player** (cf. commentaire Etape2SceneBuilder) → chiffres invisibles en build ; `fontSize 100` × scale 0,25 = 0,25 u = **15 px** (vs 20 px) ; contour = 2ᵉ TextMesh décalé de (0,01,−0,01) local = **0,15 px** (vs stroke 3 px) | ❌ | Champ sérialisé `public Font interFont;` assigné à `Assets/Fonts/Inter-Regular.ttf` dans la scène ; `label.font = interFont; mr.material = interFont.material;` ; `label.fontSize = 133;` (133×0,25/100 = 0,3325 u ≈ 20 px) ; outline : `localPosition = (0.2f, -0.2f, -0.11f)` (0,2×0,25 = 0,05 u = 3 px) |
| B6 | Mise à jour visuelle | hits−1 → nouveau chiffre + nouvelle teinte à chaque impact | `RefreshVisual()` appelé dans le `else` de `OnCollisionEnter2D` ✅ (mais voir B4 : exception avalée par le `catch` silencieux masque les erreurs) | ✅ (code) / ❌ (runtime cassé par B4) | Remplacer le `catch {}` vide par `catch (System.Exception e) { Debug.LogError(e); }` |

### C. Issue #14 — `issue-14-texture-murs.svg` (style A)

| # | Élément | Spec maquette (valeur exacte) | Production (valeur exacte) | ✅/❌ | Correction exacte |
|---|---|---|---|---|---|
| C1 | Tile 64×64 | base `#22335c` ; lignes `#141f3a` h=2 tous les 16 px ; reflet `#3a5185` α0,55 h=1 au-dessus de chaque joint ; joints verticaux 2 px décalés 1 rangée/2 (x=0/32) ; bords continus | `WallTexture.png` 64×64, PPU 64, pixels mesurés conformes (base (34,51,92), lignes (20,31,58) à y=0-1/16-17/32-33/48-49, reflet (47,67,114) = blend exact α0,55, joints décalés 1/2, couture nulle) | ✅ | — |
| C2 | Application murs | Murs G/D 1×14 u, plafond 21×1 u, tiling H+V | `drawMode = Tiled`, `size` (1,14)/(1,14)/(21,1), localScale=1 ✅ | ✅ | — |
| C3 | Liseré cyan sur aperçus | 3 px `#39d0ff` α0,22 | Absent de la scène (voir A4) | ❌ | Voir A4 |

### D. Issue #30 — `issue-30-hud-lisibilite.svg` (HUD)

| # | Élément | Spec maquette | Production | ✅/❌ | Correction |
|---|---|---|---|---|---|
| D1 | HUD global | ⚠️ **Conflit** : issue-30 préconise pastille 6,31×0,89 u noire α0,55 + liseré `#39d0ff` 2 px α0,7 + Inter Bold 34 px canvas + offset (24,−24) — **refonte-v2-visuel.svg (plus récente, refonte globale) préconise 196×30 px `#0e1830` α0,55 + liseré blanc α0,08 + 18 px @720p**. La production implémente **refonte-v2** (A11–A13 ✅) | conforme à refonte-v2 | ✅ (vs refonte-v2) | **Décision DA requise** : marquer issue-30 §HUD comme superseded par refonte-v2 dans la maquette, sinon double spec contradictoire (voir §2) |

---

## 2. SPEC TECHNIQUE manquante / ambiguë (à compléter dans les maquettes)

1. **Conflit de specs HUD** : `issue-30-hud-lisibilite.svg` (pastille 379×53 px @720p, liseré cyan α0,7, police 34 px canvas) vs `refonte-v2-visuel.svg` panneau APRÈS (196×30 px, liseré blanc α0,08, 18 px @720p). Deux maquettes « validées » contradictoires → la règle SPEC TECHNIQUE ne dit pas laquelle gagne. **Manquant : une ligne « supersede issue-30 §HUD » dans refonte-v2.**
2. **Fond dégradé + vignette + trame (refonte-v2)** : valeurs SVG exactes, mais **pas de traduction Unity** (pas de shader, pas de GameObject, pas de sortingOrder, pas de tile de trame en px/unités). Manquant : « implémentation : plan 21,34×12 u sortingOrder −100 + Material shader… ».
3. **Dégradés briques/raquette (refonte-v2 + issue-13)** : issue-13 donne les 3 stops **uniquement pour la colonne rouge** (g0…g17) ; les 7 autres colonnes n'ont que le stop milieu (`#F29933`, `#F2D13D`…). **Manquant : hex des 3 stops × 8 colonnes.** De plus, aucune spec ne dit si le dégradé est baked dans un sprite ou fait par shader.
4. **Label TextMesh (issue-13)** : la maquette donne 20 px / stroke 3 px en maquette, mais **pas la traduction TextMesh** (fontSize × characterSize × localScale, offset du contour en unités locales). Manquant : `fontSize`, `characterSize`, `localScale`, offset outline en u.
5. **Coins arrondis pastille HUD (refonte-v2)** : rx=15 px donné, mais pas de spec UI (`Image.Type.Sliced` + border, ou sprite pill dédié). La production a posé `sprite = null` → coins carrés.
6. **Liseré murs** : position en px maquette donnée, mais pas en unités monde (x = ±9,525 u selon murs à ±10, épaisseur 0,05 u) — conversion à documenter.

---

## 3. Synthèse

- ✅ **14 conformes** : géométrie briques/grille/positions, palette 8 colonnes hex exacte, formule de teinte `f(h)=0.5+(h−1)/18` appliquée directement, HUD refonte-v2 (positions, tailles, couleurs, icônes, α pastille, non-chevauchement), halo r=15 px, texture murs style A pixel-exact, mort `#ff5d5d` α0,4, police Inter embarquée.
- ❌ **10 non conformes**, corrections exactes dans le tableau :
  - **1 critique** : B4 — `Brick.cs` ne compile plus (CS0841 ×2) → build cassé depuis `c5f09f2`.
  - **9 visuels** : fond uni (A1–A3), liseré cyan absent (A4/C3), pastilles HUD à coins carrés (A11), raquette plate sans dégradé/reflet/ombre (A8), cœur balle r=9 vs 10 px (A9), halo à cœur `#cfe8ff` au lieu de `#ffffff` (A10), message central blanc α1 non bold au lieu de `#eaf4ff` α0,9 bold (A15), ligne de mort invisible 0 px vs 4 px (A16), label brique : police builtin (invisible en build) + 15 px vs 20 px + contour 0,15 px vs 3 px + briques sans dégradé/reflet/ombre (A18, B5).
- **Objectif 0 ❌** : atteignable en appliquant les corrections du tableau (toutes localisées : `Etape2SceneBuilder.cs` pour A1–A4, A8, A11, A15, A16 ; `Brick.cs` pour B4–B6 ; PNG `Glow.png`/sprite brique pour A10/A18), puis régénération de ce rapport après build vert.
