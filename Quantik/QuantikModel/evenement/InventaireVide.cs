using System;

namespace QuantikModel.evenement
{
    public class InventaireVideEventArgs : EventArgs
    {
        public string Pseudo { get; }
        public InventaireVideEventArgs(string pseudo) => this.Pseudo = pseudo;
    }
}
