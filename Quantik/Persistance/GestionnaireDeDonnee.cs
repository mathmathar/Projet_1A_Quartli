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
    public class GestionnaireDeDonnee
    {
        public List<PartieJouee> PartieJouees { get; private set; }

        public List<Joueur> Joueurs { get; private set; }

        public ReadOnlyCollection<string> TableauDesCouleursSelectionnablesParLesJoueurs { get; private init; }

        public string[] PseudonymeInterdit { get; private set; }

        private readonly IChargeur _chargeur;
        private readonly Enregistreur _enregistreur;



        public GestionnaireDeDonnee(string chemin) 
        {
            _chargeur = new Chargeur(chemin);
            _enregistreur = new Enregistreur(chemin);
            PartieJouees = _chargeur.ChargementHistoriquePartie();
            Joueurs = _chargeur.ChargementJoueur();
            PseudonymeInterdit = _chargeur.ChargementPseudonymeInterdit();
            TableauDesCouleursSelectionnablesParLesJoueurs = _chargeur.ChargementTableauDesCouleursSelectionnablesParLesJoueurs();
        }

        public void Sauvegarde()
        {
            _enregistreur.EnregistrementHistoriquePartie(PartieJouees);
            _enregistreur.EnregistrementJoueur(Joueurs);
            _enregistreur.EnregistrementPseudonymeInterdit(PseudonymeInterdit);
        }

        public void AjoutPartieJouees(PartieJouee partie)
        {
            PartieJouees.Add(partie);
        }

        public void AjoutJoueurs(String pseudonymeJoueur)
        {
            foreach (Joueur joueur in Joueurs)
            {
                if (joueur.Pseudonyme == pseudonymeJoueur)
                {
                    joueur.NbParties++;
                    return;
                }
            }
            Joueurs.Add(new Joueur(pseudonymeJoueur, 1));
        }

        public void AjoutPseudonymeInterdit(string pseudonyne)
        {
            PseudonymeInterdit = PseudonymeInterdit.Append(pseudonyne).ToArray();
        }
        
        public bool SuppressionPartieJouees(PartieJouee partie)
        {
            List<PartieJouee> newPartieJouees = new();
            int nombreDePartie = PartieJouees.Count;
            foreach ( PartieJouee jouee in PartieJouees)
            {
                if (!jouee.Equals(partie))
                {
                    newPartieJouees.Add(jouee);
                }
            }
            PartieJouees = newPartieJouees;
            return PartieJouees.Count == nombreDePartie;
        }

        public bool SuppressionJoueurs(Joueur joueur)
        {
            foreach (Joueur joueurExistant in Joueurs)
            {
                if (joueurExistant == joueur)
                {
                    Joueurs.Remove(joueurExistant);
                    return true;
                }
            }
            return false;
        }

        public bool SuppressionPseudonymeInterdit(string pseudonyne)
        {
            foreach (string pseudo in PseudonymeInterdit)
            {
                if (pseudo == pseudonyne)
                {
                    PseudonymeInterdit = PseudonymeInterdit.Where(p => !string.Equals(p, pseudonyne, StringComparison.OrdinalIgnoreCase)).ToArray();
                    return true;
                }
            }
            return false;
        }
    }
}
