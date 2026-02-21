using System;
using System.Collections.ObjectModel;
using System.Formats.Asn1;
using QuantikModel;

namespace QuantikUnitTests
{
    public class GestionnaireDeJoueurInitialisationTests
    {
        [Fact]
        public void JoueurCourant_PointeVersJoueur1()
        {
            // Arrange
            var gestionnaire = new GestionnaireDeJoueurEnInitialisation();

            var joueur1 = new JoueurEnInitialisation { Pseudonyme = "aaa" };
            var joueur2 = new JoueurEnInitialisation { Pseudonyme = "bbb" };

            gestionnaire.Joueur1 = joueur1;
            gestionnaire.Joueur2 = joueur2;
            gestionnaire.Joueur = joueur1;

            // Act
            var joueurCourant = gestionnaire.Joueur;

            // Assert
            Assert.Same(joueur1, joueurCourant);
            Assert.Equal("aaa", joueurCourant.Pseudonyme);
        }

    }
}
