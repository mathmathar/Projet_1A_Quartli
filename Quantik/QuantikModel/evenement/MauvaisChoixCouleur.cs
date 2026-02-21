using System;

namespace QuantikModel.evenement
{
    public class MauvaisChoixCouleurEventArgs : EventArgs
    {
        public string? Couleur { get; }
        public MauvaisChoixCouleurEventArgs(string? couleur) => this.Couleur = couleur;
    }
}
