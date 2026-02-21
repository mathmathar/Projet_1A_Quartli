using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuantikModel
{
    public class ChargeurStub : IChargeur
    {
        public ChargeurStub() { }

        public List<PartieJouer> ChargementHistoriquePartie()
        {
            List<PartieJouer> historiqueParties = new List<PartieJouer>();
            historiqueParties.Add(new PartieJouer("Alice", "Bob", 1, "Rouge", "Bleu", 10));
            historiqueParties.Add(new PartieJouer("Alice", "Charlie", 2, "Rouge", "Bleu", 8));
            historiqueParties.Add(new PartieJouer("Bob", "Charlie", 1, "Rouge", "Bleu", 12));
            return historiqueParties;
        }

        public List<Joueur> ChargementJoueurs()
        {
            List<Joueur> joueurs = new List<Joueur>();
            joueurs.Add(new Joueur("Alice", 5));
            joueurs.Add(new Joueur("Bob", 3));
            joueurs.Add(new Joueur("Charlie", 2));
            return joueurs;
        }

        public List<String> ChargementPseudoInterdi()
        {
            List<String> pseudosInterdis = new List<String>();
            pseudosInterdis.Add("");
            pseudosInterdis.Add("Robot");
            return pseudosInterdis;
        }
    }
    
}
