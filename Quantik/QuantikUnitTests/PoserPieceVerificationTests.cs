using System;
using QuantikModel;

namespace QuantikUnitTests
{
    public class PoserPieceVerificationTests
    {

        [Fact]

        public void PoserPieceVerification_ColonneAccessibleVerification_vrai()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");
            int index2 = convertisseur.Convertisseur(new Coordonnee(1, 0));
            var piece2 = new Piece("Cube", "bordeaux");
            int index3 = convertisseur.Convertisseur(new Coordonnee(2, 0));
            var piece3 = new Piece("Cylindre", "beige");
            int index4 = convertisseur.Convertisseur(new Coordonnee(3, 0));
            var piece4 = new Piece("sphere", "bordeaux");

            plateau.RecevoirPiece(index1, piece1);
            plateau.RecevoirPiece(index2, piece2);
            plateau.RecevoirPiece(index3, piece3);


            //Act
            bool pose = peutPose.ColonneAccessibleVerification(plateau, piece4, index4);


            //Assert
            Assert.True(pose);
        }

        [Fact]
        public void PoserPieceVerification_ColonneAccessibleVerification_faux()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");
           
            int indexTest = convertisseur.Convertisseur(new Coordonnee(0, 3));
            var pieceTest = new Piece("Cone", "bordeaux");

            plateau.RecevoirPiece(index1, piece1);


            //Act
            bool pose = peutPose.ColonneAccessibleVerification(plateau, pieceTest, indexTest);


            //Assert
            Assert.False(pose);
        }


        [Fact]
        public void PoserPieceVerification_LigneAccessibleVerification_vrai()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");
            int index2 = convertisseur.Convertisseur(new Coordonnee(0, 1));
            var piece2 = new Piece("Cube", "bordeaux");
            int index3 = convertisseur.Convertisseur(new Coordonnee(0, 2));
            var piece3 = new Piece("Cylindre", "beige");
            int index4 = convertisseur.Convertisseur(new Coordonnee(0, 3));
            var piece4 = new Piece("sphere", "bordeaux");

            plateau.RecevoirPiece(index1, piece1);
            plateau.RecevoirPiece(index2, piece2);
            plateau.RecevoirPiece(index3, piece3);


            //Act
            bool? pose = peutPose.LigneAccessibleVerification(plateau, piece4, index4);


            //Assert
            Assert.True(pose);
        }

        [Fact]
        public void PoserPieceVerification_LigneAccessibleVerification_faux()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");

            int indexTest = convertisseur.Convertisseur(new Coordonnee(3, 0));
            var pieceTest = new Piece("Cone", "bordeaux");

            plateau.RecevoirPiece(index1, piece1);

            //Act
            bool pose = peutPose.LigneAccessibleVerification(plateau, pieceTest, indexTest);


            //Assert
            Assert.False(pose);
        }

        [Fact]
        public void PoserPieceVerification_RegionAccessibleVerification_vrai()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");
            int index2 = convertisseur.Convertisseur(new Coordonnee(1, 0));
            var piece2 = new Piece("Cube", "bordeaux");
            int index3 = convertisseur.Convertisseur(new Coordonnee(0, 1));
            var piece3 = new Piece("Cylindre", "beige");
            int index4 = convertisseur.Convertisseur(new Coordonnee(1, 1));
            var piece4 = new Piece("sphere", "bordeaux");

            plateau.RecevoirPiece(index1, piece1);
            plateau.RecevoirPiece(index2, piece2);
            plateau.RecevoirPiece(index3, piece3);


            //Act
            bool? pose = peutPose.RegionAccessibleVerification(plateau, piece4, index4);


            //Assert
            Assert.True(pose);
        }

        [Fact]
        public void PoserPieceVerification_RegionAccessibleVerification_faux()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");
 
            int indexTest = convertisseur.Convertisseur(new Coordonnee(1, 1));
            var pieceTest = new Piece("Cone", "bordeaux");

            plateau.RecevoirPiece(index1, piece1);


            //Act
            bool pose = peutPose.RegionAccessibleVerification(plateau, pieceTest, indexTest);


            //Assert
            Assert.False(pose);
        }

        [Fact]
        public void PoserPieceVerification_CaseAccessibleVerification_vrai()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");

            //Act
            bool? pose = peutPose.CaseAccessibleVerification(plateau, piece1, index1);


            //Assert
            Assert.True(pose);
        }


        [Fact]
        public void PoserPieceVerification_CaseAccessibleVerification_faux()
        {
            //Arrange
            PoserPieceVerification peutPose = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index1 = convertisseur.Convertisseur(new Coordonnee(0, 0));
            var piece1 = new Piece("Cone", "beige");
            int index2 = convertisseur.Convertisseur(new Coordonnee(0, 1));
            var piece2 = new Piece("Cube", "bordeaux");


            plateau.RecevoirPiece(index1, piece1);



            //Act
            bool? pose = peutPose.CaseAccessibleVerification(plateau, piece2, index1);


            //Assert
            Assert.False(pose);
        }

        [Fact]
        public void PosePieceCondition_ToutesConditionsVraies()
        {
            // Arrange
            PoserPieceVerification verif = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            var piece = new Piece("Sphere", "beige");
            int index = convertisseur.Convertisseur(new Coordonnee(3, 3));


            // Act
            bool resultat = verif.PoserUnePieceVerification(plateau, piece, index);


            // Assert
            Assert.True(resultat);
        }

        [Fact]
        public void PosePieceCondition_LigneInaccessible()
        {
            // Arrange
            PoserPieceVerification verification = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index = convertisseur.Convertisseur(new Coordonnee(3, 0));
            var pieceTest = new Piece("Cone", "bordeaux");

            plateau.RecevoirPiece(convertisseur.Convertisseur(new Coordonnee(0, 0)), new Piece("Cone", "beige"));
            
            // Act
            bool resultat = verification.PoserUnePieceVerification(plateau, pieceTest, index);

            // Assert
            Assert.False(resultat);
        }

        [Fact]
        public void PosePieceCondition_ColonneInaccessible()
        {
            // Arrange
            PoserPieceVerification verification = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index = convertisseur.Convertisseur(new Coordonnee(3, 0));
            var pieceTest = new Piece("Cone", "bordeaux");

            plateau.RecevoirPiece(convertisseur.Convertisseur(new Coordonnee(3, 2)), new Piece("Cone", "beige"));

            // Act
            bool resultat = verification.PoserUnePieceVerification(plateau, pieceTest, index);

            // Assert
            Assert.False(resultat);
        }

        [Fact]
        public void PosePieceCondition_RegionInaccessible()
        {
            // Arrange
            PoserPieceVerification verification = new();
            Plateau plateau = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            int index = convertisseur.Convertisseur(new Coordonnee(3, 0));
            var pieceTest = new Piece("Cone", "bordeaux");

            plateau.RecevoirPiece(convertisseur.Convertisseur(new Coordonnee(3, 1)), new Piece("Cone", "beige"));

            // Act
            bool resultat = verification.PoserUnePieceVerification(plateau, pieceTest, index);

            // Assert
            Assert.False(resultat);
        }
    }
}