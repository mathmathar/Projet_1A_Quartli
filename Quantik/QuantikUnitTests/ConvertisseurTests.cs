using QuantikModel;

namespace QuantikUnitTests
{
    public class ConvertisseurTests
    {
        [Fact]
        public void Convertion()
        {
            //Arrange
            int x = 1;
            int y = 2;
            ConvertisseurCoordonneeTableau convertisseur = new();


            //Act
            int? convertion = convertisseur.Convertisseur(new Coordonnee { X = x, Y = y });


            //Assert
            Assert.Equal(9, convertion);
        }

        [Fact]
        public void ConvertionInverseX()
        {
            // Arrange
            int index = 9;
            ConvertisseurCoordonneeTableau convertisseur = new();

            // Act
            int x = convertisseur.ConvertisseurInverseX(index);

            // Assert
            Assert.Equal(1, x); 
        }

        [Fact]
        public void ConvertionInverseY()
        {
            // Arrange
            int index = 9;
            ConvertisseurCoordonneeTableau convertisseur = new();

            // Act
            int y = convertisseur.ConvertisseurInverseY(index);

            // Assert
            Assert.Equal(2, y);
        }

        [Fact]
        public void ConvertionInverse()
        {
            //Arrange
            int x = 1;
            int y = 2;
            Coordonnee coordonnee = new Coordonnee(x, y);
            ConvertisseurCoordonneeTableau convertisseur = new();


            //Act
            Coordonnee? convertion = convertisseur.ConvertisseurInverse(9);


            //Assert
            Assert.Equal(coordonnee, convertion);
        }
    }
}
