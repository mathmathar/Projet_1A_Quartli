using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuantikModel;

namespace Persistance
{
    public class ChargeurStub : IChargeur
    {
        public ChargeurStub(string chemin) { }

        public List<PartieJouee> ChargementHistoriquePartie()
        {
            Plateau plateau = new Plateau();
            List<PartieJouee> historiqueParties = new List<PartieJouee>();
            JoueurEnPartie archie = new Humain("Archie", "Beige");
            JoueurEnPartie alix = new Humain("alix", "Bordeaux");
            JoueurEnPartie zraky = new Humain("zraky", "Beige");
            JoueurEnPartie zraky2 = new Humain("zraky", "Bordeaux");


            historiqueParties.Add(new PartieJouee(archie, alix, archie, null, plateau, 0));
            historiqueParties.Add(new PartieJouee(alix, zraky, alix, null, plateau, 0));
            historiqueParties.Add(new PartieJouee(zraky2, archie, zraky2, null, plateau, 0));

            return historiqueParties;
        }

        public List<Joueur> ChargementJoueur()
        {
            List<Joueur> joueurs = new List<Joueur>();
            joueurs.Add(new Joueur("Archie", 2));
            joueurs.Add(new Joueur("Alix", 2));
            joueurs.Add(new Joueur("Zraky", 2));

            return joueurs;
        }

        public string[] ChargementPseudonymeInterdit()
        {
            string[] pseudonymeInterdit = { "", "Robot" };
            return pseudonymeInterdit;
        }

        public ReadOnlyCollection<string> ChargementTableauDesCouleursSelectionnablesParLesJoueurs()
        {
            ReadOnlyCollection<string> couleurs = new (["Bordeaux", "Bo", "bo", "Beige", "Be", "be"]);
            return couleurs;
        }
    }
}
