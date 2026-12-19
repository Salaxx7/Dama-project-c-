using UnityEngine;

namespace Dama
{
    /// <summary>
    /// Attache a chaque cube-case de la scene. row/col sont visibles dans l'Inspector.
    /// La couleur de base est celle du material du cube : change-le dans l'editeur.
    /// </summary>
    public class SquareClick : MonoBehaviour
    {
        public int row;
        public int col;

        Renderer rend;
        Color baseColor;
        bool ready;

        public Pos Pos { get { return new Pos(row, col); } }

        void Awake() { Prepare(); }

        void Prepare()
        {
            if (ready) return;
            rend = GetComponent<Renderer>();
            baseColor = rend.sharedMaterial.color;
            ready = true;
        }

        // utilise seulement si le plateau doit etre construit par le code (secours)
        public void Init(Pos pos, Color color, Material baseMat)
        {
            row = pos.Row; col = pos.Col;
            rend = GetComponent<Renderer>();
            rend.sharedMaterial = baseMat;
            baseColor = color;
            ready = true;
            SetColor(color);
        }

        public void SetColor(Color c) { Prepare(); rend.material.color = c; }
        public void ResetColor() { Prepare(); rend.material.color = baseColor; }
    }
}
