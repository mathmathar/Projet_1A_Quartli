using System;
using QuantikModel;

namespace QuantikUnitTests
{
    public class CoordonneeTests
    {
        [Fact]
        public void InitialisationCoordonnee()
        {
            // Arrange
            Coordonnee coordonnee = new Coordonnee(2, 3);

            // Assert
            Assert.Equal(2, coordonnee.X);
            Assert.Equal(3, coordonnee.Y);
        }
    }
}
