using Persistance;
using QuantikModel;
using QuantikModel.evenement;
using QuantikModel.exception;
using System;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Data.SqlTypes;
using System.Reflection.Metadata.Ecma335;

namespace QuantikModel
{
    class Program
    {

        private static int ChoixDuTypeDAdversaire()
        {
            int choixDeLAdversaire;
            bool choixEstUnEntier;

            Console.Write("Choisissez votre adversaire :\n\t- 1 (joueur) ;\n\t- 2 (robot).\n\t");

            choixEstUnEntier = int.TryParse(Console.ReadLine(), out choixDeLAdversaire);
            if (choixEstUnEntier)
                return choixDeLAdversaire;

            throw new EntierAttenduException();
        }


        private static string? ChoixDuPseudonyme(int numeroJoueur)
        {
            Console.Write($"Pseudonyme du");
            if (numeroJoueur == 1)
                Console.Write(" premier");
            else
                Console.Write(" second");
            Console.Write(" joueur : ");

            return Console.ReadLine();
        }


        private static string? ChoixDeLaCouleur(int numeroDuJoueur)
        {
            Console.Write("Choisissez la couleur (Bordeaux (Bo) ou Beige (Be)) du");
            if (numeroDuJoueur == 1)
                Console.Write(" premier");
            else
                Console.Write(" second");
            Console.Write(" joueur : ");

            return Console.ReadLine();
        }


        private static int ChoixDuJoueurQuiCommenceLaPartie(int robotJoue)
        {
            int choixDuJoueurQuiCommenceLaPartie;
            bool choixEstUnEntier;

            Console.Write("Choisissez le joueur qui commence la partie");
            if (robotJoue == 2)
                Console.Write(" :\n\t- 1 (joueur) ;\n\t- 2 (robot).\n\t");
            else
                Console.Write(" ( 1 ou 2 ) : ");

            choixEstUnEntier = int.TryParse(Console.ReadLine(), out choixDuJoueurQuiCommenceLaPartie);
            if (choixEstUnEntier)
                return choixDuJoueurQuiCommenceLaPartie;

            throw new EntierAttenduException();
        }


        private static void TypeDAdversaire(ref int adversaire, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            bool adversaireChoisi = false;
            try
            {
                adversaire = ChoixDuTypeDAdversaire();
                adversaireChoisi = gestionnaireDeJoueur.AdversaireChoisiVerification(adversaire);
            }
            catch (EntierAttenduException) 
            {
                ChoixDuTypeDAdversaireInvalideMessage();
            }

            while (!adversaireChoisi)
            {
                try
                {
                    adversaire = ChoixDuTypeDAdversaire();
                    adversaireChoisi = gestionnaireDeJoueur.AdversaireChoisiVerification(adversaire);
                }
                catch (EntierAttenduException) 
                {
                    ChoixDuTypeDAdversaireInvalideMessage();
                }
            }
        }


        private static string PseudonymeDUnJoueur(int numeroDuJoueur, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            string? pseudonymeDuJoueur = ChoixDuPseudonyme(numeroDuJoueur);
            int indiceDeLInterdiction = gestionnaireDeJoueur.PseudonymeChoisiAutoriseVerification(pseudonymeDuJoueur, interdictionDesPseudonymes);
            int indiceDuJoueurExistant = gestionnaireDeJoueur.PseudonymeChoisiInexistantVerification(pseudonymeDuJoueur, listeJoueurExistant);

            while (indiceDeLInterdiction != -1
                    || indiceDuJoueurExistant != -1)
            {
                if (indiceDeLInterdiction != -1)
                    PseudonymeInterditMessage(interdictionDesPseudonymes[indiceDeLInterdiction], numeroDuJoueur);
                if (indiceDuJoueurExistant != -1 && VerificationParValidationDuJoueurDuPseudonyme(listeJoueurExistant[indiceDuJoueurExistant].Pseudonyme))
                {
                   return pseudonymeDuJoueur!;
                }

                pseudonymeDuJoueur = ChoixDuPseudonyme(numeroDuJoueur);
                indiceDeLInterdiction = gestionnaireDeJoueur.PseudonymeChoisiAutoriseVerification(pseudonymeDuJoueur, interdictionDesPseudonymes);
                indiceDuJoueurExistant = gestionnaireDeJoueur.PseudonymeChoisiInexistantVerification(pseudonymeDuJoueur, listeJoueurExistant);
            }

            return pseudonymeDuJoueur!;
        }


        private static bool PseudonymesJoueursDifferents(string[] pseudonymesDesJoueurs, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            return gestionnaireDeJoueur.PseudonymesChoisisDifferentsVerification(pseudonymesDesJoueurs);
        }


