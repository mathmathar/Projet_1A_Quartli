using System;
using QuantikModel;

namespace QuantikUnitTests
{
    public class PartieTests
    {/*

        [Fact]
        public void Partie_Constructeur()
        {
            // Arrange
            Partie partie = new Partie();

            // Assert
            Assert.NotNull(partie);
        }

        [Fact]
        public void Partie_nombre_de_coup()
        {
            // Arrange
            Partie partie = new Partie();


            // Act
            partie.NombreDeCoup = 0;


            // Assert
            Assert.Equal(0, partie.NombreDeCoup);
        }*/
        [Fact]
        public void Partie_Constructeur_AssignerLeGestionnaireEtCreerPlateau()
        {
            // Arrange
            var joueur1 = new Humain("j1", "bordeaux");
            var joueur2 = new Humain("j2", "bordeaux");
            var gestionnaire = new GestionnaireDeJoueur(joueur1, joueur2, joueur1);

            // Act
            var partie = new Partie(gestionnaire);

            // Assert
            Assert.Equal(gestionnaire, partie.GestionnaireDeJoueur);
            Assert.NotNull(partie.Plateau);
        }

        [Fact]
        public void Partie_Constructeur_AssignerPlateauCorrectement()
        {
            // Arrange
            var joueur1 = new Humain("j1", "bordeaux");
            var joueur2 = new Humain("j2", "bordeaux");
            var gestionnaire = new GestionnaireDeJoueur(joueur1, joueur2, joueur1);
            var plateau = new Plateau();

            // Act
            var partie = new Partie(gestionnaire, plateau);

            // Assert
            Assert.Equal(plateau, partie.Plateau);
        }

    }
}
