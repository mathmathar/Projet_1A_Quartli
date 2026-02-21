using System.Collections.ObjectModel;

namespace QuantikModel
{
    public class GestionnaireDeJoueur
    {
        public JoueurEnPartie? Joueur1 { get; private set; }
        public JoueurEnPartie? Joueur2 { get; private set; }
        public JoueurEnPartie? JoueurCourant { get; private set; }



        public GestionnaireDeJoueur() {}

        public GestionnaireDeJoueur(JoueurEnPartie joueur1, JoueurEnPartie joueur2, JoueurEnPartie joueurCourant)
        {
            Joueur1 = joueur1;
            Joueur2 = joueur2;
            if (joueurCourant == Joueur1)
            {
                JoueurCourant = Joueur1;
            }
            else JoueurCourant = Joueur2;
        }



        public bool AdversaireChoisiVerification(int choix)
        {
            if (choix == 1
                || choix == 2)
                return true;

            return false;
        }

        public bool PseudonymesChoisisVerificationDeuxJoueursHumains(string?[] pseudonymesDesJoueurs, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes, int[] pseudonymesChoisisAutorises, int[] pseudonymesChoisisInexistants)
        {
            pseudonymesChoisisAutorises[0] = PseudonymeChoisiAutoriseVerification(pseudonymesDesJoueurs[0], interdictionDesPseudonymes);
            pseudonymesChoisisAutorises[1] = PseudonymeChoisiAutoriseVerification(pseudonymesDesJoueurs[1], interdictionDesPseudonymes);

            bool pseudonymesChoisisDifferents = false;
            if (pseudonymesChoisisAutorises[0] == -1
                && pseudonymesChoisisAutorises[1] == -1)
                pseudonymesChoisisDifferents = PseudonymesChoisisDifferentsVerification(pseudonymesDesJoueurs);

            pseudonymesChoisisInexistants[0] = PseudonymeChoisiInexistantVerification(pseudonymesDesJoueurs[0], listeJoueurExistant);
            pseudonymesChoisisInexistants[1] = PseudonymeChoisiInexistantVerification(pseudonymesDesJoueurs[1], listeJoueurExistant);

            return pseudonymesChoisisDifferents;
        }

        public (int, int) PseudonymesChoisisVerificationUnJoueurHumain(string? pseudonymeDuJoueur, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes)
        {
            int pseudonymeChoisiAutorise = PseudonymeChoisiAutoriseVerification(pseudonymeDuJoueur, interdictionDesPseudonymes);
            int pseudonymeChoisiInexistant = PseudonymeChoisiInexistantVerification(pseudonymeDuJoueur, listeJoueurExistant);

            return (pseudonymeChoisiAutorise, pseudonymeChoisiInexistant);
        }

        public int PseudonymeChoisiAutoriseVerification(string? pseudonymeJoueur, string?[] interdictionDesPseudonymes)
        {
            int indiceDesInterdictions = 0;
            int tailleTableauDesInterdictions = interdictionDesPseudonymes.Count();
            while (indiceDesInterdictions < tailleTableauDesInterdictions)
            {
                if (pseudonymeJoueur == interdictionDesPseudonymes[indiceDesInterdictions])
                    return indiceDesInterdictions;

                indiceDesInterdictions++;
            }

            return -1;
        }

        public int PseudonymeChoisiInexistantVerification(string? pseudonymeJoueur, List<Joueur> listeJoueurExistant)
        {
            int indiceDesJoueurs = 0;
            int tailleListe = listeJoueurExistant.Count;
            while (indiceDesJoueurs < tailleListe)
            {
                if (pseudonymeJoueur == listeJoueurExistant[indiceDesJoueurs].Pseudonyme)
                    return indiceDesJoueurs;

                indiceDesJoueurs++;
            }

            return -1;
        }

        public bool PseudonymesChoisisDifferentsVerification(string?[] pseudonymesDesJoueurs)
        {
            if (pseudonymesDesJoueurs[0] == pseudonymesDesJoueurs[1])
                return false;

            return true;
        }

        public void CouleursChoisiesVerificationDeuxJoueursHumains(string?[] couleursDesJoueurs, bool couleursDesJoueursAleatoires, bool[] couleursChoisiesVerification)
        {
            couleursChoisiesVerification[0] = couleursDesJoueursAleatoires;
            couleursChoisiesVerification[1] = CouleurChoisieVerification(couleursDesJoueurs[0]);
            couleursChoisiesVerification[2] = CouleurChoisieVerification(couleursDesJoueurs[1]);
        }

        public void CouleursChoisiesVerificationUnJoueurHumain(string?[] couleursDesJoueurs, bool couleursDesJoueursAleatoires, bool[] couleursChoisiesVerification)
        {
            couleursChoisiesVerification[0] = couleursDesJoueursAleatoires;
            couleursChoisiesVerification[1] = CouleurChoisieVerification(couleursDesJoueurs[0]);
        }

        public bool CouleurChoisieVerification(string? couleurJoueur)
        {
            if (couleurJoueur == null || couleurJoueur == "")
                    return false;

            return true;
        }

        public bool CouleursChoisiesDifferentesVerification(string?[] couleursDesJoueurs)
        {
            if (couleursDesJoueurs[0] == couleursDesJoueurs[1])
                return false;

            return true;
        }

        public bool JoueurQuiCommenceLaPartieVerification(int choixDuJoueurQuiCommenceLaPartie)
        {
            if (choixDuJoueurQuiCommenceLaPartie == 1
                || choixDuJoueurQuiCommenceLaPartie == 2)
                return true;

            return false;
        }

        public string CouleurDuRobot(string couleurDuJoueurHumain, ReadOnlyCollection<string> tableauDesCouleurs)
        {
            if (couleurDuJoueurHumain == tableauDesCouleurs[0]
                || couleurDuJoueurHumain == tableauDesCouleurs[2]
                || couleurDuJoueurHumain == tableauDesCouleurs[4]
                || couleurDuJoueurHumain == tableauDesCouleurs[6])
                return tableauDesCouleurs[1];

            return tableauDesCouleurs[0];
        }


        public void InitialiserJoueurs(string[] pseudonymesDesJoueurs, string[] couleursDesJoueurs, int joueurQuiCommenceLaPartie)
        {
            Joueur1 = new Humain(pseudonymesDesJoueurs[0], couleursDesJoueurs[0]);
            Joueur2 = new Humain(pseudonymesDesJoueurs[1], couleursDesJoueurs[1]);
            
            if (joueurQuiCommenceLaPartie == 1)
            {
                JoueurCourant = Joueur1;
                return;
            }

            JoueurCourant = Joueur2;
        }

        public void InitialiserJoueurs(string pseudonymeDuJoueurHumain, string[] couleursDesJoueurs, int joueurQuiCommenceLaPartie)
        {
            Joueur1 = new Humain(pseudonymeDuJoueurHumain, couleursDesJoueurs[0]);
            Joueur2 = new Robot(couleursDesJoueurs[1]);

            if (joueurQuiCommenceLaPartie == 1)
            {
                JoueurCourant = Joueur1;
                return;
            }

            JoueurCourant = Joueur2;
        }

        public void ChangerJoueur()
        {
            if (JoueurCourant == Joueur1)
            {
                JoueurCourant = Joueur2;
                return;
            }

            JoueurCourant = Joueur1;
        }
    }
}
