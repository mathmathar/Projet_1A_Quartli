using System;

namespace QuantikModel.evenement
{
    public class ErreurPosePieceEventArgs : EventArgs
    {
        public Coordonnee CoordonneePiece { get; }

        public ErreurPosePieceEventArgs(Coordonnee CoordonneePiece) => this.CoordonneePiece = CoordonneePiece;
    }
}

