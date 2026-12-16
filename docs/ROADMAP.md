# 🗺️ Roadmap — CasseBrique

Roadmap produit du jeu CasseBrique (Unity 2D), rédigée le **2026-12-12** sur la branche `main`.
Méthode de priorisation : **MoSCoW** (Must / Should / Could / Won't). Chaque item prioritaire (Must/Should)
a une **issue GitHub** sur [Dom6881/CasseBrique](https://github.com/Dom6881/CasseBrique/issues) avec
critères d'acceptation (CA) au format template du repo — l'agent QA rapporte ✅ PASS / ❌ FAIL par CA
(voir [DEFINITION_OF_DONE.md](DEFINITION_OF_DONE.md)).

## 🎯 Vision

Un casse-brique 2D **lisible et rythmé** : zone de jeu fine, briques de résistance variable lisibles
au premier coup d'œil, et des mécaniques empruntées aux classiques du genre (power-ups, briques
spéciales) pour éviter la monotonie des niveaux.

## 📌 État des lieux (main)

- Raquette + balle physique (angle de rebond selon le point d'impact), 40 briques (8×5) à **2 coups**, 5 couleurs
- Score, 3 vies, HUD, victoire/défaite, sons synthétisés (`Sfx.cs`), particules à la destruction
- **14 issues ouvertes** : #4 (niveaux multiples, PR #8 ouverte), #9–#15 (backlog MoSCoW ci-dessous), #17–#19 (assainissement build/tests), #22 (build depuis main)

---

## 🔍 Recherche web — mécaniques des casse-brique existants et idées réutilisables

Sources : histoire du genre de **Breakout (Atari, 1976)** à **Arkanoid (Taito, 1986)**, **Krypton Egg**,
**Shatter**, **Bricks Breaker Quest** et les titres modernes (voir [Sources](#-sources)).

| # | Idée concrète réutilisable | Origine | Idéal pour CasseBrique |
|---|---|---|---|
| 1 | **Power-ups en capsules tombantes** (multi-balle ×3, raquette élargie, balle ralentie, vie +, laser, balle adhésive) | Arkanoid, 1986 — a popularisé le système de capsules colorées | Core du gameplay : change chaque niveau, decisiones risque/récupération. **Retenu (Should, issue #15)** |
| 2 | **Briques indestructibles** (acier/doré) qui bloquent la progression | Arkanoid — briques dorées indestructibles | Structure les niveaux, force des trajectoires précises. **Retenu (Should, issue #11)** |
| 3 | **Briques à plusieurs coups** avec état visuel (fissures/pips) | Arkanoid (briques argentées multi-coups), repris partout | Déjà dans la wishlist Dom (1–10 coups + affichage). **Retenu (Must, issue #13)** |
| 4 | **Briques explosives** en réaction en chaîne | Shatter — objectif de sortie + briques qui détruisent les adjacentes | Niveau avancé : clear rapide et spectaculaire. **Piste « Nice »** |
| 5 | **Multiplicateur de combo** (bricks cassées sans toucher la raquette) | Titres modernes (RETROPLAY ARENA, Brick Breaker Lightspeed) | Récompense la précision, profondeur stratégique sans nouveau système. **Piste « Nice »** |
| 6 | **Murs qui rétrécissent / zone de jeu dynamique** | Variantes modernes (murs mobiles, boss) | Difficulté croissante dans un même niveau. **Piste « Nice »** |

Autres mécaniques notées mais non retenues pour l'instant : boss de fin (Arkanoid, DOH), phases
shoot'em-up (Krypton Egg), briques mobiles/régénérantes (Arkanoid II), malus en capsule (négatifs).

---

## 🧱 Backlog MoSCoW

Légende effort : **S** = < 1 j · **M** = 1–2 j · **L** = 3–5 j · **XL** = > 5 j

### 🔴 Must — indispensables, issues créées

| Issue | Item | Effort | Critères d'acceptation (résumé) |
|---|---|---|---|
| #13 | **Briques à 1–10 coups** avec distribution aléatoire selon le niveau + **affichage des coups restants** (wishlist Dom) | M | CA-1 affichage des coups restants mis à jour à chaque impact · CA-2 distribution aléatoire respectant la plage du niveau · CA-3 brique à 1 coup = 1 impact, à N coups = N impacts · CA-4 QA headless + build Windows au vert |
| #9 | **Réduire la taille des briques, de la balle et de la raquette** (wishlist Dom) | S | CA-1 tailles réduites + zone réajustée · CA-2 les 40 briques tiennent sans chevauchement · CA-3 collisions/rebonds OK · CA-4 maquette `docs/maquettes/` validée avant le code |
| #10 | **Réduire la taille du halo autour de la balle** (wishlist Dom) | S | CA-1 halo réduit et proportionné · CA-2 balle toujours lisible · CA-3 build testé (halo embarqué) · CA-4 maquette à jour |

### 🟠 Should — importantes, issues créées

| Issue | Item | Effort | Critères d'acceptation (résumé) |
|---|---|---|---|
| #12 | **Écran d'accueil** (titre, Jouer, Quitter) (wishlist Dom) | M | CA-1 écran titre au lancement · CA-2 Jouer lance le niveau 1, Quitter/Échap ferme · CA-3 HUD/police visibles dans le build · CA-4 QA + build au vert |
| #14 | **Texture sur les murs et le plafond** (wishlist Dom) | S | CA-1 murs/plafond texturés · CA-2 texture embarquée dans le build (sprite PNG) · CA-3 collisions inchangées · CA-4 maquette + build testé |
| #15 | **Power-ups en capsules tombantes** : multi-balle ×3, raquette élargie, balle ralentie, vie + (recherche : Arkanoid) | L | CA-1 capsule tombante rattrapable à la raquette · CA-2 les 4 power-ups fonctionnent avec retour à la normale · CA-3 HUD indique le bonus actif · CA-4 QA + build au vert |
| #11 | **Briques indestructibles** type acier (recherche : Arkanoid) | M | CA-1 briques indestructibles à visuel distinct · CA-2 rebond correct, jamais détruites · CA-3 génération de niveau paramétrable · CA-4 QA + build au vert |

### 🟡 Nice / Could — pistes retenues, pas d'issue tant qu'elles ne sont pas priorisées

| Item | Effort estimé | Source de l'idée |
|---|---|---|
| Briques explosives (chaîne de destruction) | M | Shatter |
| Multiplicateur de combo (score ×N selon la série sans toucher la raquette) | S | Brick Breaker modernes (RETROPLAY ARENA, Brick Breaker Lightspeed) |
| Murs qui rétrécissent / zone de jeu dynamique | L | Variantes modernes (murs mobiles, boss) |
| Balle adhésive (sticky paddle) + lasers | M | Arkanoid |
| Boss de fin de niveau | XL | Arkanoid (DOH), Breakoid |

### ⚪ Won't (cette itération)

- Phases shoot'em-up (Krypton Egg), briques mobiles/régénérantes (Arkanoid II), power-ups négatifs,
  persistance des scores, options avancées (son/résolution) — à rediscuter au prochain jalon.

---

## 🔗 Suivi

- Issues prioritaires : #9, #10, #11, #12, #13, #14, #15 (+ #4 niveaux multiples déjà ouvert)
- Règle du repo : une branche `feat/...` par issue, PR vers `main` terminée par `Closes #N`,
  rapport QA ✅/❌ par CA, build Windows régénéré et testé ([DEFINITION_OF_DONE.md](DEFINITION_OF_DONE.md)).

## 📚 Sources

- PlaySimple Games — *The History of Brick Breaker Games: Paddle, Ball, and Fifty Years of Bricks* : https://playsimplegames.online/blog/the-history-of-brick-breaker-games/
- Abandonware France — *L'évolution du casse-briques* : https://www.abandonware-france.org/timelines/timeline-5-l-evolution-du-casse-briques
- Girxavier — *Tout savoir sur le jeu Breakout et ses variantes* : https://www.girxavier.fr/tout-savoir-sur-le-jeu-breakout-et-ses-variantes/
- Jeux-multijoueurs.fr — *L'histoire du Casse-brique : de Breakout à Arkanoid* : https://jeux-multijoueurs.fr/casse-brique/articles_blog/histoire-casse-brique-breakout-arkanoid-arcade
- RETROPLAY ARENA — *Best Brick Breaker Games to Play in Your Browser* (power-ups, combos, types de briques) : https://retroplayarena.com/blog/best-brick-breaker-games-browser
- SoonLab — *10 Best Block Breaker Games* (briques indestructibles, multi-coups, niveaux handcrafted) : https://www.soonlab.ai/blog/block-breaker-games/
- SilverLock Media — *Brick Breaker Lightspeed* (briques statiques/mobiles/tournantes/indestructibles) : https://silverlock-media.itch.io/brick-breaker-lightspeed
- NintendoReporters — *Breakout Beyond: The Neon Revolution of Brick-Breaking* : https://www.nintendoreporters.com/en/news/nintendo-switch/breakout-beyond-the-neon-revolution-of-brick-breaking/
