using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using QuantikModel;

namespace Persistance
{
    public class Enregistreur
    {
        private readonly string dossierDonnees;

        public Enregistreur(string chemin)
        {
            dossierDonnees = Path.Combine(Directory.GetCurrentDirectory(), chemin);
            Directory.CreateDirectory(dossierDonnees);
        }

        public void EnregistrementHistoriquePartie(List<PartieJouee> historiquePartie)
        {
            string cheminFichier = Path.Combine(dossierDonnees, "historiqueParties.json");
            DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(List<PartieJouee>));

            using (FileStream stream = File.Create(cheminFichier))
            {
                jsonSerializer.WriteObject(stream, historiquePartie);
            }
        }

        public void EnregistrementJoueur(List<Joueur> listeJoueur)
        {
            string cheminFichier = Path.Combine(dossierDonnees, "historiqueJoueur.json");
            DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(List<Joueur>));

            using (FileStream stream = File.Create(cheminFichier))
            {
                jsonSerializer.WriteObject(stream, listeJoueur);
            }
        }

        public void EnregistrementPseudonymeInterdit(string[] pseudonymeInterdit)
        {
            string cheminFichier = Path.Combine(dossierDonnees, "PseudonymeInterdit.json");
            DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(string[]));

            using (FileStream stream = File.Create(cheminFichier))
            {
                jsonSerializer.WriteObject(stream, pseudonymeInterdit);
            }
            
        }
    }
}
