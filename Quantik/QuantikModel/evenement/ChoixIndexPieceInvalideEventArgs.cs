using System;

namespace QuantikModel.evenement
{
    public class ChoixIndexPieceInvalideEventArgs : EventArgs
    {
        public int Index { get; }
        public ChoixIndexPieceInvalideEventArgs(int index) => this.Index = index;
    }

}