        private static void PseudonymesDeDeuxJoueursHumains(string[] pseudonymesDesJoueurs, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            bool pseudonymesDifferents;

            pseudonymesDesJoueurs[0] = PseudonymeDUnJoueur(1, listeJoueurExistant, interdictionDesPseudonymes, gestionnaireDeJoueur);
            pseudonymesDesJoueurs[1] = PseudonymeDUnJoueur(2, listeJoueurExistant, interdictionDesPseudonymes, gestionnaireDeJoueur);
            pseudonymesDifferents = PseudonymesJoueursDifferents(pseudonymesDesJoueurs, gestionnaireDeJoueur);

            while (!pseudonymesDifferents)
            {
                PseudonymeChoisisNonDifferentsMessage();

                pseudonymesDesJoueurs[0] = PseudonymeDUnJoueur(1, listeJoueurExistant, interdictionDesPseudonymes, gestionnaireDeJoueur);
                pseudonymesDesJoueurs[1] = PseudonymeDUnJoueur(2, listeJoueurExistant, interdictionDesPseudonymes, gestionnaireDeJoueur);
                pseudonymesDifferents = PseudonymesJoueursDifferents(pseudonymesDesJoueurs, gestionnaireDeJoueur);
            }
        }


        private static void PseudonymesDUnJoueurHumain(string[] pseudonymesDesJoueurs, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            pseudonymesDesJoueurs[0] = PseudonymeDUnJoueur(1, listeJoueurExistant, interdictionDesPseudonymes, gestionnaireDeJoueur);
        }


        private static void PseudonymesDesJoueurs(string[] pseudonymesDesJoueurs, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes, int adversaire, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            if (adversaire == 1)
            {
                PseudonymesDeDeuxJoueursHumains(pseudonymesDesJoueurs, listeJoueurExistant, interdictionDesPseudonymes, gestionnaireDeJoueur);
                return;
            }

            PseudonymesDUnJoueurHumain(pseudonymesDesJoueurs, listeJoueurExistant, interdictionDesPseudonymes, gestionnaireDeJoueur);
        }


        private static string CouleurDUnJoueur(int numeroDuJoueur, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            string? couleurDuJoueur = ChoixDeLaCouleur(numeroDuJoueur);
            bool couleurAutorisee = gestionnaireDeJoueur.CouleurChoisieVerification(couleurDuJoueur);

            while (!couleurAutorisee)
            {
                CouleurInterditeMessage(numeroDuJoueur);

                couleurDuJoueur = ChoixDeLaCouleur(numeroDuJoueur);
                couleurAutorisee = gestionnaireDeJoueur.CouleurChoisieVerification(couleurDuJoueur);
            }

            return couleurDuJoueur!.ToLower();
        }


        private static bool CouleursJoueursDifferentes(string[] couleursDesJoueurs, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            return gestionnaireDeJoueur.CouleursChoisiesDifferentesVerification(couleursDesJoueurs);
        }


        private static void CouleursDeDeuxJoueursHumains(string[] couleursDesJoueurs, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            bool couleursDifferentes;

            couleursDesJoueurs[0] = CouleurDUnJoueur(1, gestionnaireDeJoueur);
            couleursDesJoueurs[1] = CouleurDUnJoueur(2,gestionnaireDeJoueur);
            couleursDifferentes = CouleursJoueursDifferentes(couleursDesJoueurs, gestionnaireDeJoueur);

            while (!couleursDifferentes)
            {
                CouleursDifferentesMessage();

                couleursDesJoueurs[0] = CouleurDUnJoueur(1, gestionnaireDeJoueur);
                couleursDesJoueurs[1] = CouleurDUnJoueur(2, gestionnaireDeJoueur);
                couleursDifferentes = CouleursJoueursDifferentes(couleursDesJoueurs, gestionnaireDeJoueur);
            }
        }


        private static void CouleursDUnJoueurHumainEtDuRobot(string[] couleursDesJoueurs, ReadOnlyCollection<string> tableauDesCouleurs, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            couleursDesJoueurs[0] = CouleurDUnJoueur(1, gestionnaireDeJoueur);
            couleursDesJoueurs[1] = gestionnaireDeJoueur.CouleurDuRobot(couleursDesJoueurs[0], tableauDesCouleurs);
        }


        private static void CouleursDesJoueurs(string[] couleursDesJoueurs, ReadOnlyCollection<string> tableauDesCouleurs, int adversaire, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            if (adversaire == 1)
            {
                CouleursDeDeuxJoueursHumains(couleursDesJoueurs, gestionnaireDeJoueur);
                return;
            }

            CouleursDUnJoueurHumainEtDuRobot(couleursDesJoueurs, tableauDesCouleurs, gestionnaireDeJoueur);
        }


