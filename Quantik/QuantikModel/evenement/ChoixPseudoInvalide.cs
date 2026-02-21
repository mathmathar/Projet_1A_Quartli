using System;

namespace QuantikModel.evenement
{
    public class ChoixPseudoInvalideEventArgs : EventArgs
    {
        public string? Pseudo { get; }
        public ChoixPseudoInvalideEventArgs(string? pseudo) => this.Pseudo = pseudo;
    }
}
