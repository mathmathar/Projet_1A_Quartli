using System;

namespace QuantikModel
{
    public interface IChargeur
    {
        public List<PartieJouer> ChargementHistoriquePartie();

        public List<Joueur> ChargementJoueurs();

        public List<String> ChargementPseudoInterdi();
    }
}