        private static void JoueurQuiCommenceLaPartie(ref int joueurQuiCommenceLaPartie, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            bool joueurQuiCommenceLaPartieChoisi = false;
            try
            {
                joueurQuiCommenceLaPartie = ChoixDuJoueurQuiCommenceLaPartie(joueurQuiCommenceLaPartie);
                joueurQuiCommenceLaPartieChoisi = gestionnaireDeJoueur.JoueurQuiCommenceLaPartieVerification(joueurQuiCommenceLaPartie);
            }
            catch (EntierAttenduException) 
            {
                ChoixDuJoueurQuiCommenceLaPartieInterdit();
            }

            while (!joueurQuiCommenceLaPartieChoisi)
            {
                try
                {
                    joueurQuiCommenceLaPartie = ChoixDuJoueurQuiCommenceLaPartie(joueurQuiCommenceLaPartie);
                    joueurQuiCommenceLaPartieChoisi = gestionnaireDeJoueur.JoueurQuiCommenceLaPartieVerification(joueurQuiCommenceLaPartie);
                }
                catch (EntierAttenduException) 
                {
                    ChoixDuJoueurQuiCommenceLaPartieInterdit();
                }
            }
        }


        private static (int adversaire, string[] pseudonymesDesJoueurs, string[] couleursDesJoueurs, int joueurQuiCommenceLaPartie) InitialiserLesInformationsDesJoueursEnPartie(int adversaire, string[] pseudonymesDesJoueurs, string[] couleursDesJoueurs, int joueurQuiCommenceLaPartie, GestionnaireDeDonnee dataManager, GestionnaireDeJoueur gestionnaireDeJoueur)
        {
            TypeDAdversaire(ref adversaire, gestionnaireDeJoueur);
            PseudonymesDesJoueurs(pseudonymesDesJoueurs, dataManager.Joueurs, dataManager.PseudonymeInterdit, adversaire, gestionnaireDeJoueur);
            CouleursDesJoueurs(couleursDesJoueurs, dataManager.TableauDesCouleursSelectionnablesParLesJoueurs, adversaire, gestionnaireDeJoueur);
            JoueurQuiCommenceLaPartie(ref joueurQuiCommenceLaPartie, gestionnaireDeJoueur);

            return (adversaire, pseudonymesDesJoueurs, couleursDesJoueurs, joueurQuiCommenceLaPartie);
        }


        private static void ChoixDuTypeDAdversaireInvalideMessage()
        {
            Console.WriteLine("\nVotre choix est incorrect.\nVous devez sélectionnez :\n\t- le nombre un pour jouer contre un autre joueur ;\n\t- le nombre deux pour jouer contre le robot.\n");
        }


        private static void PseudonymeInterditMessage(string interdiction, int numeroDuJoueur)
        {
            if (interdiction == "")
            {
                Console.Write("\nLe");
                if (numeroDuJoueur == 1)
                    Console.Write(" premier");
                else
                    Console.Write(" second");
                Console.WriteLine(" joueur doit choisir un pseudonyme.");
                return;
            }

            Console.Write("\nLe pseudonyme que vous avez renseigné est invalide\nLe");
            if (numeroDuJoueur == 1)
                Console.Write(" premier");
            else
                Console.Write(" second");
            Console.WriteLine($" joueur ne doit pas utilisé le pseudonyme : {interdiction}.");
        }


        private static void PseudonymeChoisisNonDifferentsMessage()
        {
            Console.WriteLine("\nLes pseudonymes choisis par les deux joueurs sont identiques.\nVeuillez en choisir des différents.");
        }


        private static bool VerificationParValidationDuJoueurDuPseudonyme(string pseudonymeExistant)
        {
            do
            {
                Console.WriteLine($"\nLe pseudonyme {pseudonymeExistant} à déjà étè utilisé précédement, êtes-vous la même personne ?");
                Console.WriteLine("O : oui ; N : non");

                char reponse = Console.ReadKey().KeyChar;
                if (reponse == 'O' || reponse == 'o')
                    return true;
                if (reponse == 'N' || reponse == 'n')
                {
                    Console.WriteLine("Veuillez choisir un autre pseudonyme.");
                    return false;
                }

                Console.WriteLine($"La réponse est invalide.");
            }
            while (true);
        }


        private static void CouleurInterditeMessage(int numeroDuJoueur)
        {
            Console.Write("\nVeuillez choisir une couleur valide pour le");
            if (numeroDuJoueur == 1)
                Console.Write(" premier");
            else
                Console.Write(" second");
            Console.WriteLine(" joueur.");
        }


