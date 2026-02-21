using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;


namespace QuantikModel.evenement
{
    internal class Chargeur
    {
        public Chargeur() { }

        public List<PartieJouee> ChargementHistoriquePartie()
        {
            List<PartieJouee> historiqueParties = new List<PartieJouee>();

            return historiqueParties;
        }

        public List<Joueur> ChargementJoueur()
        {
            List<Joueur> joueurs = new List<Joueur>();


            return joueurs;
        }

        public List<String?> ChargementPseudonymeInterdit()
        {
            List<String?> pseudonymeInterdit = new();

            return pseudonymeInterdit;
        }
    }
}