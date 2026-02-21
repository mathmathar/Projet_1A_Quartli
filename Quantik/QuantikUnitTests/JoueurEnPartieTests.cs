using QuantikModel;

namespace QuantikUnitTests
{
    public class JoueurEnPartieTests
    {/*
        [Fact]
        public void InitialisationHumain_Pseudo()
        {
            //Arrange
            var joueur = new Humain("Pas", "bordeaux");


            //Assert
            Assert.Equal("Pas", joueur.Pseudonyme);
        }

        [Fact]
        public void InitialisationHumain_Couleur()
        {
            //Arrange
            var joueur = new Humain("Pas", "bordeaux");


            //Assert
            Assert.Equal("bordeaux", joueur.Couleur);
        }

        [Fact]
        public void Humain_SelectionnerPiece_RetournerCouleur()
        {
            //Arrange
            var joueur = new Humain("Pas", "bordeaux");
            joueur.ChoixPiece = () => 0;
            var piece = joueur.SelectionnerPiece();

            //Assert
            Assert.Equal("bordeaux", piece.Couleur);
        }

        [Fact]
        public void Humain_SelectionnerPiece_RetournerForme()
        {
            //Arrange
            var joueur = new Humain("Pas", "bordeaux");
            joueur.ChoixPiece = () => 0;
            var piece = joueur.SelectionnerPiece();

            //Assert
            Assert.Equal("Cube", piece.Forme);
        }

        [Fact]
        public void Humain_SelectionnerPiece_DiminuerNombre1Fois()
        {
            // Arrange
            var joueur = new Humain("Pas", "bordeaux");
            joueur.ChoixPiece = () => 0; 

            // Act
            joueur.SelectionnerPiece(); 

            // Assert
            Assert.True(joueur.PeutSelectionnerPiece(0));
        }

        [Fact]
        public void Humain_SelectionnerPiece_DiminuerNombre2Fois()
        {
            // Arrange
            var joueur = new Humain("Pas", "bordeaux");
            joueur.ChoixPiece = () => 0;

            // Act
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            // Assert
            Assert.False(joueur.PeutSelectionnerPiece(0));
        }


        [Fact]
        public void Humain_InventaireSansRien_false()
        {
            // Arrange
            var joueur = new Humain("Pas", "bordeaux");

            // Assert
            Assert.False(joueur.InventaireEstVide());
        }


        [Fact]
        public void Humain_InventaireSansRien_true()
        {
            // Arrange
            var joueur = new Humain("Pas", "bordeaux");
            joueur.ChoixPiece = () => 0;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            joueur.ChoixPiece = () => 1;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            joueur.ChoixPiece = () => 2;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            joueur.ChoixPiece = () => 3;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            // Assert
            Assert.True(joueur.InventaireEstVide());
        }

        private static Coordonnee ObtenirCoordonneePiece()
        {
            Coordonnee coordonnee = new Coordonnee(0, 0);
            return coordonnee;
        }

        /*
            [Fact]
        public void Humain_Poser_Piece()
        {
            //Arrange
            JoueurEnPartie joueur = new Humain("pas", "bordeau");
            Piece pieceAPoser = new Piece("Sphere", joueur.Couleur);
            Plateau plateau = new Plateau();
            Coordonnee coordonneeAttendu = new Coordonnee(0, 0);
            joueur.PoserPiece = () => ObtenirCoordonneePiece();

            //Act
            Coordonnee coordonnee = joueur.PoserPiece(pieceAPoser, plateau);

            //Assert
            Assert.Equal(coordonnee, coordonneeAttendu);
        }
        *//*

        [Fact]
        public void InitialisationRobot_Pseudo()
        {
            // Arrange
            var robot = new Robot("beige");

            // Assert
            Assert.Equal("Robot", robot.Pseudonyme);
        }

        [Fact]
        public void InitialisationRobot_Couleur()
        {
            // Arrange
            var robot = new Robot("beige");

            // Assert
            Assert.Equal("beige", robot.Couleur);
        }

        [Fact]
        public void Robot_SelectionnerPiece_RetourneCouleur()
        {
            // Arrange
            var robot = new Robot("beige");

            // Act
            var piece = robot.SelectionnerPiece();

            // Assert
            Assert.NotNull(piece);
            Assert.Equal("beige", piece.Couleur);
        }

        [Fact]
        public void Robot_SelectionnerPiece_RetourneForme()
        {
            // Arrange
            var robot = new Robot("beige");

            // Act
            var piece = robot.SelectionnerPiece();

            // Assert
            Assert.Equal("Cube", piece.Forme);
        }

        [Fact]
        public void Robot_PoserPiece_RetourneCoordonneeValide()
        {
            // Arrange
            var robot = new Robot("Rouge");
            var plateau = new Plateau();
            var piece = new Piece("Cube", "bordeaux");

            // Act
            var coord = robot.PoserPiece(piece, plateau);

            // Assert
            Assert.InRange(coord.X, 0, 3);
            Assert.InRange(coord.Y, 0, 3);
        }

        [Fact]
        public void Robot_InventaireSansRien_false()
        {
            // Arrange
            var joueur = new Robot("bordeaux");

            // Assert
            Assert.False(joueur.InventaireEstVide());
        }


        [Fact]
        public void Robot_InventaireSansRien_true()
        {
            // Arrange
            var joueur = new Robot("bordeaux");
            joueur.ChoixPiece = () => 0;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            joueur.ChoixPiece = () => 1;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            joueur.ChoixPiece = () => 2;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            joueur.ChoixPiece = () => 3;
            joueur.SelectionnerPiece();
            joueur.SelectionnerPiece();

            // Assert
            Assert.True(joueur.InventaireEstVide());
        }

        /*        private static Coordonnee ObtenirCoordonneePiece()
        {
            Console.WriteLine("Coordonnee de la piece (x, y) : ");
            Console.Write("x : ");
            var x = int.Parse(Console.ReadLine());
            
            Console.Write("y : ");
            var y = int.Parse(Console.ReadLine());
            
            Coordonnee coordonnee = new Coordonnee(x, y);
            return coordonnee;
        }*/

    }

}