        private static void CouleursDifferentesMessage()
        {
            Console.WriteLine("\nLes couleurs choisies par les deux joueurs sont identiques.\nLes deux joueurs doivent choisir des couleurs différentes.");
        }


        private static void ChoixDuJoueurQuiCommenceLaPartieInterdit()
        {
            Console.WriteLine("\nLe choix du joueur qui commence la partie est incorrect.\nVeuillez sélectionner :\n\t- soit le nombre un ;\n\t- soit le nombre deux.");
        }


        private static int ChoixIndexPiece(string pseudo)
        {
            int indexPiece;
            Console.WriteLine($"Au tour de {pseudo} de jouer");
            Console.WriteLine("Choisissez une piece ( 0 : Cube, 1 : Cone, 2 : Cylindre, 3 : Sphère ) : ");

            while (!int.TryParse(Console.ReadLine(), out indexPiece) && (indexPiece >= 0 && indexPiece <= 3))
            {
                Console.WriteLine("Piece selectionner invalide.");
                Console.WriteLine($"Au tour de {pseudo} de jouer");
                Console.WriteLine("Choisissez une piece ( 0 : Cube, 1 : Cone, 2 : Cylindre, 3 : Sphère ) : ");
                string? choixDuJoueur = Console.ReadLine();
                indexPiece = (choixDuJoueur == null) ? -1 : int.Parse(choixDuJoueur);
            }

            return indexPiece;
        }


        private static int CoordonneeX()
        {
            int x;
            Console.Write("\tx : ");
            while (!int.TryParse(Console.ReadLine(), out x))
                Console.Write("\tVous devez sélectionnez une case de la grille (taille : 4×4).\n\tx : ");

            return x;
        }


        private static int CoordonneeY()
        {
            int y;
            Console.Write("\ty : ");
            while (!int.TryParse(Console.ReadLine(), out y))
                Console.Write("\tVous devez sélectionnez une case de la grille (taille : 4×4).\n\ty : ");

            return y;
        }


        private static bool CoordonneeEntreeCorrecte(int coordonnee)
        {
            if (coordonnee >= 1
                && coordonnee <= 4)
                return true;

            return false;
        }


        private static Coordonnee ObtenirCoordonneePiece()
        {
            Console.WriteLine("Coordonnee de la piece (x, y) : ");

            int x, y;

            x = CoordonneeX();
            while (!CoordonneeEntreeCorrecte(x))
            {
                Console.WriteLine("\tVous devez sélectionnez une case de la grille (taille : 4×4).");
                x = CoordonneeX();
            }

            y = CoordonneeY();
            while (!CoordonneeEntreeCorrecte(y))
            {
                Console.WriteLine("\tVous devez sélectionnez une case de la grille (taille : 4×4).");
                y = CoordonneeY();
            }

            return new Coordonnee(x - 1, y - 1);
        }


        private static void InventaireVide(object sender, InventaireVideEventArgs e)
        {
            Console.WriteLine($"Le joueur {e.Pseudo} n'as plus de piece, fin de la partie");
        }


        private static void Gc_FinDeLaPartie(object sender, FinDeLaPartieEventArgs e)
        {
            Console.WriteLine($"{e.PseudoJoueurGagnant} à gagner en {e.NbDeCoups} coups");
            Console.ReadLine();
        }


        private static void Gc_ErreurPosePiece(object sender, ErreurPosePieceEventArgs e)
        {
            Console.WriteLine($"\nImpossible de poser une Piece en x : {e.CoordonneePiece.X + 1} et y : {e.CoordonneePiece.Y + 1}. Une pièce est déjà sur cette case.");
        }


        private static void Gc_AffichePlateau(object sender, DessinerPlateauEventArgs e)
        {
            for (int i = 3; i >= 0; i--)
            {
                Console.WriteLine("+----+----+----+----+");
                for (int j = 0; j < 4; j++)
                {
                    Console.Write("|");
                    if (e.plateau[i * 4 + j] == null)
                        Console.Write("    ");
                    else
                    {
                        if (e.plateau[i * 4 + j].Couleur == "be")
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                        else
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.Write($" {e.plateau[i * 4 + j].Forme[0]}{e.plateau[i * 4 + j].Forme[1]} ");
                        Console.ResetColor();
                    }
                }
                Console.WriteLine("|");
            }
            Console.WriteLine("+----+----+----+----+");
        }


