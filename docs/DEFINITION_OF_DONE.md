# ✅ Définition de « Fait » (Definition of Done) — CasseBrique

Une issue / feature n'est **terminée** que lorsque **tous** les critères ci-dessous sont remplis. Aucun raccourci : une PR qui ne coche pas toute la checklist ne merge pas.

## 🎯 Les 5 critères de « fait »

### 1. Code sur branche + PR vers `main`
- Travail sur une branche dédiée (`feature/...`, `fix/...`), **jamais de push direct sur `main`**.
- Une PR = un sujet. La description de la PR se termine par **`Closes #N`** (fermeture automatique de l'issue à la fusion).
- Le code compile sans erreur ni warning bloquant dans Unity 6000.6.

### 2. Tests QA headless au vert
- L'agent **🧪 QA (`qa-testeur`)** lance les tests headless (Unity `-batchmode -nographics`, playmode auto via `DiagRunner`) sur une **copie scratch** du projet.
- Livrable : un **rapport ✅ PASS / ❌ FAIL par critère d'acceptation (CA-1, CA-2, ...)** de l'issue — pas un verdict global.
- **Tous les CA doivent être ✅.** Tout ❌ = bug = nouvelle issue GitHub (label `bug`) avec repro, attendu, actuel, sévérité.

### 3. Build Windows régénéré et testé — process build reproductible

**Commande unique** (à lancer depuis la racine du projet, Unity fermé) :

```bash
# Build + tests en une seule commande (script tools/build-and-test.sh)
./tools/build-and-test.sh
```

Ou manuellement étape par étape :

```bash
# 1. Régénérer la scène (si modifs visuelles)
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod Etape2SceneBuilder.Build

# 2. Build Windows -> Builds/CasseBrique.exe
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod BuildPlayerScript.Build

# 3. Tests QA headless -> rapport 13/13
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod DiagRunner.RunAll
```

**Le build livrable pour validation de PR** :
- `Builds/CasseBrique.exe` (dossier `Builds/` complet) contient **toutes les modifications de la branche**
- Le testeur (Dom) lance cet exe et valide visuellement que la feature est présente
- L'exe est **testé à la main** : lancement, jeu, HUD visible, sprites/polices embarqués, Échap pour quitter
- Pièges connus à vérifier systématiquement : sprite non embarqué, police absente du build, HUD invisible hors éditeur

**Règle** : une PR ne merge pas sans exe testé contenant les modifs de la branche.

### 4. README / maquette à jour — process maquette-first renforcé

- `README.md` reflète la fonctionnalité livrée (fonctionnalités, contrôles, commandes utiles).
- **Si la feature touche à l'UI/design** : le process maquette-first est **obligatoire et non négociable** :

  **Process maquette-first (renforcé — issue #31) :**

  1. **🎨 DA produit la maquette** sur une branche dédiée (`feat/issue-N-maquette`) → commit + PR draft
  2. **👤 Dom valide explicitement** la maquette (review ✅ sur la PR ou message « validé » dans le chat) — la validation doit être **traçable**
  3. **🗺️ Dev code** sur la base de la maquette validée, en référençant la PR maquette dans sa propre PR
  4. **❌ Aucun code visuel sans validation préalable** — une PR qui modifie l'UI sans maquette validée en amont est rejetée

  - La maquette est déposée dans `docs/maquettes/` (SVG + HTML si interactif), à l'échelle 1:1 avec le monde Unity.
  - La validation de Dom porte sur : dimensions, lisibilité, cohérence visuelle, respect de la direction artistique.

### 5. Issue fermée via « Closes #N »
- L'issue est fermée automatiquement par la PR (`Closes #N` dans la description), après revue et merge.
- L'issue ne ferme que quand les 4 critères précédents sont remplis.

### 6. Revue de conformité DA + QA (si feature visuelle) — BLOQUANTE

Pour toute PR touchant à l'UI/design, la revue conjointe **DA + QA est obligatoire et bloquante** :

1. **🎨 DA (`da-conformite`)** + **🧪 QA (`qa-conformite`)** sont spawnés ensemble APRÈS le code du Dev
2. Le QA fait un **build local frais** + **DiagRunner** (tous les scénarios doivent être ✅)
3. Le DA compare la **maquette validée** (`docs/maquettes/`) avec la **scène sérialisée** + le build, élément par élément
4. Livrable : rapport dans `docs/qa/rapport-conformite-<feature>.md` avec tableau comparatif :
   - Élément | Maquette (valeurs exactes hex/coords) | Production | ✅/❌ | Correction exacte
5. **Règles bloquantes** :
   - **0 ❌ non arbitrés** dans le rapport → la PR ne merge pas
   - Tout ❌ doit être **corrigé dans la MÊME PR** (pas de PR de fix séparée après)
   - Le rapport est **re-généré** après correction et doit afficher 0 ❌
   - Dom ne teste manuellement l'exe **qu'après** un rapport 0 ❌ (évite les itérations)
6. Le rapport final (0 ❌) est référencé dans la description de la PR

Commande pour lancer la revue :
```bash
./tools/build-and-test.sh   # build + tests d'abord
# puis spawn da-conformite + qa-conformite
```

---

## 📋 Checklist copiable (à coller dans la PR)

```markdown
## Définition de « fait » — check
- [ ] Code sur branche dédiée, PR vers `main` (un sujet par PR)
- [ ] Description de la PR terminée par `Closes #N`
- [ ] Compilation Unity sans erreur
- [ ] Rapport QA headless : ✅ PASS sur **chaque** critère d'acceptation de l'issue
  - [ ] CA-1 : ...
  - [ ] CA-2 : ...
  - [ ] CA-3 : ...
- [ ] Aucun ❌ / aucune régression dans le rapport QA
- [ ] Build Windows (`Builds/CasseBrique.exe`) régénéré via `./tools/build-and-test.sh` et **testé à la main** (HUD visible, sprites/polices embarqués, Échap OK) — l'exe contient toutes les modifs de la branche
- [ ] README.md à jour
- [ ] Maquette `docs/maquettes/` produite par le DA et **validée explicitement par Dom** (PR maquette + review ✅) — si UI/design
- [ ] **Revue de conformité DA+QA** : rapport `docs/qa/rapport-conformite-*.md` avec **0 ❌** (corrections dans la même PR, rapport re-généré) — si UI/design
- [ ] Issue #N fermée par le merge
```

## 🚫 Ce qui n'est PAS « fait »
- « Ça marche dans l'éditeur » sans build testé.
- Un rapport QA global « OK » sans ✅/❌ par critère d'acceptation.
- Une PR sans `Closes #N`.
- Un merge avec un ❌ ouvert dans le rapport QA.
- **Une PR UI/design sans maquette validée par Dom au préalable** (issue #31).
