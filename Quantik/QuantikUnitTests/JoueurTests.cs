using System;
using QuantikModel;

namespace QuantikUnitTests
{
    public class JoueurTests
    {
        [Fact]
        public void InitialisationPseudoJoueur()
        {
            // Arrange
            var joueur = new Joueur("Bob", 2);

            // Act
            string pseudo = joueur.Pseudonyme;

            // Assert
            Assert.Equal("Bob", pseudo);
        }

        [Fact]
        public void InitialisationNombreDePartieJoueur()
        {
            // Arrange
            var joueur = new Joueur("Bob", 2);

            // Act
            int nbPartie = joueur.NbParties;

            // Assert
            Assert.Equal(2, nbPartie);
        }

        [Fact]
        public void Equals_MemePseudonyme()
        {
            // Arrange
            var joueur1 = new Joueur ( "aaaa", 4 );
            var joueur2 = new Joueur ("aaaa", 4);

            // Act
            var sontEgaux = joueur1.Equals(joueur2);

            // Assert
            Assert.True(sontEgaux);
        }

        [Fact]
        public void Equals_PseudonymesDifferents()
        {
            // Arrange
            var joueur1 = new Joueur("aaaa", 4);
            var joueur2 = new Joueur("bbbb", 4);

            // Act
            var sontEgaux = joueur1.Equals(joueur2);

            // Assert
            Assert.False(sontEgaux);
        }

        

    }
}
