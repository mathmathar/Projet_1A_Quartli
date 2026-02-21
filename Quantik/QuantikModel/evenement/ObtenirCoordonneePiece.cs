using System;

namespace QuantikModel.evenement
{
    public class ObtenirCoordonneePieceEventArgs : EventArgs
    {
        public Coordonnee CoordonneePiece { get; }
        public ObtenirCoordonneePieceEventArgs(Coordonnee coordonnee)
        {
            this.CoordonneePiece = coordonnee;
        }
    }
}
