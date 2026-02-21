using QuantikModel;
using Persistance;

namespace Quantik
{
    public partial class Accueil : MasquerLaBarreDeNavigation
    {
        GestionnaireDeDonnee _gestionnaireDeDonnee;

        public Accueil(ref GestionnaireDeDonnee gestionnaireDeDonnee)
        {
            _gestionnaireDeDonnee = gestionnaireDeDonnee;
            InitializeComponent();
        }



        private async void Jouer(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DebutPartie(ref _gestionnaireDeDonnee));
        }

        private async void Historique(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Historique(ref _gestionnaireDeDonnee));
        }

        private void Quitter(object sender, EventArgs e)
        {
            Application.Current!.Quit();
        }

        private async void Regle(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Regle());
        }

        private async void Parametre(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Parametre());
        }

        private async void Credit(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Credit());
        }
    }
}
