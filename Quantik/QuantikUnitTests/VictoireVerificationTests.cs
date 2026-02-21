using System;
using QuantikModel;

namespace QuantikUnitTests
{
    public class VictoireVerificationTests
    {
        [Fact]
        public void VictoireVerification_LigneVictoireVerification_vrai()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Sphere", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(1, piece2);
            plateau.RecevoirPiece(2, piece3);
            plateau.RecevoirPiece(3, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.LigneVictoireVerification(plateau, 0);


            //Assert
            Assert.True(gain);
        }

        [Fact]
        public void VictoireVerification_LigneVictoireVerification_faux_ligne()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Sphere", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(1, piece2);
            plateau.RecevoirPiece(2, piece3);
            plateau.RecevoirPiece(7, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.LigneVictoireVerification(plateau, 0);


            //Assert
            Assert.False(gain);
        }


        [Fact]
        public void VictoireVerification_LigneVictoireVerification_faux_forme()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Cone", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(1, piece2);
            plateau.RecevoirPiece(2, piece3);
            plateau.RecevoirPiece(3, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.LigneVictoireVerification(plateau, 0);


            //Assert
            Assert.False(gain);
        }

        [Fact]
        public void VictoireVerification_ColonneVictoireVerification_vrai()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("sphere", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(4, piece2);
            plateau.RecevoirPiece(8, piece3);
            plateau.RecevoirPiece(12, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.ColonneVictoireVerification(plateau, 0);


            //Assert
            Assert.True(gain);
        }

        [Fact]
        public void VictoireVerification_ColonneVictoireVerification_faux_colonne()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("sphere", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(4, piece2);
            plateau.RecevoirPiece(8, piece3);
            plateau.RecevoirPiece(10, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.ColonneVictoireVerification(plateau, 0);


            //Assert
            Assert.False(gain);
        }

        [Fact]
        public void VictoireVerification_ColonneVictoireVerification_faux_forme()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Cube", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(4, piece2);
            plateau.RecevoirPiece(8, piece3);
            plateau.RecevoirPiece(12, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.ColonneVictoireVerification(plateau, 0);


            //Assert
            Assert.False(gain);
        }

        [Fact]
        public void VictoireVerification_RegionVictoireVerification_vrai_partieHautePlateau()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Sphere", "beige");
            
            plateau.RecevoirPiece(2, piece1);
            plateau.RecevoirPiece(3, piece2);
            plateau.RecevoirPiece(6, piece3);
            plateau.RecevoirPiece(7, piece4);

            VictoireVerification victoireVerification = new ();

            //Act
            bool gain = victoireVerification.RegionVictoireVerification(plateau, 7);


            //Assert
            Assert.True(gain);
        }

        [Fact]
        public void VictoireVerification_RegionVictoireVerification_faux_region()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Sphere", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(1, piece2);
            plateau.RecevoirPiece(13, piece3);
            plateau.RecevoirPiece(5, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.RegionVictoireVerification(plateau, 0);


            //Assert
            Assert.False(gain);
        }

        [Fact]
        public void VictoireVerification_RegionVictoireVerification_faux_forme()
        {
            //Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Cube", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(1, piece2);
            plateau.RecevoirPiece(4, piece3);
            plateau.RecevoirPiece(5, piece4);

            VictoireVerification victoireVerification = new();


            //Act
            bool gain = victoireVerification.RegionVictoireVerification(plateau, 0);


            //Assert
            Assert.False(gain);
        }

        [Fact]
        public void VictoireVerification_RegionVictoireVerification_vrai_partieBassePlateau()
        {
            // Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Sphere", "beige");

            plateau.RecevoirPiece(10, piece1);
            plateau.RecevoirPiece(11, piece2);
            plateau.RecevoirPiece(14, piece3);
            plateau.RecevoirPiece(15, piece4);

            var victoireVerification = new VictoireVerification();

            // Act
            bool gain = victoireVerification.RegionVictoireVerification(plateau, 15);

            // Assert
            Assert.True(gain);
        }

        [Fact]
        public void VictoireVerification_RegionVictoireVerification_faux_3Pieces()
        {
            // Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(1, piece2);
            plateau.RecevoirPiece(4, piece3);

            var victoireVerification = new VictoireVerification();

            // Act
            bool gain = victoireVerification.RegionVictoireVerification(plateau, 0);

            // Assert
            Assert.False(gain);
        }

        [Fact]
        public void VictoireVerification_VictoireDUnJoueur_vrai()
        {
            // Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Sphere", "beige");

            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(1, piece2);
            plateau.RecevoirPiece(4, piece3);
            plateau.RecevoirPiece(5, piece4);

            var victoireVerification = new VictoireVerification();

            // Act
            bool gain = victoireVerification.VictoireDUnJoueur(plateau, 0);

            // Assert
            Assert.True(gain);
        }

        [Fact]
        public void VictoireVerification_VictoireDUnJoueur_faux()
        {
            // Arrange
            var plateau = new Plateau();
            var piece1 = new Piece("Cone", "beige");
            var piece2 = new Piece("Cube", "beige");
            var piece3 = new Piece("Cylindre", "beige");
            var piece4 = new Piece("Cone", "beige");


            plateau.RecevoirPiece(0, piece1);
            plateau.RecevoirPiece(4, piece2);
            plateau.RecevoirPiece(8, piece3);
            plateau.RecevoirPiece(12, piece4);


            var victoireVerification = new VictoireVerification();

            // Act
            bool gain = victoireVerification.VictoireDUnJoueur(plateau, 0);

            // Assert
            Assert.False(gain);
        }
    }
}
