using System.Runtime.Serialization;
using QuantikModel.evenement;

namespace QuantikModel
{
    [DataContract]
    public class Plateau
    {
        public delegate void EventHandler<in TEventArgs>(object sender, TEventArgs e) where TEventArgs : EventArgs;

        public event EventHandler<DessinerPlateauEventArgs> DessinerPlateau = null!;

        protected virtual void OnDessinerPlateau(DessinerPlateauEventArgs args)
                => DessinerPlateau?.Invoke(this, args);

        protected virtual void OnDessinerPlateau(Piece[] plateau)
            => DessinerPlateau?.Invoke(this, new DessinerPlateauEventArgs(plateau));

        [DataMember]
        private readonly Piece[] grille = new Piece[16];

        public void RecevoirPiece(int index, Piece piece)
        {
            grille[index] = piece;
        }

        public Piece RetournerPiece(int index)
            => grille[index];

        public void DessinerLePlateau()
        {
            OnDessinerPlateau(grille);
        }
    }
}
