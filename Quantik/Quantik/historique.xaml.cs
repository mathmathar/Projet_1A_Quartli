using QuantikModel;
using Persistance;
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace Quantik;

public partial class Historique : MasquerLaBarreDeNavigation
{
    private GestionnaireDeDonnee _gestionnaireDeDonnee;

    public ReadOnlyCollection<PartieJouee>? Parties { get; private set; }
    public ReadOnlyCollection<PartieJouee>? PartiesVSJoueur { get; private set; }
    public ReadOnlyCollection<PartieJouee>? PartiesVSRobot { get; private set; }
    public ReadOnlyCollection<Joueur> JoueursExistant { get; private set; }


    public Historique(ref GestionnaireDeDonnee gestionnaireDeDonnee)
    {
        _gestionnaireDeDonnee = gestionnaireDeDonnee;

        updateParties(_gestionnaireDeDonnee.PartieJouees);
        JoueursExistant = new ReadOnlyCollection<Joueur>(_gestionnaireDeDonnee.Joueurs);

        BindingContext = this;
        InitializeComponent();
    }

    private void updateParties(List<PartieJouee> parties)
    {
        List<PartieJouee> partiesVSJoueur = new();
        List<PartieJouee> partiesVSRobot = new();
        foreach (PartieJouee p in parties)
        {
            if (p.Joueur2 is Robot)
            {
                partiesVSRobot.Add(p);
            }
            else
            {
                partiesVSJoueur.Add(p);
            }
        }

        Parties = new ReadOnlyCollection<PartieJouee>(parties);
        PartiesVSJoueur = new ReadOnlyCollection<PartieJouee>(partiesVSJoueur);
        PartiesVSRobot = new ReadOnlyCollection<PartieJouee>(partiesVSRobot);
    }

    private async void Menu(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void AfficherPartieButton(object sender, EventArgs e)
    {
        afficherPartie.IsVisible = true;
        afficherPartieVSJoueur.IsVisible = false;
        afficherPartieVSRobot.IsVisible = false;
        afficherJoueurs.IsVisible = false;
    }

    private void AfficherPartieVSJoueurButton(object sender, EventArgs e)
    {
        afficherPartie.IsVisible = false;
        afficherPartieVSJoueur.IsVisible = true;
        afficherPartieVSRobot.IsVisible = false;
        afficherJoueurs.IsVisible = false;
    }

    private void AfficherPartieVSRobotButton(object sender, EventArgs e)
    {
        afficherPartie.IsVisible = false;
        afficherPartieVSJoueur.IsVisible = false;
        afficherPartieVSRobot.IsVisible = true;
        afficherJoueurs.IsVisible = false;
    }

    private void AfficherJoueurs(object sender, EventArgs e)
    {
        afficherPartie.IsVisible = false;
        afficherPartieVSJoueur.IsVisible = false;
        afficherPartieVSRobot.IsVisible = false;
        afficherJoueurs.IsVisible = true;
    }

    private void SupprimerPartie(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.BindingContext is PartieJouee partie)
        {
            _gestionnaireDeDonnee.SuppressionPartieJouees(partie);
            updateParties(_gestionnaireDeDonnee.PartieJouees);
            OnPropertyChanged(nameof(Parties));
            OnPropertyChanged(nameof(PartiesVSJoueur));
            OnPropertyChanged(nameof(PartiesVSRobot));
        }
    }

    private void SupprimerJoueur(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.BindingContext is Joueur joueur)
        {
            _gestionnaireDeDonnee.SuppressionJoueurs(joueur);
            JoueursExistant = new ReadOnlyCollection<Joueur>(_gestionnaireDeDonnee.Joueurs);
            OnPropertyChanged(nameof(JoueursExistant));
        }
    }
    


    private async void VoirPlateau(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.BindingContext is PartieJouee partie)
        {
            await Navigation.PushAsync(new FinPartie(partie, ref _gestionnaireDeDonnee));
        }
    }

    private async void ReprendrePartie(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.BindingContext is PartieJouee partie)
        {
            PartieJouee continuerPartie = partie;
            _gestionnaireDeDonnee.SuppressionPartieJouees(partie);
            await Navigation.PushAsync(new Jeu(continuerPartie, ref _gestionnaireDeDonnee));
        }
    }
}