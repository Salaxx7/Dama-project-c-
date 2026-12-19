using UnityEngine;

namespace Dama
{
    /// <summary>
    /// Pion place dans la scene. color + startRow/startCol disent a quel pion du modele
    /// il correspond au debut de la partie. kingCrown = objet affiche quand le pion devient dama.
    /// </summary>
    public class PieceView : MonoBehaviour
    {
        public PlayerColor color;
        public int startRow;
        public int startCol;
        public GameObject kingCrown;

        public Pos StartPos { get { return new Pos(startRow, startCol); } }

        public void SetKing(bool king)
        {
            if (kingCrown != null) kingCrown.SetActive(king);
        }
    }
}
