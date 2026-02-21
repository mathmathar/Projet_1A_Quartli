using System.Collections.ObjectModel;
using System.Runtime.Serialization.Json;
using QuantikModel;

namespace Persistance
{
    public class Chargeur : IChargeur
    {
        private readonly string dossierDonnees;

        public Chargeur(string chemin)
        {
            dossierDonnees = Path.Combine(Directory.GetCurrentDirectory(), chemin);
        }

        public List<PartieJouee> ChargementHistoriquePartie()
        {
            List<PartieJouee> partiesJouees;
            string cheminFichier = Path.Combine(dossierDonnees, "historiqueParties.json");

            if (!File.Exists(cheminFichier))
                partiesJouees = new List<PartieJouee>();
            else
            {
                DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(List<PartieJouee>));

                using (FileStream stream = File.OpenRead(cheminFichier))
                {
                    partiesJouees = (jsonSerializer.ReadObject(stream) as List<PartieJouee>) ?? new List<PartieJouee>();
                }
            }
            return partiesJouees;
        }

        public List<Joueur> ChargementJoueur()
        {
            List<Joueur> joueurs;
            string cheminFichier = Path.Combine(dossierDonnees, "historiqueJoueur.json");

            if (!File.Exists(cheminFichier))
                joueurs = new List<Joueur>();
            else
            {
                DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(List<Joueur>));

                using (FileStream stream = File.OpenRead(cheminFichier))
                {
                    joueurs = (jsonSerializer.ReadObject(stream) as List<Joueur>) ?? new List<Joueur>();
                }
            }
            return joueurs;
        }

        public string[] ChargementPseudonymeInterdit()
        {
            string[] pseudonymeInterdit;
            string cheminFichier = Path.Combine(dossierDonnees, "pseudonymeInterdit.json");

            if (!File.Exists(cheminFichier))
            {
                pseudonymeInterdit = Array.Empty<string>();
            }
            else
            {
                DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(string[]));

                using (FileStream stream = File.OpenRead(cheminFichier))
                {
                    pseudonymeInterdit = (jsonSerializer.ReadObject(stream) as string[]) ?? Array.Empty<string>();
                }
            }
            return pseudonymeInterdit;
        }

        public ReadOnlyCollection<string> ChargementTableauDesCouleursSelectionnablesParLesJoueurs()
        {
            ReadOnlyCollection<string> couleurs;

            string cheminFichier = Path.Combine(dossierDonnees, "CouleursSelectionnablesParLesJoueurs.json");

            if (!File.Exists(cheminFichier))
            {
                couleurs = new(["Bordeaux", "Beige", "Bo", "Be", "bo", "be"]);
            }
            else
            {
                DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(ReadOnlyCollection<string>));

                using (FileStream stream = File.OpenRead(cheminFichier))
                {
                    couleurs = (jsonSerializer.ReadObject(stream) as ReadOnlyCollection<string>) ?? new(["Bordeaux", "Bo", "bo", "Beige", "Be", "be"]);
                }
            }

            return couleurs;
        }
    }
}