using System;

namespace QuantikModel.evenement
{
    public class PremierJoueurAJouerInvalideEventArgs : EventArgs
    {
        public int? NumeroJoueurQuiCommenceLaPartie { get; }
        public PremierJoueurAJouerInvalideEventArgs(int? numeroJoueurQuiCommenceLaPartie) => this.NumeroJoueurQuiCommenceLaPartie = numeroJoueurQuiCommenceLaPartie;
    }
}
