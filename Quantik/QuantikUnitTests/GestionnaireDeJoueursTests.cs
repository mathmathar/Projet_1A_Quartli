using System;
using System.Collections.ObjectModel;
using System.Formats.Asn1;
using QuantikModel;

namespace QuantikUnitTests
{
    public class GestionnaireDeJoueursTests
    {
        [Fact]
        public void AdversaireChoisiVerification_Invalide()
        {
            // Arrange 
            var gest = new GestionnaireDeJoueur();

            // Act 
            bool verif = gest.AdversaireChoisiVerification(5);

            // Assert
            Assert.False(verif);
        }

        [Fact]
        public void AdversaireChoisiVerification_choix1_Valide()
        {
            // Arrange 
            var gest = new GestionnaireDeJoueur();

            // Act 
            bool verif = gest.AdversaireChoisiVerification(1);

            // Assert
            Assert.True(verif);
        }

        [Fact]
        public void AdversaireChoisiVerification_choix2_Valide()
        {
            // Arrange 
            var gest = new GestionnaireDeJoueur();

            // Act 
            bool verif = gest.AdversaireChoisiVerification(2);

            // Assert
            Assert.True(verif);
        }

        [Fact]
        public void PseudonymesChoisisVerificationDeuxJoueursHumains_RetourneTrue_SiPseudonymesValidesEtDifferents()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur(); // remplace par le nom réel de ta classe si différent
            string?[] pseudos = { "Mathias", "Enzo" };
            string[] interdits = { "robot", "null" };
            List<Joueur> joueursExistants = new List<Joueur> { new Joueur("Alex", 2) };
            int[] autorises = new int[2];
            int[] inexistants = new int[2];

            // Act
            bool verif = gest.PseudonymesChoisisVerificationDeuxJoueursHumains(
                pseudos,
                joueursExistants,
                interdits,
                autorises,
                inexistants
            );

            // Assert
            Assert.True(verif);
        }

        [Fact]
        public void PseudonymesChoisisVerificationDeuxJoueursHumains_RetourneFalse_SiPseudonymesNonDifferents()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur(); // remplace par le nom réel de ta classe si différent
            string?[] pseudos = { "Mathias", "Mathias" };
            string[] interdits = { "robot", "null" };
            List<Joueur> joueursExistants = new ();
            int[] autorises = new int[2];
            int[] inexistants = new int[2];

            // Act
            bool verif = gest.PseudonymesChoisisVerificationDeuxJoueursHumains(
                pseudos,
                joueursExistants,
                interdits,
                autorises,
                inexistants
            );

