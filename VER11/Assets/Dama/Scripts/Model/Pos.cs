using System;

namespace Dama
{
    /// <summary>Case (ligne, colonne). Sert aussi de vecteur de direction.</summary>
    public readonly struct Pos : IEquatable<Pos>
    {
        public readonly int Row, Col;
        public Pos(int row, int col) { Row = row; Col = col; }

        public static Pos operator +(Pos a, Pos b) { return new Pos(a.Row + b.Row, a.Col + b.Col); }
        public static bool operator ==(Pos a, Pos b) { return a.Row == b.Row && a.Col == b.Col; }
        public static bool operator !=(Pos a, Pos b) { return !(a == b); }
        public bool Equals(Pos o) { return this == o; }
        public override bool Equals(object o) { return o is Pos p && this == p; }
        public override int GetHashCode() { return Row * 31 + Col; }
        public override string ToString() { return ((char)('a' + Col)).ToString() + (Row + 1); }
    }
}
