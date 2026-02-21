using System;

namespace QuantikModel.evenement
{
    public class ChoixCouleurDifferenteEventArgs : EventArgs
    {

        public string? couleur1 { get; }
        public string? couleur2 { get; }
        public ChoixCouleurDifferenteEventArgs(string? couleur1, string? couleur2)
        {
            this.couleur1 = couleur1;
            this.couleur2 = couleur2;
        }
    }
}