            // Assert
            Assert.False(verif);
        }

        [Fact]
        public void PseudonymesChoisisVerificationDeuxJoueursHumains_RetourneFalse_SiPseudonymesInterdits()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur(); // remplace par le nom réel de ta classe si différent
            string?[] pseudos = { "robot", "Mathias" };
            string[] interdits = { "robot", "null" };
            List<Joueur> joueursExistants = new();
            int[] autorises = new int[2];
            int[] inexistants = new int[2];

            // Act
            bool verif = gest.PseudonymesChoisisVerificationDeuxJoueursHumains(
                pseudos,
                joueursExistants,
                interdits,
                autorises,
                inexistants
            );

            // Assert
            Assert.False(verif);
        }

        [Fact]
        public void PseudonymesChoisisVerificationDeuxJoueursHumains_RetourneTrue_SiPseudonymesDejaExistants()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur(); // remplace par le nom réel de ta classe si différent
            string?[] pseudos = { "Mathias", "Enzo" };
            string[] interdits = { "robot", "null" };
            List<Joueur> joueursExistants = new List<Joueur> { new Joueur("Mathias", 2) };
            int[] autorises = new int[2];
            int[] inexistants = new int[2];

            // Act
            bool verif = gest.PseudonymesChoisisVerificationDeuxJoueursHumains(
                pseudos,
                joueursExistants,
                interdits,
                autorises,
                inexistants
            );

            // Assert
            Assert.True(verif);
        }

        [Fact]
        public void PseudonymesChoisisVerificationUnJoueurHumain_ValideEtInexistant()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string? pseudo = "Pierre";
            List<Joueur> existants = new() { new Joueur("Mathias", 2) };
            string[] interdits = { "robot", "null" };

            // Act
            var result = gest.PseudonymesChoisisVerificationUnJoueurHumain(pseudo, existants, interdits);

            // Assert
            Assert.Equal((-1, -1), result);
        }

        [Fact]
        public void PseudonymesChoisisVerificationUnJoueurHumain_Interdit()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string? pseudo = "robot";
            List<Joueur> existants = new();
            string[] interdits = { "robot", "null" };

            // Act
            var result = gest.PseudonymesChoisisVerificationUnJoueurHumain(pseudo, existants, interdits);

            // Assert
            Assert.NotEqual(-1, result.Item1); 
        }

        [Fact]
        public void PseudonymesChoisisVerificationUnJoueurHumain_DejaExistant()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string? pseudo = "Mathias";
            List<Joueur> existants = new() { new Joueur("Mathias", 2) };
            string[] interdits = { "robot", "null" };

            // Act
            var result = gest.PseudonymesChoisisVerificationUnJoueurHumain(pseudo, existants, interdits);

            // Assert
            Assert.NotEqual(-1, result.Item2); 
        }

        [Fact]
        public void CouleursChoisiesVerificationDeuxJoueursHumains_VerifieCouleurValidePourDeuxJoueurs()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur(); 
            string?[] couleursDesJoueurs = { "beige", "bordeaux" };
            bool couleursDesJoueursAleatoires = false;
            bool[] verifications = new bool[3];

            // Act
            gest.CouleursChoisiesVerificationDeuxJoueursHumains(couleursDesJoueurs, couleursDesJoueursAleatoires, verifications);

            // Assert
            Assert.True(verifications[1]);
        }


        [Fact]
        public void CouleursChoisiesVerificationDeuxJoueursHumains_AleatoireActive()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string?[] couleursDesJoueurs = { "beige", "bordeaux" };
            bool couleursDesJoueursAleatoires = true;
            bool[] verifications = new bool[3];

            // Act
            gest.CouleursChoisiesVerificationDeuxJoueursHumains(couleursDesJoueurs, couleursDesJoueursAleatoires, verifications);

            // Assert
            Assert.True(verifications[0]);
        }

        [Fact]
        public void CouleursChoisiesVerificationUnJoueurHumain_CouleurValide()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string?[] couleursDesJoueurs = { "beige" };
            bool couleursDesJoueursAleatoires = false;
            bool[] verifications = new bool[2];

            // Act
            gest.CouleursChoisiesVerificationUnJoueurHumain(couleursDesJoueurs, couleursDesJoueursAleatoires, verifications);

            // Assert
            Assert.True(verifications[1]);
        }

        [Fact]
        public void CouleursChoisiesVerificationUnJoueurHumain_AleatoireActive()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string?[] couleursDesJoueurs = { "beige" };
            bool couleursDesJoueursAleatoires = true;
            bool[] verifications = new bool[2];

            // Act
            gest.CouleursChoisiesVerificationUnJoueurHumain(couleursDesJoueurs, couleursDesJoueursAleatoires, verifications);

            // Assert
            Assert.True(verifications[0]);
        }

        [Fact]
        public void CouleursChoisiesDifferentesVerification_CouleursDifferentes()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string?[] couleursDesJoueurs = { "beige", "bordeaux" };

            // Act
            bool resultat = gest.CouleursChoisiesDifferentesVerification(couleursDesJoueurs);

            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void CouleursChoisiesDifferentesVerification_CouleursIdentiques()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string?[] couleursDesJoueurs = { "beige", "beige" };

            // Act
            bool resultat = gest.CouleursChoisiesDifferentesVerification(couleursDesJoueurs);

            // Assert
            Assert.False(resultat);
        }

        [Fact]
        public void CouleursChoisiesDifferentesVerification_UneCouleurNull()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();
            string?[] couleursDesJoueurs = { "beige", null };

            // Act
            bool resultat = gest.CouleursChoisiesDifferentesVerification(couleursDesJoueurs);

            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void JoueurQuiCommenceLaPartieVerification_ChoixValide1()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();

            // Act
            bool resultat = gest.JoueurQuiCommenceLaPartieVerification(1);

            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void JoueurQuiCommenceLaPartieVerification_ChoixValide2()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();

            // Act
            bool resultat = gest.JoueurQuiCommenceLaPartieVerification(2);

            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void JoueurQuiCommenceLaPartieVerification_ChoixInvalide()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();

            // Act
            bool resultat = gest.JoueurQuiCommenceLaPartieVerification(3);

            // Assert
            Assert.False(resultat);
        }

        [Fact]
        public void CouleurDuRobot_HumainChoisitBo_RobotRecoitBeige()
        {
            // Arrange
            var couleurs = new ReadOnlyCollection<string>(new List<string> { "Bordeaux", "Beige", "bordeaux", "beige", "Bo", "Be", "bo", "be" });
            var joueurHumain = "bo";
            var gest = new GestionnaireDeJoueur();

            // Act
            var couleurRobot = gest.CouleurDuRobot(joueurHumain, couleurs);

            // Assert
            Assert.Equal("Beige", couleurRobot);
        }

        [Fact]
        public void CouleurDuRobot_HumainChoisitBo_RobotRecoitBordeaux()
        {
            // Arrange
            var couleurs = new ReadOnlyCollection<string>(new List<string> { "Bordeaux", "Beige", "bordeaux", "beige", "Bo", "Be", "bo", "be" });
            var joueurHumain = "be";
            var gest = new GestionnaireDeJoueur();

            // Act
            var couleurRobot = gest.CouleurDuRobot(joueurHumain, couleurs);

            // Assert
            Assert.Equal("Bordeaux", couleurRobot);
        }

        [Fact]
        public void JoueurQuiCommenceLaPartieVerification_Choix1()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();

            // Act
            var result = gest.JoueurQuiCommenceLaPartieVerification(1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void JoueurQuiCommenceLaPartieVerification_Choix2()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();

            // Act
            var result = gest.JoueurQuiCommenceLaPartieVerification(2);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void JoueurQuiCommenceLaPartieVerification_Choix0()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();

            // Act
            var result = gest.JoueurQuiCommenceLaPartieVerification(0);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void JoueurQuiCommenceLaPartieVerification_Choix3()
        {
            // Arrange
            var gest = new GestionnaireDeJoueur();

            // Act
            var result = gest.JoueurQuiCommenceLaPartieVerification(3);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void InitialiserJoueurs_JoueurQuiCommence1_JoueurCourantEstJoueur1()
        {
            // Arrange
            var gestionnaire = new GestionnaireDeJoueur();
            string[] pseudos = { "aaaa", "bbbb" };
            string[] couleurs = { "Bordeaux", "Beige" };
            int joueurQuiCommence = 1;

            // Act
            gestionnaire.InitialiserJoueurs(pseudos, couleurs, joueurQuiCommence);

            // Assert
            Assert.Equal("aaaa", gestionnaire.JoueurCourant.Pseudonyme);
            Assert.Equal("Bordeaux", gestionnaire.JoueurCourant.Couleur);
        }

        [Fact]
        public void InitialiserJoueurs_JoueurQuiCommence2_JoueurCourantEstJoueur2()
        {
            // Arrange
            var gestionnaire = new GestionnaireDeJoueur();
            string[] pseudos = { "aaaa", "bbbb" };
            string[] couleurs = { "Bordeaux", "Beige" };
            int joueurQuiCommence = 2;

            // Act
            gestionnaire.InitialiserJoueurs(pseudos, couleurs, joueurQuiCommence);

            // Assert
            Assert.Equal("bbbb", gestionnaire.JoueurCourant.Pseudonyme);
            Assert.Equal("Beige", gestionnaire.JoueurCourant.Couleur);
        }

        [Fact]
        public void InitialiserJoueurs_JoueurQuiCommence1_JoueurCourantEstHumain()
        {
            // Arrange
            var gestionnaire = new GestionnaireDeJoueur();
            string pseudo = "aaaa" ;
            string[] couleurs = { "Bordeaux", "Beige" };
            int joueurQuiCommence = 1;

            // Act
            gestionnaire.InitialiserJoueurs(pseudo, couleurs, joueurQuiCommence);

            // Assert
            Assert.IsType<Humain>(gestionnaire.JoueurCourant);
            Assert.Equal("aaaa", gestionnaire.JoueurCourant.Pseudonyme);
            Assert.Equal("Bordeaux", gestionnaire.JoueurCourant.Couleur);
        }

        [Fact]
        public void InitialiserJoueurs_JoueurQuiCommence2_JoueurCourantEstRobot()
        {
            // Arrange
            var gestionnaire = new GestionnaireDeJoueur();
            string pseudo= "aaaa";
            string[] couleurs = { "Bordeaux", "Beige" };
            int joueurQuiCommence = 2;

            // Act
            gestionnaire.InitialiserJoueurs(pseudo, couleurs, joueurQuiCommence);

            // Assert
            Assert.IsType<Robot>(gestionnaire.JoueurCourant);
            Assert.Equal("Beige", gestionnaire.JoueurCourant.Couleur);
        }

        [Fact]
        public void ChangerJoueur_JoueurCourantEstHumain_DevientRobot()
        {
            // Arrange
            var gestionnaire = new GestionnaireDeJoueur();
            gestionnaire.InitialiserJoueurs("aa", new[] { "Bordeaux", "Beige" }, 1);

            var joueurHumain = gestionnaire.JoueurCourant;

            // Act
            gestionnaire.ChangerJoueur();

            // Assert
            Assert.NotSame(joueurHumain, gestionnaire.JoueurCourant);
            Assert.IsType<Robot>(gestionnaire.JoueurCourant);
        }

        [Fact]
        public void ChangerJoueur_JoueurCourantEstRobot_DevientHumain()
        {
            // Arrange
            var gestionnaire = new GestionnaireDeJoueur();
            gestionnaire.InitialiserJoueurs("aaa", new[] { "Bordeaux", "Beige" }, 2); 

            var joueurRobot = gestionnaire.JoueurCourant;

            // Act
            gestionnaire.ChangerJoueur();

            // Assert
            Assert.NotSame(joueurRobot, gestionnaire.JoueurCourant);
            Assert.IsType<Humain>(gestionnaire.JoueurCourant);
        }

    }
}