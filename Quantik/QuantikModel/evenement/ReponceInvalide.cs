using System;

namespace QuantikModel.evenement
{
    public class ReponseInvalideEventArgs : EventArgs
    {

        public char Reponse { get; }
        public ReponseInvalideEventArgs(char reponse) => this.Reponse = reponse;
    }
}
