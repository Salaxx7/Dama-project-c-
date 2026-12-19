using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Dama
{
    /// <summary>
    /// Vue Unity. Les 64 cases et les 32 pions sont de VRAIS objets de la scene
    /// (cubes / cylindres) : on peut les selectionner et les modifier dans l'editeur.
    /// Ce script ne contient aucune regle : tout passe par Game / MoveGenerator.
    /// Si les objets manquent, il les construit lui-meme.
    /// </summary>
    public class BoardView : MonoBehaviour
    {
        [Header("Objets de la scene")]
        public Transform boardRoot;      // parent des cubes-cases
        public Transform piecesRoot;     // parent des pions

        [Header("Regles (optionnel, sinon Dama marocaine)")]
        public RuleSetAsset ruleSetAsset;

        [Header("Vue")]
        public float moveTime = 0.25f;
        public float pieceHeight = 0.18f;
        public Color selectedColor = new Color(0.95f, 0.85f, 0.2f);
        public Color destinationColor = new Color(0.35f, 0.8f, 0.4f);
        public bool autoCamera = false;  // placer la camera par le code
        public bool createLight = false;

        const float PanelW = 250f;
        const float PanelH = 150f;

        Game game;
        Camera cam;
        SquareClick[,] squares;
        PieceView[,] pieceViews;
        readonly List<PieceView> allViews = new List<PieceView>();
        readonly Dictionary<Piece, PieceView> views = new Dictionary<Piece, PieceView>();
        string setupError;
        Pos? selected;
        bool busy;

        void Start()
        {
            NewGame();
        }

        // ------------------------------------------------------------ partie
        void NewGame()
        {
            StopAllCoroutines();
            busy = false; selected = null; setupError = null;

            RuleSet rules = ruleSetAsset != null ? ruleSetAsset.rules : RuleSet.Moroccan();
            game = new Game(rules);

            SetupScene(rules.BoardSize);
            if (!CollectSquares(rules.BoardSize)) return;
            if (!BindPieces()) return;
            SyncPieces();
            RefreshColors();
        }

        void SetupScene(int size)
        {
            if (cam == null) cam = Camera.main;
            bool place = autoCamera;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
                place = true;
            }
            if (place)
            {
                float c = (size - 1) / 2f;
                cam.transform.position = new Vector3(c, size * 1.15f, -size * 0.35f);
                cam.transform.LookAt(new Vector3(c, 0f, c));
            }
            if (createLight && GameObject.Find("DamaLight") == null)
            {
                var l = new GameObject("DamaLight").AddComponent<Light>();
                l.type = LightType.Directional;
                l.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
            }
        }

        // Position monde du dessus d'une case : les pions suivent le plateau meme s'il est deplace.
        Vector3 Cell(Pos p, float y)
        {
            Vector3 s = new Vector3(p.Col, 0f, p.Row);
            if (squares != null && p.Row < squares.GetLength(0) && p.Col < squares.GetLength(1)
                && squares[p.Row, p.Col] != null)
                s = squares[p.Row, p.Col].transform.position;
            return new Vector3(s.x, s.y + y, s.z);
        }

        // ------------------------------------------------------------ cases
        // Les 64 cases sont de vrais cubes dans la scene (menu Dama > Construire plateau et pions).
        const string Hint = " -> menu Dama > Construire plateau et pions dans la scene.";

        bool Fail(string msg)
        {
            setupError = msg + Hint;
            Debug.LogError("Dama : " + setupError);
            return false;
        }

        bool CollectSquares(int size)
        {
            if (boardRoot == null) return Fail("'Board Root' est vide sur DamaGame");
            SquareClick[] list = boardRoot.GetComponentsInChildren<SquareClick>(true);
            if (list.Length != size * size)
                return Fail(list.Length + " cases trouvees sous Board Root, il en faut " + size * size);

            squares = new SquareClick[size, size];
            foreach (var s in list)
                if (s.row >= 0 && s.row < size && s.col >= 0 && s.col < size) squares[s.row, s.col] = s;
            return true;
        }

        // ------------------------------------------------------------ pions
        // Relie chaque pion du modele a un pion (objet) de la scene : meme couleur + case de depart.
        bool BindPieces()
        {
            if (piecesRoot == null) return Fail("'Pieces Root' est vide sur DamaGame");

            allViews.Clear(); views.Clear();
            allViews.AddRange(piecesRoot.GetComponentsInChildren<PieceView>(true));
            var free = new List<PieceView>(allViews);
            var board = game.Board;

            for (int r = 0; r < board.Size; r++)
                for (int c = 0; c < board.Size; c++)
                {
                    var piece = board.Get(r, c);
                    if (piece == null) continue;

                    PieceView v = free.Find(x => x.color == piece.Color && x.startRow == r && x.startCol == c);
                    if (v == null) v = free.Find(x => x.color == piece.Color);
                    if (v == null) return Fail("il manque un pion " + piece.Color + " dans la scene (case " + new Pos(r, c) + ")");
                    free.Remove(v);
                    views[piece] = v;
                }
            return true;
        }

        // Place chaque pion sur sa case ; cache ceux qui sont pris.
        void SyncPieces()
        {
            int n = game.Board.Size;
            pieceViews = new PieceView[n, n];
            foreach (var v in allViews) v.gameObject.SetActive(false);

            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                {
                    var piece = game.Board.Get(r, c);
                    if (piece == null) continue;
                    PieceView v = views[piece];
                    v.gameObject.SetActive(true);
                    v.transform.position = Cell(new Pos(r, c), pieceHeight);
                    v.SetKing(piece.IsKing);
                    pieceViews[r, c] = v;
                }
        }

        // ------------------------------------------------------------ cases allumees
        void RefreshColors()
        {
            foreach (var sq in squares) if (sq != null) sq.ResetColor();
            if (!selected.HasValue || game.Status != GameStatus.Playing) return;

            var s = squares[selected.Value.Row, selected.Value.Col];
            if (s != null) s.SetColor(selectedColor);
            foreach (var m in game.LegalMoves)
                if (m.Start == selected.Value)
                {
                    var d = squares[m.End.Row, m.End.Col];
                    if (d != null) d.SetColor(destinationColor);
                }
        }

        // ------------------------------------------------------------ clics
        void Update()
        {
            if (game == null || setupError != null || busy || game.Status != GameStatus.Playing) return;
            if (!Input.GetMouseButtonDown(0)) return;
            // on ignore le clic seulement s'il tombe sur le panneau (en haut a droite)
            Vector3 mp = Input.mousePosition;
            if (mp.x > Screen.width - PanelW && Screen.height - mp.y < PanelH) return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                var sq = hit.collider.GetComponentInParent<SquareClick>();
                if (sq != null) OnSquare(sq.Pos);
            }
        }

        void OnSquare(Pos p)
        {
            if (selected.HasValue)
            {
                Move chosen = null;
                foreach (var m in game.LegalMoves)
                    if (m.Start == selected.Value && m.End == p) { chosen = m; break; }
                if (chosen != null)
                {
                    selected = null;
                    RefreshColors();
                    StartCoroutine(PlayMove(chosen));
                    return;
                }
            }

            bool hasMoves = false;
            foreach (var m in game.LegalMoves) if (m.Start == p) { hasMoves = true; break; }
            selected = hasMoves ? p : (Pos?)null;
            RefreshColors();
        }

        // ------------------------------------------------------------ jouer + animer
        IEnumerator PlayMove(Move m)
        {
            busy = true;
            PieceView view = pieceViews[m.Start.Row, m.Start.Col];

            if (!game.TryApply(m)) { busy = false; yield break; }

            yield return Animate(view, m);
            SyncPieces();
            RefreshColors();
            busy = false;
        }

        IEnumerator Animate(PieceView view, Move m)
        {
            if (view == null) yield break;
            Transform tr = view.transform;
            float y = pieceHeight;

            for (int i = 1; i < m.Path.Count; i++)
            {
                Vector3 a = Cell(m.Path[i - 1], y), b = Cell(m.Path[i], y);
                for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
                {
                    tr.position = Vector3.Lerp(a, b, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.25f;
                    yield return null;
                }
                tr.position = b;

                foreach (var cap in m.Captured)
                    if (OnSegment(m.Path[i - 1], m.Path[i], cap) && pieceViews[cap.Row, cap.Col] != null)
                    {
                        pieceViews[cap.Row, cap.Col].gameObject.SetActive(false);
                        pieceViews[cap.Row, cap.Col] = null;
                    }
            }
        }

        static bool OnSegment(Pos a, Pos b, Pos c)
        {
            if (a.Row == b.Row && c.Row == a.Row)
                return c.Col > Mathf.Min(a.Col, b.Col) && c.Col < Mathf.Max(a.Col, b.Col);
            if (a.Col == b.Col && c.Col == a.Col)
                return c.Row > Mathf.Min(a.Row, b.Row) && c.Row < Mathf.Max(a.Row, b.Row);
            return false;
        }

        // ------------------------------------------------------------ interface
        string StatusText()
        {
            switch (game.Status)
            {
                case GameStatus.WhiteWins: return "Les Blancs gagnent !";
                case GameStatus.BlackWins: return "Les Noirs gagnent !";
                case GameStatus.Draw: return "Partie nulle";
            }
            string who = game.Current == PlayerColor.White ? "Blancs" : "Noirs";
            return "Tour : " + who
                 + "\nBlancs : " + game.Board.Count(PlayerColor.White)
                 + "   Noirs : " + game.Board.Count(PlayerColor.Black);
        }

        void OnGUI()
        {
            if (setupError != null)
            {
                GUI.skin.label.fontSize = 18;
                GUI.Label(new Rect(20, 20, Screen.width - 40, 120), "Dama : " + setupError);
                return;
            }
            if (game == null) return;
            GUI.skin.label.fontSize = 16;
            GUI.skin.button.fontSize = 16;

            GUILayout.BeginArea(new Rect(Screen.width - PanelW, 0, PanelW, PanelH), GUI.skin.box);
            GUILayout.Label(StatusText());
            if (GUILayout.Button("Nouvelle partie")) NewGame();
            
            GUILayout.EndArea();
        }
    }
}
