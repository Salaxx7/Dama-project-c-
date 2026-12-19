using System;
using System.Collections.Generic;

namespace Dama
{
    public sealed class Move : IEquatable<Move>
    {
        public readonly List<Pos> Path;       // Path[0] = depart, puis chaque case d'atterrissage
        public readonly List<Pos> Captured;   // cases des pieces prises
        public readonly bool Crowns;          // couronne pendant la prise (regle CrownedMenContinueCapture)

        public Move(IEnumerable<Pos> path, IEnumerable<Pos> captured, bool crowns = false)
        {
            Path = new List<Pos>(path);
            Captured = new List<Pos>(captured);
            Crowns = crowns;
        }

        public Pos Start { get { return Path[0]; } }
        public Pos End { get { return Path[Path.Count - 1]; } }

        public bool Equals(Move o)
        {
            if (o == null || o.Path.Count != Path.Count) return false;
            for (int i = 0; i < Path.Count; i++) if (Path[i] != o.Path[i]) return false;
            return true;
        }
        public override bool Equals(object obj) { return Equals(obj as Move); }
        public override int GetHashCode()
        {
            int h = 17;
            foreach (var p in Path) h = h * 31 + p.GetHashCode();
            return h;
        }

        /// <summary>Notation simple : b3-b4 (coup) ou b2xb4xb6 (prise).</summary>
        public override string ToString()
        {
            string sep = Captured.Count > 0 ? "x" : "-";
            var parts = new string[Path.Count];
            for (int i = 0; i < parts.Length; i++) parts[i] = Path[i].ToString();
            return string.Join(sep, parts);
        }
    }
}