        public static bool Victoire(Plateau plateau, int index)
        {
            VictoireVerification victoireVerification = new();


            if (victoireVerification.LigneVictoireVerification(plateau, index)
                || victoireVerification.ColonneVictoireVerification(plateau, index)
                || victoireVerification.RegionVictoireVerification(plateau, index)
                )
            {
                return true;
            }
            return false;
        }


        private static void RegleDuJeux()
        {
            Console.Clear();
            Console.WriteLine("Règles du jeu Quantik :\n");
            Console.Write("CONTENU" +
                "\n\t1 plateau divisé en 4 régions (carrés de 4 emplacements)" +
                "\n\t8 pièces foncées (2 sphères, 2 cylindres, 2 cubes et 2 cônes)" +
                "\n\t8 pièces claires (2 sphères, 2 cylindres, 2 cubes et 2 cônes)" +
                "\n\n" +
                "DÉROULEMENT D’UNE PARTIE" +
                "\n\tÀ son tour, chacun doit placer l’une de ses pièces sur un emplacement vide du plateau." +
                "\n" +
                "\n\tIl est interdit de poser une forme dans une ligne, une colonne ou une région dans laquelle cette même forme a déjà été posée par l’adversaire." +
                "\n" +
                "\n\tPar contre il est possible de poser une forme dans une ligne, colonne ou région dans laquelle cette même forme a déjà été posée par soi-même." +
                "\n" +
                "\n\tCas particulier : si un coup est autorisé par ses propres pièces et en même temps interdit par une (ou des) pièce (ou pièces) de son adversaire, alors ce coup est interdit." +
                "\n" +
                "\nFIN DE PARTIE" +
                "\n\tTrois fins sont possibles lors d'une partie :" +
                "\n" +
                "\n\tle joueur qui a posé en premier la quatrième forme différente d’une ligne, colonne ou région, remporte immédiatement la partie." +
                "\n\tPeu importe à qui appartiennent les autres pièces de cette ligne, colonne ou région" +
                "\n" +
                "\n\tsi l'un des deux joueurs ne peut plus jouer, l'autre joueur remporte la partie" +
                "\n" +
                "\n\tsi toutes les pièces sont posées sur le plateau, sans qu'il n'y est un gagnant, la partie est une égalité." +
                "\n");
            Console.ReadLine();
        }


        private static void AfficherMenuPrincipal()
        {
            Console.WriteLine("Menu :");
            Console.WriteLine("\t- 1 : Règles du jeu ;");
            Console.WriteLine("\t- 2 : Jouer ;");
            Console.WriteLine("\t- 3 : Historique des parties ;");
            Console.WriteLine("\t- 4 : Paramètres ;");
            Console.WriteLine("\t- 5 : Quitter le jeu.");
            Console.Write("Votre choix : ");
        }

        private static int ChoixMenue()
        {
            int choix;
            do
            {
                Console.Clear();
                AfficherMenuPrincipal();
            } while (!int.TryParse(Console.ReadLine(), out choix) || choix < 1 || choix > 5);

            Console.Clear();
            return choix;
        }

        private static void AfficherUnePartie(PartieJouee partie)
        {
            Console.WriteLine($"Partie opposant {partie.Joueur1.Pseudonyme} et {partie.Joueur2.Pseudonyme}");
            Console.WriteLine($"\tCouleur de {partie.Joueur1.Pseudonyme} : {partie.Joueur1.Couleur}");
            Console.WriteLine($"\tCouleur de {partie.Joueur2.Pseudonyme} : {partie.Joueur2.Couleur}");
            if (partie.PartieFinie)
            {
                Console.WriteLine($"\tLe gagnant est {partie.JoueurCourant.Pseudonyme} en {partie.NbCoupsJoues} coups.");
            }
            else
            {
                Console.WriteLine("\tLa partie n'est pas encore terminée.");
            }
            Console.WriteLine("\t\t");
        }

        
        private static void AfficherTotalPartieJouer(int nbPartieJouer)
        {
            Console.WriteLine("Total de parties jouées : " + nbPartieJouer.ToString());
            Console.ReadLine();
        }


        private static void AfficherJoueurs(List<Joueur> listeJoueurs)
        {
            Console.WriteLine("Liste des joueurs :");
            foreach (Joueur joueur in listeJoueurs)
            {
                Console.WriteLine($"\t- {joueur.Pseudonyme} partie jouer : {joueur.NbParties}");
            }
            Console.ReadLine();
        }


        private static void AfficherMenuParametre()
        {
            Console.WriteLine("Menu Paramètre (Les modifications seront apportées après la fermeture des paramètres) :");
            Console.WriteLine("\t- 1 : Supprimer une partie");
            Console.WriteLine("\t- 2 : Supprimer un joueur");
            Console.WriteLine("\t- 3 : Supprimer un pseudonyme interdit");
            Console.WriteLine("\t- 4 : Ajouter un pseudonyme interdit");
            Console.WriteLine("\t- 5 : Quitter");
            Console.Write("Votre choix : ");
        }

