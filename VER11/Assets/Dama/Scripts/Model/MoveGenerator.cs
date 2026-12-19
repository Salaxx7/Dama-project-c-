using System.Collections.Generic;

namespace Dama
{
    public static class MoveGenerator
    {
        public static List<Move> GetLegalMoves(Board board, PlayerColor player, RuleSet rules)
        {
            var captures = new List<Move>();
            for (int r = 0; r < board.Size; r++)
                for (int c = 0; c < board.Size; c++)
                {
                    var piece = board.Get(r, c);
                    if (piece == null || piece.Color != player) continue;
                    var pos = new Pos(r, c);
                    Jump(board, pos, pos, piece.IsKing, false, player, rules,
                         new List<Pos> { pos }, new List<Pos>(), captures);
                }

            if (captures.Count > 0 && rules.CaptureMandatory)
            {
                if (rules.LongestCaptureMandatory)
                {
                    int max = 0;
                    foreach (var m in captures) if (m.Captured.Count > max) max = m.Captured.Count;
                    captures.RemoveAll(m => m.Captured.Count < max);
                }
                return captures;
            }

            var result = captures;   // si la prise n'est pas obligatoire : prises + coups simples
            for (int r = 0; r < board.Size; r++)
                for (int c = 0; c < board.Size; c++)
                {
                    var piece = board.Get(r, c);
                    if (piece == null || piece.Color != player) continue;
                    AddSimpleMoves(board, new Pos(r, c), piece, rules, result);
                }
            return result;
        }

        // ---------- directions ----------
        static readonly Pos[] Orthogonal = { new Pos(1, 0), new Pos(-1, 0), new Pos(0, 1), new Pos(0, -1) };
        static readonly Pos[] Diagonal = { new Pos(1, 1), new Pos(1, -1), new Pos(-1, 1), new Pos(-1, -1) };

        static Pos[] MoveDirs(bool king, PlayerColor player, RuleSet rules)
        {
            int f = player.Forward();
            if (rules.DiagonalMovement)
                return king ? Diagonal : new[] { new Pos(f, 1), new Pos(f, -1) };
            if (king) return Orthogonal;
            if (rules.MenMoveSideways) return new[] { new Pos(f, 0), new Pos(0, 1), new Pos(0, -1) };
            return new[] { new Pos(f, 0) };
        }

        static Pos[] CaptureDirs(bool king, PlayerColor player, RuleSet rules)
        {
            int f = player.Forward();
            if (rules.DiagonalMovement)
            {
                if (king || rules.MenCaptureBackwards) return Diagonal;
                return new[] { new Pos(f, 1), new Pos(f, -1) };
            }
            if (king || rules.MenCaptureBackwards) return Orthogonal;
            return new[] { new Pos(f, 0), new Pos(0, 1), new Pos(0, -1) };
        }

        // ---------- coups simples ----------
        static void AddSimpleMoves(Board b, Pos pos, Piece piece, RuleSet rules, List<Move> result)
        {
            bool flying = piece.IsKing && rules.FlyingKings;
            foreach (var d in MoveDirs(piece.IsKing, piece.Color, rules))
            {
                var q = pos + d;
                while (b.Inside(q) && b[q] == null)
                {
                    result.Add(new Move(new[] { pos, q }, new Pos[0]));
                    if (!flying) break;
                    q = q + d;
                }
            }
        }

        // ---------- prises : recherche recursive ----------
        // La case de depart est consideree vide ; les pieces deja prises restent
        // sur le plateau (obstacles) jusqu'a la fin du coup et ne peuvent pas etre reprises.
        static bool IsEmpty(Board b, Pos p, Pos origin) { return p == origin || b[p] == null; }

        static void Jump(Board b, Pos origin, Pos pos, bool king, bool crowned, PlayerColor player,
                         RuleSet rules, List<Pos> path, List<Pos> caps, List<Move> results)
        {
            bool extended = false;
            bool flying = king && rules.FlyingKings;

            foreach (var d in CaptureDirs(king, player, rules))
            {
                var p = pos + d;
                if (flying) while (b.Inside(p) && IsEmpty(b, p, origin)) p = p + d;
                if (!b.Inside(p)) continue;

                var target = b[p];
                if (target == null || target.Color == player || caps.Contains(p)) continue;

                var q = p + d;
                while (b.Inside(q) && IsEmpty(b, q, origin))
                {
                    extended = true;
                    bool crownsNow = !king && rules.CrownedMenContinueCapture && q.Row == b.CrownRow(player);
                    path.Add(q); caps.Add(p);
                    Jump(b, origin, q, king || crownsNow, crowned || crownsNow, player, rules, path, caps, results);
                    path.RemoveAt(path.Count - 1); caps.RemoveAt(caps.Count - 1);
                    if (!flying) break;
                    q = q + d;
                }
            }

            if (!extended && caps.Count > 0) results.Add(new Move(path, caps, crowned));
        }
    }
}
