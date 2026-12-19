using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Dama.Tests
{
    public class DamaTests
    {
        // regles par defaut : diagonales, prise non obligatoire
        static RuleSet Diag(bool mandatory = false)
        {
            var r = RuleSet.Moroccan();
            r.CaptureMandatory = mandatory;
            return r;
        }
        // variante orthogonale (anciennes regles)
        static RuleSet Ortho(bool mandatory = false)
        {
            var r = RuleSet.Moroccan();
            r.DiagonalMovement = false;
            r.CaptureMandatory = mandatory;
            return r;
        }

        // ---------------- position de depart ----------------
        [Test]
        public void StartPosition_12PerSide_OnDarkSquares_3Rows()
        {
            var b = Board.CreateInitial(Diag());
            Assert.AreEqual(12, b.Count(PlayerColor.White));
            Assert.AreEqual(12, b.Count(PlayerColor.Black));
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var p = b.Get(r, c);
                    if (p == null) continue;
                    Assert.AreEqual(0, (r + c) % 2, "pion sur case claire en " + new Pos(r, c));
                    Assert.AreEqual(r <= 2 ? PlayerColor.White : PlayerColor.Black, p.Color);
                    Assert.IsTrue(r <= 2 || r >= 5);
                }
            Assert.IsNotNull(b.Get(0, 0));   // coin bas-gauche occupe (comme sur la photo)
            Assert.IsNull(b.Get(0, 1));
        }

        // ---------------- diagonales ----------------
        [Test]
        public void Man_MovesDiagonallyForward_Only()
        {
            var b = Board.CreateEmpty(8);
            b.Place(2, 2, PlayerColor.White);
            b.Place(7, 7, PlayerColor.Black);
            var moves = MoveGenerator.GetLegalMoves(b, PlayerColor.White, Diag());
            Assert.AreEqual(2, moves.Count);
            Assert.IsTrue(moves.Any(m => m.End == new Pos(3, 1)));
            Assert.IsTrue(moves.Any(m => m.End == new Pos(3, 3)));
        }

        [Test]
        public void Man_CapturesDiagonally()
        {
            var b = Board.CreateEmpty(8);
            b.Place(2, 2, PlayerColor.White);
            b.Place(3, 3, PlayerColor.Black);
            var moves = MoveGenerator.GetLegalMoves(b, PlayerColor.White, Diag(true));
            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual(new Pos(4, 4), moves[0].End);
        }

        [Test]
        public void Man_CannotCaptureBackwards_ByDefault()
        {
            var b = Board.CreateEmpty(8);
            b.Place(3, 3, PlayerColor.White);
            b.Place(2, 2, PlayerColor.Black);
            var moves = MoveGenerator.GetLegalMoves(b, PlayerColor.White, Diag());
            Assert.IsTrue(moves.All(m => m.Captured.Count == 0));
        }

        [Test]
        public void FlyingKing_MovesAndCapturesAlongDiagonals()
        {
            var b = Board.CreateEmpty(8);
            b.Place(0, 0, PlayerColor.White, true);
            b.Place(3, 3, PlayerColor.Black);
            var moves = MoveGenerator.GetLegalMoves(b, PlayerColor.White, Diag(true));
            Assert.IsTrue(moves.All(m => m.Captured.Count == 1));
            Assert.IsTrue(moves.Any(m => m.End == new Pos(4, 4)));
            Assert.IsTrue(moves.Any(m => m.End == new Pos(7, 7)));
        }

        [Test]
        public void OptionalCapture_PlayerMayIgnoreTheCapture()
        {
            var b = Board.CreateEmpty(8);
            b.Place(2, 2, PlayerColor.White);
            b.Place(3, 3, PlayerColor.Black);
            var moves = MoveGenerator.GetLegalMoves(b, PlayerColor.White, Diag(false));
            Assert.IsTrue(moves.Any(m => m.Captured.Count > 0));
            Assert.IsTrue(moves.Any(m => m.Captured.Count == 0));
        }

        [Test]
        public void MultiJump_Diagonal_EachPieceCapturedOnce()
        {
            var b = Board.CreateEmpty(8);
            b.Place(0, 0, PlayerColor.White);
            b.Place(1, 1, PlayerColor.Black);
            b.Place(3, 3, PlayerColor.Black);
            b.Place(5, 3, PlayerColor.Black);   // 3e saut : (4,4) -> (6,2)
            var g = new Game(Diag(true), b, PlayerColor.White);

            Assert.AreEqual(1, g.LegalMoves.Count);
            var m = g.LegalMoves[0];
            Assert.AreEqual(3, m.Captured.Count);
            Assert.AreEqual(3, new HashSet<Pos>(m.Captured).Count);

            Assert.IsTrue(g.TryApply(m));
            Assert.AreEqual(0, g.Board.Count(PlayerColor.Black));
        }

        [Test]
        public void Man_IsCrowned_OnLastRow()
        {
            var b = Board.CreateEmpty(8);
            b.Place(6, 2, PlayerColor.White);
            b.Place(0, 6, PlayerColor.Black);
            var g = new Game(Diag(), b, PlayerColor.White);
            var mv = g.LegalMoves.First(m => m.End == new Pos(7, 3));
            Assert.IsTrue(g.TryApply(mv));
            Assert.IsTrue(g.Board.Get(7, 3).IsKing);
        }

        [Test]
        public void PlayerWithNoLegalMove_Loses_EvenWithPiecesLeft()
        {
            var b = Board.CreateEmpty(8);
            b.Place(0, 0, PlayerColor.Black);   // bord : aucune case devant lui
            b.Place(5, 5, PlayerColor.White);
            var g = new Game(Diag(), b, PlayerColor.Black);
            Assert.AreEqual(GameStatus.WhiteWins, g.Status);
        }

        // ---------------- variante orthogonale (anciennes regles) ----------------
        [Test]
        public void Ortho_MandatoryCapture_OffersNoSimpleMove()
        {
            var b = Board.CreateEmpty(8);
            b.Place(3, 3, PlayerColor.White);
            b.Place(4, 3, PlayerColor.Black);
            b.Place(1, 0, PlayerColor.White);
            b.Place(7, 7, PlayerColor.Black);
            var moves = MoveGenerator.GetLegalMoves(b, PlayerColor.White, Ortho(true));
            Assert.IsNotEmpty(moves);
            Assert.IsTrue(moves.All(m => m.Captured.Count > 0));
        }

        [Test]
        public void Ortho_King_CannotJumpTwoPiecesInARow()
        {
            var b = Board.CreateEmpty(8);
            b.Place(3, 3, PlayerColor.White, true);
            b.Place(3, 5, PlayerColor.Black);
            b.Place(3, 6, PlayerColor.Black);
            var moves = MoveGenerator.GetLegalMoves(b, PlayerColor.White, Ortho());
            Assert.IsNotEmpty(moves);
            Assert.IsTrue(moves.All(m => m.Captured.Count == 0));
        }
    }
}
