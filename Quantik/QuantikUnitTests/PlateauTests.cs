using QuantikModel;

namespace QuantikUnitTests
{
    public class PlateauTets
    {
        [Fact]
        public void CréationPlateau()
        {
            //Arrange
            var plateau = new Plateau();


            //Assert
            Assert.NotNull(plateau);
        }

        [Fact]
        public void Plateau_RecevoirPiece_RetournerPiece()
        {
            //Arrange
            var plateau = new Plateau();
            var piece = new Piece("Cone", "beige");


            //Act
            plateau.RecevoirPiece(0, piece);


            //Assert
            Assert.Equal(plateau.RetournerPiece(0), piece);
        }
    }
}
