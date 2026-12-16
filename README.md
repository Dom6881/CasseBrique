# 🧱 CasseBrique

Un petit jeu de casse-brique fait avec **Unity 6 (6000.6)** en 2D, construit pas à pas en mode tutoriel.

## 🎮 Jouer

- **Dans l'éditeur** : ouvrir `Assets/Scenes/SampleScene.unity` puis bouton **Play**
- **Hors Unity** : double-cliquer sur `Builds/CasseBrique.exe` (le dossier `Builds/` complet doit rester à côté — il est gitignoré, régénéré par le build)

| Touche | Action |
|---|---|
| ← / → ou Q / D | Déplacer la raquette |
| Espace | Lancer la balle |
| R | Rejouer (recharge la scène) |
| Échap | Quitter le jeu |

## ✨ Fonctionnalités actuelles

- Raquette + balle physique (rebond dont l'angle dépend du point d'impact, vitesse constante, anti-blocage horizontal)
- 40 briques (8×5) à **2 coups**, 5 couleurs
- Score, 3 vies, HUD (score / vies / messages), victoire & défaite
- **Sons synthétisés** en code (`Sfx.cs`, aucun fichier audio) : lancement, rebonds, destruction, victoire/défaite
- **Particules** à la destruction des briques (cercle dégradé, taille décroissante)

## 🛠️ Développement

### Structure

```
Assets/
  Scripts/    Gameplay (Paddle, Ball, Brick, GameManager, DeathZone, Sfx)
  Editor/     Etape2SceneBuilder (régénère la scène), BuildPlayerScript
  Sprites/    White16.png (sprite blanc plein)
  Fonts/      Inter-Regular.ttf (police du HUD, embarquée dans le build)
  Physics/    Bouncy.physicsMaterial2D
  Scenes/     SampleScene.unity
```

### Commandes utiles (batchmode, sans ouvrir l'éditeur)

```bash
# Régénérer la scène (raquette, balle, briques, HUD)
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod Etape2SceneBuilder.Build

# Build Windows -> Builds/CasseBrique.exe
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod BuildPlayerScript.Build

# Tests QA headless (rapport ✅/❌ par scénario)
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod DiagRunner.RunAll
```

⚠️ Ne pas lancer ces commandes si l'éditeur Unity est ouvert sur le projet (lock) : travailler dans une copie du projet.

### Workflow GitHub

- **Branches** : une branche par sujet (`feat/...`, `fix/...`, `chore/...`), PR vers `main`, jamais de push direct sur `main`
- **Issues** : chaque bug / évolution a un ticket (voir templates dans `.github/ISSUE_TEMPLATE/`), **créé avant le code**
  - templates avec **critères d'acceptation** : l'agent QA rapporte ✅ PASS / ❌ FAIL par critère
  - labels : `bug`, `enhancement`, `design`
  - une PR qui livre un ticket se termine par `Closes #N` dans sa description
- **Definition of Done** : voir [docs/DEFINITION_OF_DONE.md](docs/DEFINITION_OF_DONE.md) (code + PR + tests QA headless au vert + build testé + doc à jour + issue fermée)
- **Rétros** : [docs/RETRO.md](docs/RETRO.md) à chaque jalon
- **CI/CD** : `.github/workflows/` — `ci-validate.yml` (contrôles de cohérence Assets, sans Unity) tourne sur chaque PR ; `unity-build.yml` build le player Windows et poste le résultat en commentaire de PR (nécessite les secrets `UNITY_EMAIL` / `UNITY_PASSWORD` / `UNITY_LICENSE`)
- **README** à jour à chaque évolution

## 🤖 La squad (agents)

Le projet avance avec une petite équipe d'agents IA, chacun un rôle :

| Rôle | Mission | Comment l'invoquer |
|---|---|---|
| 🗺️ **Dev** (agent principal) | Coder une feature de bout en bout, build, commit/PR | demande directe dans le chat |
| 🧪 **QA / testeur** (`qa-testeur`) | Tests headless en batchmode (playmode auto), rapport ✅/❌ | agent enfant : "lance la vérification QA headless" |
| 🎯 **PO / design** (`po-design`) | Revue UX/design, priorisation des prochaines étapes | agent enfant : "fais la revue PO/design" |

Les agents QA/PO travaillent sur une **copie scratch** du projet quand l'éditeur est ouvert.

Les définitions formelles des agents sont dans [`.vibe/agents/`](.vibe/agents/) (`dev.toml`, `qa.toml`, `po-design.toml`) — même format que le projet periple.

## 📋 Voir aussi

- Les issues ouvertes : bugs connus et évolutions prévues
- `Builds/` : build Windows (gitignoré)
