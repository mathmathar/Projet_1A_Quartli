using System;

namespace QuantikModel.evenement
{
    public class FinDeLaPartieEventArgs : EventArgs
    {
        public string? PseudoJoueurGagnant { get; }
        public int? NbDeCoups { get; set; }

        public FinDeLaPartieEventArgs(string? PseudoJoueurGagnant, int NbDeCoups)
        {
            this.PseudoJoueurGagnant = PseudoJoueurGagnant;
            this.NbDeCoups = NbDeCoups;
        }
    }
}