        private static int ChoixMenueParametre()
        {
            int choix;
            do
            {
                Console.Clear();
                AfficherMenuParametre();
            } while (!int.TryParse(Console.ReadLine(), out choix) || choix < 1 || choix > 5);

            Console.Clear();
            return choix;
        }


        private static GestionnaireDeDonnee SupprimerUnePartie(GestionnaireDeDonnee dataManager)
        {
            int nbPartieJouer = 1;
            int choix;
            foreach (PartieJouee partie in dataManager.PartieJouees)
            {
                nbPartieJouer++;
                Console.WriteLine($"Partie {nbPartieJouer} :");
                AfficherUnePartie(partie);
            }

            Console.WriteLine("Entrez le numéro de la partie que vous souhaitez supprimer ( ou 0 pour quitter) : ");
            while (!int.TryParse(Console.ReadLine(), out choix) && (choix >= 0 && choix <= nbPartieJouer))
            {
                Console.WriteLine("Votre choix est incorrect.");
                Console.WriteLine("Entrez le numéro de la partie que vous souhaitez supprimer ( ou 0 pour quitter) : ");
            }
            if (choix == 0)
            {
                Console.WriteLine("Aucune partie n'a été supprimée.");
                return dataManager;
            }
            if (dataManager.SuppressionPartieJouees(dataManager.PartieJouees[choix -1]))
            {
                Console.WriteLine($"La partie {choix} a été supprimée.");
            }
            else
            {
                Console.WriteLine("La partie n'a pas pu être supprimée.");
            }
            Console.WriteLine();
            return dataManager;
        }


        private static GestionnaireDeDonnee SupprimerUnJoueur(GestionnaireDeDonnee dataManager)
        {
            string? choix;
            AfficherJoueurs(dataManager.Joueurs);

            Console.WriteLine("Entrez le pseudonyme du joueur que vous souhaitez supprimer ( ou rien pour quitter) : ");
            choix = Console.ReadLine();
            while (choix != "" && choix != null)
            {
                Joueur? joueurASupprimer = new Joueur(choix, 0);
                if (dataManager.SuppressionJoueurs(joueurASupprimer))
                {
                    Console.WriteLine($"Le joueur {choix} a été supprimé.");
                    break;
                }
                else
                {
                    Console.WriteLine("Le joueur n'a pas pu être supprimé. Veuillez réessayer.");
                    Console.WriteLine("Entrez le pseudonyme du joueur que vous souhaitez supprimer ( ou rien pour quitter) : ");
                    choix = Console.ReadLine();
                }
            }
            Console.WriteLine();
            return dataManager;
        }


        private static GestionnaireDeDonnee SupprimerUnPseudonymeInterdit(GestionnaireDeDonnee dataManager)
        {
            int nbPseudonymeInterdit = 0;
            string? choix;
            Console.WriteLine("Liste des pseudonymes interdits :");
            foreach (string pseudonymeInterdit in dataManager.PseudonymeInterdit)
            {
                nbPseudonymeInterdit++;
                Console.WriteLine($"\t- {pseudonymeInterdit}");
            }
            Console.WriteLine("Total de pseudonymes interdits : " + nbPseudonymeInterdit.ToString());

            if (nbPseudonymeInterdit == 0)
            {
                Console.WriteLine("Aucun pseudonyme interdit n'a été trouvé.");
                Console.ReadLine();
                return dataManager;
            }

            Console.WriteLine("Entrez le pseudonyme interdit que vous souhaitez supprimer ( ou rien pour quitter) : ");
            choix = Console.ReadLine();
            while (choix != "" && choix != null)
            {
                if (dataManager.SuppressionPseudonymeInterdit(choix))
                {
                    Console.WriteLine($"Le pseudonyme {choix} a été supprimé.");
                    break;
                }
                else
                {
                    Console.WriteLine("Le joueur n'a pas pu être supprimé. Veuillez réessayer.");
                    Console.WriteLine("Entrez le pseudonyme du joueur que vous souhaitez supprimer ( ou rien pour quitter) : ");
                    choix = Console.ReadLine();
                }
            }
            Console.WriteLine();
            return dataManager;
        }


