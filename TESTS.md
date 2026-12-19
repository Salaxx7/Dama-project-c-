# Points de test — Dama (Unity)

Ce document liste les **points de test** du projet, le test automatisé qui correspond à chacun,
la façon de le vérifier à la main dans Unity et l'état de couverture.

- Fichier de tests : `Assets/Dama/Tests/Editor/DamaTests.cs` (NUnit, mode EditMode, **12 tests**).
- Lancer : **Window → General → Test Runner → EditMode → Run All**.
- Règles utilisées : jeu de règles par défaut (`RuleSet.Moroccan()` : diagonales, 12 pions par camp, dame volante).
  La prise obligatoire est activée explicitement dans les tests concernés (`Diag(true)`), car elle est **désactivée par défaut**.
- Une variante **orthogonale** (`DiagonalMovement = false`) est aussi testée sur deux points.

**Légende couverture :** ✅ couvert · ⚠️ partiel (voir note) · ❌ non couvert  
**Légende statut :** ⬜ à exécuter · ✔️ réussi · ✖️ échec — *à remplir après exécution dans Unity.*

---

## 1. Tableau des points de test

| # | Point de test | Test automatisé (`DamaTests.cs`) | Vérification manuelle dans Unity | Résultat attendu | Couverture | Statut |
|---|---|---|---|---|---|---|
| 1 | **Position de départ** : bon nombre de pièces sur les bonnes cases | `StartPosition_12PerSide_OnDarkSquares_3Rows` | Ouvrir `Game_2Joueurs`, **Play**. Compter les pions et vérifier leurs cases. | 12 Blancs (rangées 1–3, en bas) et 12 Noirs (rangées 6–8, en haut), uniquement sur cases sombres ; `a1` occupée, `b1` vide. Panneau : « Blancs : 12  Noirs : 12 ». | ✅ | ⬜ |
| 2 | **Prise possible et obligatoire → aucun coup simple proposé** | `Man_CapturesDiagonally` (diagonale, prise obligatoire : 1 seul coup)<br>`Ortho_MandatoryCapture_OffersNoSimpleMove` (orthogonale) | Cocher `CaptureMandatory` sur l'asset `Rules/MoroccanRules`, **Play**, amener une situation de prise, sélectionner un pion qui peut prendre, puis un pion qui ne peut pas. | Seules les cases d'arrivée de prise sont vertes ; les pions sans prise ne sont pas sélectionnables. Si plusieurs prises : seule la plus longue est proposée. | ✅ | ⬜ |
| 3 | **Double et triple prise** trouvées ; chaque pièce prise retirée **une seule fois** | `MultiJump_Diagonal_EachPieceCapturedOnce_AndUndoRestores` (triple prise `a1xc3xe5xc7` ; 3 pièces distinctes ; 0 Noir restant) | Jouer jusqu'à une prise multiple ; observer le chemin et le compteur du panneau. | Le pion enchaîne tous les sauts en un coup ; chaque pièce prise disparaît une fois ; le compteur diminue du nombre exact de pièces prises. | ⚠️ | ⬜ |
| 4 | **Pion sur la dernière rangée → dame** ; suite de ses sauts selon le jeu de règles | `Man_IsCrowned_OnLastRow` (coup simple `c7-d8`) | Faire avancer un pion jusqu'à la rangée 8 (Blancs) ou 1 (Noirs). | Une pastille dorée apparaît sur la pièce. Après une prise qui finit sur la dernière rangée : le pion s'arrête (`CrownedMenContinueCapture = false`) ou continue comme dame (`true`). | ⚠️ | ⬜ |
| 5 | **Coups de la dame** : une case ou volante ; **ne saute jamais deux pièces d'affilée** | `FlyingKing_MovesAndCapturesAlongDiagonals` (volante)<br>`Ortho_King_CannotJumpTwoPiecesInARow` (orthogonale) | Obtenir une dame, la sélectionner sur une diagonale libre puis face à deux pièces adverses collées. | Dame volante : toutes les cases libres de la diagonale sont vertes. Face à deux pièces d'affilée : aucune prise proposée dans cette direction. | ⚠️ | ⬜ |
| 6 | **Joueur sans coup légal perd**, même s'il lui reste des pièces | `PlayerWithNoLegalMove_Loses_EvenWithPiecesLeft` (Noir bloqué en `a1`, Blancs gagnent) | Bloquer toutes les pièces d'un camp (position difficile à atteindre à la main). | Le panneau affiche « Les Blancs gagnent ! » / « Les Noirs gagnent ! » et les clics sont ignorés. | ✅ | ⬜ |
| 7 | **Annuler après une prise multiple** remet **toutes** les pièces prises | `MultiJump_Diagonal_EachPieceCapturedOnce_AndUndoRestores` (`Snapshot()` identique avant / après, trait rendu aux Blancs) | **Impossible à la main** : l'interface n'a pas de bouton Annuler (`BoardView.Undo()` n'est reliée à aucun contrôle). | Après `Undo()`, le plateau est identique à celui d'avant la prise et c'est de nouveau au joueur qui l'a jouée. | ✅ (modèle) | ⬜ |
| 8 | *Pour aller plus loin :* **l'ordinateur ne joue jamais de coup illégal** (100 parties ordinateur contre ordinateur, chaque coup vérifié par le générateur) | `Computer_NeverPlaysIllegalMove_100Games` (profondeur 1, 300 demi-coups max par partie ; chaque coup est cherché dans `game.LegalMoves` puis `TryApply`) | Cocher `Vs Computer` sur `DamaGame`, jouer quelques parties. | Aucun message `Dama IA :` dans la Console ; l'ordinateur répond toujours par un coup autorisé. | ✅ | ⬜ |

### Notes sur la couverture

- **#3 ⚠️** — la triple prise est testée ; la **double prise** n'a pas de test dédié (elle est couverte indirectement).
- **#4 ⚠️** — la promotion par **coup simple** est testée. La promotion **en fin de prise** et l'option `CrownedMenContinueCapture` (vrai / faux) ne le sont pas.
- **#5 ⚠️** — « pas deux pièces d'affilée » n'est testé qu'en **variante orthogonale**, pas en diagonale ; la dame **d'une seule case** (`FlyingKings = false`) n'est pas testée.
- **#2** — `Man_CapturesDiagonally` ne contient qu'un coup simple possible en plus de la prise (`c3-b4`) : `Count == 1` prouve donc bien que ce coup simple est exclu.
- **#8** — le test joue à la profondeur 1, alors que le jeu utilise `aiDepth = 4` par défaut.

---

## 2. Correspondance : tests automatisés existants → points de test

| Test (`DamaTests.cs`) | Ce qu'il vérifie | Point |
|---|---|---|
| `StartPosition_12PerSide_OnDarkSquares_3Rows` | 12 pièces par camp, cases sombres, rangées 1–3 / 6–8 | 1 |
| `Man_MovesDiagonallyForward_Only` | Un pion avance seulement en diagonale vers l'avant (2 coups) | hors liste |
| `Man_CapturesDiagonally` | Prise diagonale ; avec prise obligatoire, un seul coup (pas de coup simple) | 2 |
| `Man_CannotCaptureBackwards_ByDefault` | Un pion ne prend pas en arrière | hors liste |
| `FlyingKing_MovesAndCapturesAlongDiagonals` | Dame volante : déplacement et prise à distance | 5 |
| `OptionalCapture_PlayerMayIgnoreTheCapture` | Prise facultative : prises **et** coups simples proposés | hors liste (contrepartie du point 2) |
| `MultiJump_Diagonal_EachPieceCapturedOnce_AndUndoRestores` | Triple prise, pièces uniques, annulation complète | 3 et 7 |
| `Man_IsCrowned_OnLastRow` | Promotion en dame sur la dernière rangée | 4 |
| `PlayerWithNoLegalMove_Loses_EvenWithPiecesLeft` | Pas de coup légal = défaite | 6 |
| `Ortho_MandatoryCapture_OffersNoSimpleMove` | Variante orthogonale : prise obligatoire, aucun coup simple | 2 |
| `Ortho_King_CannotJumpTwoPiecesInARow` | Variante orthogonale : la dame ne saute pas deux pièces d'affilée | 5 |
| `Computer_NeverPlaysIllegalMove_100Games` | 100 parties de l'ordinateur, aucun coup illégal | 8 |

---

## 3. Tests complémentaires proposés (lacunes)

| Priorité | Test à ajouter | Point | Ce qu'il vérifierait |
|---|---|---|---|
| Haute | `DoubleCapture_EachPieceCapturedOnce` | 3 | Une double prise est trouvée, 2 pièces distinctes retirées |
| Haute | `Man_CrownedByCapture_StopsByDefault` | 4 | Un pion qui finit une prise sur la dernière rangée devient dame et s'arrête (`CrownedMenContinueCapture = false`) |
| Haute | `Man_CrownedByCapture_ContinuesAsKing_WhenRuleEnabled` | 4 | Avec `CrownedMenContinueCapture = true`, la suite de ses sauts se fait en dame |
| Haute | `Diag_King_CannotJumpTwoPiecesInARow` | 5 | Même règle que l'orthogonale, en diagonale |
| Moyenne | `NonFlyingKing_MovesOneSquare` | 5 | Avec `FlyingKings = false`, la dame avance d'une case |
| Moyenne | `Computer_NeverPlaysIllegalMove_Depth3` | 8 | Même test que les 100 parties, avec une profondeur proche de celle du jeu |
| Basse | `LongestCapture_IsMandatory_WhenCaptureMandatory` | hors liste | Seule la prise maximale est proposée |
| Basse | `Draw_After40QuietKingMoves` | hors liste | Statut `Draw` après `MaxQuietPlies` demi-coups de dame sans prise |

---

## 4. Fiche de résultats

| Date | Testeur | Version Unity | Tests réussis | Tests en échec | Remarques |
|---|---|---|---|---|---|
|  |  | 6000.6.7f1 | ___ / 12 | ___ |  |
