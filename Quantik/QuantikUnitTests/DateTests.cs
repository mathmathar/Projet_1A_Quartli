using System;
using QuantikModel;

namespace QuantikUnitTests
{
    public class DateTests
    {
        [Fact]
        public void Date_Constructeur_AssigneJourCorrectement()
        {
            // Arrange
            int jour = 12;
            int mois = 6;
            int annee = 2024;

            // Act
            var date = new Date(jour, mois, annee);

            // Assert
            Assert.Equal(jour, date.Jour);
        }

        [Fact]
        public void Date_Constructeur_AssigneMoisCorrectement()
        {
            // Arrange
            int jour = 12;
            int mois = 6;
            int annee = 2024;

            // Act
            var date = new Date(jour, mois, annee);

            // Assert
            Assert.Equal(mois, date.Mois);
        }

        [Fact]
        public void Date_Constructeur_AssigneAnneeCorrectement()
        {
            // Arrange
            int jour = 12;
            int mois = 6;
            int annee = 2024;

            // Act
            var date = new Date(jour, mois, annee);

            // Assert
            Assert.Equal(annee, date.Annee);
        }

    }
}
