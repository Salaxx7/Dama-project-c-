[README (1).md](https://github.com/user-attachments/files/36590607/README.1.md)
# Dama — Jeu de dames sous Unity 6

Jeu de dama 8×8 pour **deux joueurs** sur le même écran, avec un **adversaire ordinateur** optionnel.
Le plateau et les pions sont de vrais objets de la scène Unity (cubes et cylindres), modifiables dans l'éditeur.
Toutes les règles vivent dans un **modèle C# pur**, indépendant d'Unity, couvert par des tests NUnit.

> Les points de test demandés et leur état de couverture sont détaillés dans [`TESTS.md`](TESTS.md).

---

## Sommaire

1. [Fonctionnalités](#fonctionnalités)
2. [Prérequis et installation](#prérequis-et-installation)
3. [Lancer une partie](#lancer-une-partie)
4. [Règles implémentées](#règles-implémentées)
5. [Jouer contre l'ordinateur](#jouer-contre-lordinateur)
6. [Architecture du projet](#architecture-du-projet)
7. [Tests](#tests)
8. [Limites connues](#limites-connues)

---

## Fonctionnalités

- Partie à deux joueurs : Blancs en bas (qui commencent), Noirs en haut.
- Adversaire ordinateur (joue les Noirs) : recherche negamax avec élagage alpha-bêta.
- Sélection à la souris : la pièce choisie est surlignée en jaune, ses destinations légales en vert.
- Déplacements animés, y compris les prises multiples.
- Promotion en dame (une pastille dorée apparaît sur le pion).
- Règles configurables depuis l'Inspector (`ScriptableObject`).
- Annulation de coup dans le modèle (`Game.Undo`), y compris après une prise multiple.
- Panneau en haut à droite : joueur au trait, nombre de pièces, bouton **Nouvelle partie**.

## Prérequis et installation

| Élément | Version |
|---|---|
| Unity | **6000.6.7f1** (Unity 6) |
| Packages | modules Unity standards + `com.unity.test-framework` 1.8.0 (inclus) |

1. Installer la version d'Unity ci-dessus via Unity Hub.
2. Dans Unity Hub : **Add → Add project from disk** et choisir le dossier du projet (celui qui contient `Assets/`, `Packages/` et `ProjectSettings/`).
3. Laisser Unity importer le projet (le dossier `Library/` est regénéré automatiquement).

## Lancer une partie

1. Ouvrir la scène `Assets/Scenes/Game_2Joueurs.unity`.
2. Appuyer sur **Play**.
3. Cliquer sur une pièce du joueur au trait, puis sur une case verte pour jouer.

| Action | Effet |
|---|---|
| Clic gauche sur une pièce qui a un coup légal | La sélectionne (case jaune) et affiche ses destinations (cases vertes) |
| Clic gauche sur une case verte | Joue le coup (animé) |
| Clic sur une autre pièce jouable | Change la sélection |
| Bouton **Nouvelle partie** | Recommence une partie |

**Notation des cases :** colonne `a`–`h`, ligne `1`–`8` (`a1` = coin bas-gauche). Un coup s'écrit `b3-b4`, une prise `a1xc3xe5`.

### Reconstruire le plateau dans la scène

Menu **Dama → Construire plateau et pions dans la scène** : crée les 64 cases et les 24 pions à partir de prefabs
(`Assets/Dama/Prefabs`, créés par cette commande s'ils n'existent pas). Sauvegarder ensuite la scène (`Ctrl+S`).

## Règles implémentées

Le preset par défaut est l'asset `Assets/Dama/Rules/MoroccanRules.asset` (classe `RuleSet`).

**Principe général**

- Plateau 8×8, pièces sur les **cases sombres** (`ligne + colonne` pair), **3 rangées** de départ par camp → **12 pions par camp** (24 au total).
- Un **pion** avance en diagonale vers l'avant, d'une case, et prend uniquement vers l'avant.
- Une **dama (dame)** est volante : elle se déplace et prend à longue portée sur les diagonales.
- Un pion qui atteint la **dernière rangée** devient dame.
- Une prise multiple enchaîne les sauts ; chaque pièce n'est prise qu'une fois et reste sur le plateau (comme obstacle) jusqu'à la fin du coup.
- Une dame ne peut jamais sauter **deux pièces d'affilée**.
- Un joueur qui n'a **aucun coup légal perd**, même s'il lui reste des pièces.
- **Nulle** : 40 demi-coups consécutifs de dame sans prise ni coup de pion.

**Paramètres modifiables** (`RuleSet`, éditables dans l'Inspector sur l'asset `MoroccanRules`)

| Paramètre | Défaut | Effet |
|---|---|---|
| `BoardSize` | `8` | Taille du plateau |
| `DiagonalMovement` | `true` | `true` : déplacements en diagonale sur cases sombres. `false` : variante orthogonale sur toutes les cases (24 pions par camp) |
| `RowsPerSide` | `3` | Nombre de rangées occupées au départ |
| `FirstRow` | `0` | Première rangée occupée (0 = rangée de fond) |
| `MenMoveSideways` | `true` | Variante orthogonale uniquement : le pion peut aussi aller de côté |
| `MenCaptureBackwards` | `false` | Le pion peut-il prendre en arrière ? |
| `FlyingKings` | `true` | Dame volante (sinon, une case à la fois) |
| `CaptureMandatory` | `false` | Prise obligatoire. **Désactivée par défaut** : le joueur peut ignorer une prise |
| `LongestCaptureMandatory` | `true` | Si la prise est obligatoire, il faut jouer la prise la plus longue (majorité) |
| `CrownedMenContinueCapture` | `false` | Un pion couronné en cours de prise continue-t-il à sauter comme dame ? |
| `MaxQuietPlies` | `40` | Seuil de la partie nulle |

## Jouer contre l'ordinateur

L'ordinateur joue les **Noirs**. Il est désactivé dans la scène fournie.

1. Dans la **Hierarchy**, sélectionner l'objet `DamaGame` (composant **Board View**).
2. Cocher **Vs Computer**.
3. Régler **Ai Depth** (1 à 6, défaut 4). Plus la profondeur est grande, plus l'ordinateur est fort et lent.

Fonctionnement : negamax + alpha-bêta, approfondissement itératif avec limite de temps (1,5 s par coup),
évaluation = matériel (pion 100 + 6 par rangée avancée, dame 300). La réflexion s'exécute dans un thread séparé : le jeu ne se fige pas.

## Architecture du projet

```
Assets/
├── Dama/
│   ├── Dama.asmdef
│   ├── Scripts/
│   │   ├── Model/            ← logique pure C# (aucune dépendance à UnityEngine)
│   │   │   ├── Piece.cs          couleur, pion/dame
│   │   │   ├── Pos.cs            case (ligne, colonne)
│   │   │   ├── Board.cs          plateau, position initiale, Apply / Undo
│   │   │   ├── Move.cs           chemin + pièces prises
│   │   │   ├── MoveGenerator.cs  coups légaux, prises multiples
│   │   │   ├── RuleSet.cs        règles configurables
│   │   │   ├── Game.cs           tour, statut (victoire / nulle), annulation
│   │   │   ├── MoveHistory.cs    pile des coups pour l'annulation
│   │   │   └── AIPlayer.cs       ordinateur (negamax + alpha-bêta)
│   │   └── View/             ← scripts Unity (MonoBehaviour)
│   │       ├── BoardView.cs      clics, animations, interface, tour de l'IA
│   │       ├── PieceView.cs      lien pion du modèle ↔ objet de la scène
│   │       ├── SquareClick.cs    case cliquable (ligne / colonne)
│   │       └── RuleSetAsset.cs   règles éditables (ScriptableObject)
│   ├── Editor/
│   │   └── DamaBoardBuilder.cs   menu « Dama → Construire plateau et pions »
│   ├── Rules/MoroccanRules.asset
│   ├── colooor/              ← matériaux (cases, pions, couronne)
│   └── Tests/Editor/
│       └── DamaTests.cs      ← tests NUnit du modèle
└── Scenes/
    └── Game_2Joueurs.unity
```

Principe : la **vue ne contient aucune règle**. Elle demande tout à `Game` / `MoveGenerator`
et ne fait qu'afficher et animer.

## Tests

Les tests sont dans `Assets/Dama/Tests/Editor/DamaTests.cs` (NUnit, mode **EditMode**, 12 tests).

1. Ouvrir **Window → General → Test Runner**.
2. Onglet **EditMode**.
3. Cliquer sur **Run All**.

La liste des points de test, le lien avec chaque test automatisé, la vérification manuelle dans Unity
et l'état de couverture se trouvent dans **[`TESTS.md`](TESTS.md)**.

## Limites connues

- Il n'y a pas de bouton **Annuler** dans l'interface : `BoardView.Undo()` existe mais n'est reliée à aucun contrôle (l'annulation est testée seulement au niveau du modèle).
- Pendant l'animation d'une prise en diagonale, la pièce prise ne disparaît qu'à la fin du coup (`BoardView.OnSegment` ne gère que les segments horizontaux / verticaux). L'état final est correct.
- La prise est facultative par défaut (`CaptureMandatory = false`) ; pour la rendre obligatoire, modifier l'asset `MoroccanRules`.
- Le projet n'a qu'une scène (deux joueurs) ; le mode ordinateur s'active depuis l'Inspector, pas depuis un menu.
