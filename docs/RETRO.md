# 🔄 Rétrospective — session du 2026-12-12

Rétro de la session de développement du **vendredi 12 décembre 2026** sur le projet CasseBrique (branche `feat/particules-3` / `feat/refonte-design-2`, fusionnées vers `main`).

## ✅ Ce qui a bien fonctionné

- **Maquette validée avant le code** : pour la refonte design (issue #2), trois commits `docs(maquette)` (v1 → mise à l'échelle + HUD au-dessus de la zone → v2 avec vérification géométrique automatique) ont précédé le commit de code `feat(design)`. Résultat : le design a été validé visuellement avant d'écrire une ligne de code Unity.
- **Tests headless systématiques** : l'agent QA a tourné en batchmode à chaque étape, ce qui a permis de détecter les régressions tôt.
- **Bugs trouvés et corrigés dans la session** (tous résolus et commités) :
  - `9c35f25` — **balle bloquée à l'horizontale** : la balle ne se bloquait plus à l'horizontale (anti-blocage) + particules adoucies.
  - `029feb0` / `2ddc6bb` / `bee0e22` — **HUD invisible dans le build** : police Inter non embarquée, `RectTransform` 0×0 sur les textes, pivots des textes de coins hors écran. Trois couches du même problème, toutes corrigées.
  - `2fcbd1d` — **sprite non embarqué dans le build** : remplacement du `.asset` Texture2D par un vrai PNG importé (`White16.png`).
  - Bonus : `cfa3e55` (la balle ne perd plus de vies au lancement), `277cda7` (murs remis à l'origine).
- **Workflow Git propre** : une branche par sujet, PR vers `main`, `Closes #N` dans chaque PR livrant une issue (#2, #3).
- **Squad formalisée** : définitions des agents (`.vibe/agents/*.toml`), README et templates d'issues (bug/feature) avec critères d'acceptation obligatoires.

## ⚠️ Ce qui est à améliorer

- **Plus de formalisme sur les tests et le design** : les critères d'acceptation ✅/❌ du rapport QA gagneraient à être systématisés dès la rédaction de l'issue, et les revues design formalisées (checklist maquette) plutôt que faites « au fil de l'eau ».
- **CI/CD manquant** : aucun pipeline automatisé — les tests headless et le build Windows restent lancés à la main. Une CI (GitHub Actions) qui lancerait le batchmode + le build à chaque PR éviterait les régressions de build (HUD, sprites) découvertes tard.
- **Issues créées tardivement** : certaines corrections ont été commitées sans issue préalable (ex. fixes HUD, fix balle horizontale). Règle à suivre : **ticket d'abord**, même pour un bug trouvé en test.

## 🎯 Prochaines actions concrètes

1. **Mettre en place une CI GitHub Actions** : à chaque PR, lancer les tests QA headless (batchmode) + régénérer le build Windows, et poster le rapport ✅/❌ en commentaire de PR.
2. **Adopter la Definition of Done** (`docs/DEFINITION_OF_DONE.md`) comme gate de merge : aucun merge sans rapport QA ✅ sur chaque CA + build testé + `Closes #N`.
3. **Créer l'issue avant de coder**, même pour un petit fix : un bug découvert en QA doit d'abord exister comme issue (label `bug`) avant d'être corrigé.
4. **Formaliser la revue design** : checklist de validation de maquette (géométrie, lisibilité HUD, hiérarchie visuelle) avant tout commit `feat(design)`.
5. **Prochaine feature** : prioriser avec le PO (`po-design`, MoSCoW) parmi les issues ouvertes — ex. niveaux multiples, power-ups, écran titre.

## 💬 Feedback produit Vibe (à remonter à Mistral)

- Vibe Desktop (cette version) n'a **pas de sélecteur d'agent dans la session** (ni `/agent`, ni menu composer) : changer l'agent principal impose d'éditer `config.toml` (`default_agent`) et d'ouvrir une **nouvelle session**. Les agents projet (`.vibe/agents/*.toml`) ne sont chargés que pour les sessions du dossier projet, et épinglés au démarrage de la session. Solution retenue côté squad : `agent_type = "subagent"`, spawnables par nom (`config_name`) dans le flux courant. Point de friction notable comparé à Claude Code / Gemini CLI.
