using QuantikModel;

namespace QuantikUnitTests
{
    public class PieceTests
    {
        [Fact]
        public void CréationPiece()
        {
            //Arrange
            var piece = new Piece("Cone", "beige");


            //Assert
            Assert.NotNull(piece);
        }

        [Fact]
        public void Piece_GetForme()
        {
            //Arrange
            string forme = "Cone";
            
            //Act
            Piece piece = new Piece(forme, "beige");

            //Assert
            Assert.Equal(piece.Forme, forme);
        }

        [Fact]
        public void Piece_GetCouleur()
        {
            //Arrange
            string couleur = "beige";

            //Act
            Piece piece = new Piece("Cone", couleur);

            //Assert
            Assert.Equal(piece.Couleur, couleur);
        }
    }
}
