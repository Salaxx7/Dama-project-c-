namespace Dama
{
    public enum PlayerColor { White, Black }

    public static class PlayerColorExt
    {
        public static PlayerColor Opposite(this PlayerColor c)
        {
            return c == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
        }
        /// <summary>Blanc monte (+1), Noir descend (-1).</summary>
        public static int Forward(this PlayerColor c) { return c == PlayerColor.White ? 1 : -1; }
    }

    public sealed class Piece
    {
        public readonly PlayerColor Color;
        public bool IsKing;
        public Piece(PlayerColor color, bool isKing = false) { Color = color; IsKing = isKing; }
    }
}
