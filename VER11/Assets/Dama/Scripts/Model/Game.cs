using System.Collections.Generic;

namespace Dama
{
    public enum GameStatus { Playing, WhiteWins, BlackWins, Draw }

    public sealed class Game
    {
        public Board Board { get; private set; }
        public RuleSet Rules { get; private set; }
        public PlayerColor Current { get; private set; }
        public GameStatus Status { get; private set; }
        public IReadOnlyList<Move> LegalMoves { get { return legal; } }

        List<Move> legal = new List<Move>();
        int quiet;   // coups consecutifs de dama sans prise

        public Game(RuleSet rules) : this(rules, Board.CreateInitial(rules), PlayerColor.White) { }

        public Game(RuleSet rules, Board board, PlayerColor start)
        {
            Rules = rules; Board = board; Current = start;
            Refresh();
        }

        void Refresh()
        {
            legal = MoveGenerator.GetLegalMoves(Board, Current, Rules);
            if (legal.Count == 0)   // plus de pieces ou plus de coup = defaite
                Status = Current == PlayerColor.White ? GameStatus.BlackWins : GameStatus.WhiteWins;
            else if (quiet >= Rules.MaxQuietPlies)
                Status = GameStatus.Draw;
            else
                Status = GameStatus.Playing;
        }

        public bool TryApply(Move move)
        {
            if (move == null || Status != GameStatus.Playing) return false;

            Move chosen = null;
            foreach (var m in legal) if (m.Equals(move)) { chosen = m; break; }
            if (chosen == null) return false;

            bool wasKing = Board[chosen.Start].IsKing;
            Board.Apply(chosen);
            quiet = (chosen.Captured.Count > 0 || !wasKing) ? 0 : quiet + 1;

            Current = Current.Opposite();
            Refresh();
            return true;
        }
    }
}
