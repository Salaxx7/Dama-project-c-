using System;

namespace Dama
{
    /// <summary>Regles configurables. Valeurs par defaut = Dama marocaine.</summary>
    [Serializable]
    public class RuleSet
    {
        public int BoardSize = 8;
        public bool DiagonalMovement = true;   // pions et dames en diagonale, sur les cases sombres ((ligne+colonne) pair)
        public int RowsPerSide = 3;            // 3 lignes de 8 pions = 24 pions par camp
        public int FirstRow = 0;               // 1ere ligne occupee (0 = ligne de fond)

        public bool MenMoveSideways = true;    // pion : avance ou de cote, jamais en arriere
        public bool MenCaptureBackwards = false;
        public bool FlyingKings = true;        // dama : deplacement et prise a longue portee
        public bool CaptureMandatory = false;   // le joueur peut ignorer une prise
        public bool LongestCaptureMandatory = true;   // majorite (utilise seulement si la prise est obligatoire)
        public bool CrownedMenContinueCapture = false; // un pion couronne en cours de prise continue-t-il en dama ?

        public int MaxQuietPlies = 40;         // nul : N coups de dama sans prise ni coup de pion

        public static RuleSet Moroccan() { return new RuleSet(); }
    }
}