        private static GestionnaireDeDonnee AjouterUnPseudonymeInterdit(GestionnaireDeDonnee dataManager)
        {
            int nbPseudonymeInterdit = 0;
            string? choix;
            Console.WriteLine("Liste des pseudonymes interdits :");
            foreach (string pseudonymeInterdit in dataManager.PseudonymeInterdit)
            {
                nbPseudonymeInterdit++;
                Console.WriteLine($"\t- {pseudonymeInterdit}");
            }
            Console.WriteLine("Total de pseudonymes interdits : " + nbPseudonymeInterdit.ToString());


            Console.WriteLine("Entrez le pseudonyme interdit que vous souhaitez ajouter ( ou rien pour quitter) : ");
            choix = Console.ReadLine();
            if (choix != "" && choix != null)
            {
                dataManager.AjoutPseudonymeInterdit(choix);
                Console.WriteLine($"Le pseudonyme {choix} a été ajouter.");
            }
            Console.WriteLine();
            return dataManager;
        }


        private static PartieJouee ChoixContinuerPartie(GestionnaireDeDonnee dataManager)
        {
            int numeroDePartie;
            int nbPartieJouer = 0;
            foreach (PartieJouee partie in dataManager.PartieJouees)
            {
                if (!partie.PartieFinie)
                {
                    Console.WriteLine($"Partie {nbPartieJouer} :");
                    AfficherUnePartie(partie);
                    nbPartieJouer++;
                }
            }
            Console.WriteLine("\nNumero de la partie à rejouer : ");

            while (!int.TryParse(Console.ReadLine(), out numeroDePartie) && (numeroDePartie >= 0 && numeroDePartie <= nbPartieJouer))
            {
                Console.WriteLine("Numero invalide.");
                Console.WriteLine("\nNumero de la partie à rejouer : ");
            }

            return dataManager.PartieJouees[numeroDePartie];
        }


        private static bool ContinuerPartie(GestionnaireDeDonnee dataManager)
        {
            foreach (PartieJouee partie in dataManager.PartieJouees)
            {
                if (!partie.PartieFinie)
                {
                    string? reponse;
                    Console.WriteLine("Voulez-vous continuer une partie en cours ? (O/N)");

                    while (true)
                    {
                        reponse = Console.ReadLine();
                        if (reponse != null && reponse != "")
                        {
                            if (reponse[0] == 'O' || reponse[0] == 'o')
                            {
                                return true;
                            }
                            else if (reponse[0] == 'N' || reponse[0] == 'n')
                            {
                                return false;
                            }
                        }

                        Console.WriteLine("Réponse invalide. Veuillez répondre par O ou N.");
                        Console.WriteLine("Voulez-vous continuer une partie en cours ? (O/N)");

                    }
                }
            }
            return false;

        }
        
        
        static void Main(string[] args)
        {   
            GestionnaireDeDonnee dataManager = new GestionnaireDeDonnee("../../../../Persistance/Donnee");
            while (true)
            {
                Console.Clear();
                int choix = ChoixMenue();
                switch (choix)
                {
                    case 1:
                        Regle();
                        break;
                    case 2:
                        dataManager = Jeux(dataManager);
                        dataManager.Sauvegarde();
                        break;
                    case 3:
                        Historique(dataManager.PartieJouees);
                        break;
                    case 4:
                        dataManager = Parametre(dataManager);
                        dataManager.Sauvegarde();
                        break;
                    case 5:
                        Console.WriteLine("Merci d'avoir joué à Quantik Console !");
                        return;
                    default:
                        Console.WriteLine("Choix invalide, veuillez réessayer.");
                        break;
                }
            }
        }



