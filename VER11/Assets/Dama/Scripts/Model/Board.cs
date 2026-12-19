using System.Collections.Generic;
using System.Text;

namespace Dama
{
    public sealed class Board
    {
        public readonly int Size;
        readonly Piece[,] cells;

        public Board(int size) { Size = size; cells = new Piece[size, size]; }

        public static Board CreateEmpty(int size) { return new Board(size); }

        public static Board CreateInitial(RuleSet rules)
        {
            var b = new Board(rules.BoardSize);
            for (int i = 0; i < rules.RowsPerSide; i++)
                for (int c = 0; c < b.Size; c++)
                {
                    int wr = rules.FirstRow + i, br = b.Size - 1 - rules.FirstRow - i;
                    if (!rules.DiagonalMovement || (wr + c) % 2 == 0) b.Place(wr, c, PlayerColor.White);
                    if (!rules.DiagonalMovement || (br + c) % 2 == 0) b.Place(br, c, PlayerColor.Black);
                }
            return b;
        }

        public Piece this[Pos p]
        {
            get { return cells[p.Row, p.Col]; }
            set { cells[p.Row, p.Col] = value; }
        }
        public Piece Get(int row, int col) { return cells[row, col]; }
        public bool Inside(Pos p) { return p.Row >= 0 && p.Row < Size && p.Col >= 0 && p.Col < Size; }
        public int CrownRow(PlayerColor c) { return c == PlayerColor.White ? Size - 1 : 0; }

        public void Place(int row, int col, PlayerColor color, bool king = false)
        {
            cells[row, col] = new Piece(color, king);
        }

        public int Count(PlayerColor color)
        {
            int n = 0;
            foreach (var p in cells) if (p != null && p.Color == color) n++;
            return n;
        }

        public Board Clone()
        {
            var b = new Board(Size);
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                {
                    var p = cells[r, c];
                    if (p != null) b.cells[r, c] = new Piece(p.Color, p.IsKing);
                }
            return b;
        }

        /// <summary>Joue le coup (suppose legal).</summary>
        public void Apply(Move m)
        {
            var piece = this[m.Start];
            foreach (var c in m.Captured) this[c] = null;
            this[m.Start] = null;
            this[m.End] = piece;
            if (!piece.IsKing && (m.Crowns || m.End.Row == CrownRow(piece.Color)))
                piece.IsKing = true;
        }

        /// <summary>Representation texte (comparaison de positions dans les tests).</summary>
        public string Snapshot()
        {
            var sb = new StringBuilder();
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    var p = cells[r, c];
                    sb.Append(p == null ? '.' : p.Color == PlayerColor.White ? (p.IsKing ? 'W' : 'w') : (p.IsKing ? 'B' : 'b'));
                }
                sb.Append('/');
            }
            return sb.ToString();
        }
    }
}
