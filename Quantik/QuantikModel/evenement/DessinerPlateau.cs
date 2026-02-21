using System;

namespace QuantikModel.evenement
{
    public class DessinerPlateauEventArgs : EventArgs
    {
        public Piece[] plateau { get; }
        public DessinerPlateauEventArgs(Piece[] plateau) => this.plateau = plateau;
    }
}