        static GestionnaireDeDonnee Jeux(GestionnaireDeDonnee dataManager)
        {
            GestionnaireDeJoueur gestionnaireDeJoueur;
            Plateau plateau = new();

            if (ContinuerPartie(dataManager))
            {
                PartieJouee anciennePartie = ChoixContinuerPartie(dataManager);
                dataManager.SuppressionPartieJouees(anciennePartie);
                gestionnaireDeJoueur = new GestionnaireDeJoueur(anciennePartie.Joueur1, anciennePartie.Joueur2, anciennePartie.JoueurCourant);
                plateau = anciennePartie.Plateau;

            }
            else
            {
                int adversaire = 0, joueurQuiCommenceLaPartie = 0;
                string[] pseudonymesDesJoueurs = { "null", "null" }, couleursDesJoueurs = { "null", "null" };

                gestionnaireDeJoueur = new();

                (adversaire, pseudonymesDesJoueurs, couleursDesJoueurs, joueurQuiCommenceLaPartie) = InitialiserLesInformationsDesJoueursEnPartie(adversaire, pseudonymesDesJoueurs, couleursDesJoueurs, joueurQuiCommenceLaPartie, dataManager, gestionnaireDeJoueur);
                if (adversaire == 0)
                {
                    gestionnaireDeJoueur.InitialiserJoueurs(pseudonymesDesJoueurs[0], couleursDesJoueurs, joueurQuiCommenceLaPartie);
                }
                else gestionnaireDeJoueur.InitialiserJoueurs(pseudonymesDesJoueurs, couleursDesJoueurs, joueurQuiCommenceLaPartie);
            }

            Partie partie = new(gestionnaireDeJoueur);

            partie.PseudoDuJoueurGagnant += Gc_FinDeLaPartie;
            gestionnaireDeJoueur.Joueur1!.CoordonneesPiece += ObtenirCoordonneePiece;
            gestionnaireDeJoueur.Joueur2!.CoordonneesPiece += ObtenirCoordonneePiece;
            gestionnaireDeJoueur.Joueur1.InventaireVide += InventaireVide;
            gestionnaireDeJoueur.Joueur2.InventaireVide += InventaireVide;
            gestionnaireDeJoueur.Joueur1.ChoixPiece = () => ChoixIndexPiece(gestionnaireDeJoueur.Joueur1.Pseudonyme);
            gestionnaireDeJoueur.Joueur2.ChoixPiece = () => ChoixIndexPiece(gestionnaireDeJoueur.Joueur2.Pseudonyme);
            gestionnaireDeJoueur.Joueur1.ErreurPosePiece += Gc_ErreurPosePiece;
            gestionnaireDeJoueur.Joueur2.ErreurPosePiece += Gc_ErreurPosePiece;

            plateau.DessinerPlateau += Gc_AffichePlateau;

            Piece pieceAJouer;
            Coordonnee coordonnee;
            ConvertisseurCoordonneeTableau convertisseur = new();
            while (true)
            {
                partie.NombreDeCoup++;

                pieceAJouer = gestionnaireDeJoueur.JoueurCourant!.SelectionnerPiece(plateau);

                if (gestionnaireDeJoueur.JoueurCourant is Humain)
                    coordonnee = ObtenirCoordonneePiece();
                else
                    coordonnee = new Coordonnee(0, 0);

                coordonnee = gestionnaireDeJoueur.JoueurCourant.PoserPiece(coordonnee, pieceAJouer, plateau);
                plateau.RecevoirPiece(convertisseur.Convertisseur(coordonnee), pieceAJouer);
                if (Victoire(plateau, convertisseur.Convertisseur(coordonnee)))
                    break;
                else
                {
                    gestionnaireDeJoueur.ChangerJoueur();
                    plateau.DessinerLePlateau();
                }
            }
            // Updated the constructor call to include the missing 'nbCoupsJoues' parameter
            PartieJouee partieJouee = new(gestionnaireDeJoueur.Joueur1, gestionnaireDeJoueur.Joueur2, gestionnaireDeJoueur.JoueurCourant, null, plateau, partie.NombreDeCoup);
            dataManager.AjoutPartieJouees(partieJouee);
            dataManager.AjoutJoueurs(gestionnaireDeJoueur.Joueur1.Pseudonyme);
            dataManager.AjoutJoueurs(gestionnaireDeJoueur.Joueur2.Pseudonyme);
            plateau.DessinerLePlateau();
            partie.FinDeLaPartie(gestionnaireDeJoueur.JoueurCourant.Pseudonyme);
            Console.ReadLine();
            return dataManager;
        }
    

        static void Regle()
        {
            RegleDuJeux();
        }


        static void Historique(List<PartieJouee> partieJouees) 
        {
            int nbPartieJouer = 0;
            foreach (PartieJouee partie in partieJouees)
            {
                nbPartieJouer++;
                AfficherUnePartie(partie);
            }
            AfficherTotalPartieJouer(nbPartieJouer);
        }


        static GestionnaireDeDonnee Parametre(GestionnaireDeDonnee dataManager)
        {
            bool parametre = true;
            while (parametre)
            {
                int choix = ChoixMenueParametre();
                switch (choix)
                {
                    case 1:
                        dataManager = SupprimerUnePartie(dataManager);
                        break;
                    case 2:
                        dataManager = SupprimerUnJoueur(dataManager);
                        break;
                    case 3:
                        dataManager = SupprimerUnPseudonymeInterdit(dataManager);
                        break;
                    case 4:
                        dataManager = AjouterUnPseudonymeInterdit(dataManager);
                        break;
                    case 5:
                        Console.WriteLine("Retour au menu principal.");
                        parametre = false;
                        break;
                    default:
                        Console.WriteLine("Choix invalide, veuillez réessayer.");
                        break;
                }
            }
            return dataManager;
        }
    }
}