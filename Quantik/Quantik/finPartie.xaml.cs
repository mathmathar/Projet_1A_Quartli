using Persistance;
using QuantikModel;
using System.Diagnostics;

namespace Quantik;

public partial class FinPartie : MasquerLaBarreDeNavigation
{
    Partie Partie;
    public GestionnaireDeDonnee GestionnaireDeDonnee;
    public JoueurEnPartie? _joueurGagnant;

    public FinPartie(Partie partie, ref GestionnaireDeDonnee gestionnaireDeDonnee, JoueurEnPartie? joueurGagnant, Plateau plateau)
	{
		InitializeComponent();
        GestionnaireDeDonnee = gestionnaireDeDonnee;
        Partie = partie;
        BindingContext = this;

        PartieJouee partieJouee;
        if (joueurGagnant == null)
            partieJouee = new PartieJouee(
                Partie.GestionnaireDeJoueur.Joueur1!,
                Partie.GestionnaireDeJoueur.Joueur2!,
                Partie.GestionnaireDeJoueur.JoueurCourant!,
                joueurGagnant,
                plateau,
                Partie.NombreDeCoup
            );
        else
            partieJouee = new PartieJouee(
                Partie.GestionnaireDeJoueur.Joueur1!,
                Partie.GestionnaireDeJoueur.Joueur2!,
                Partie.GestionnaireDeJoueur.JoueurCourant!,
                joueurGagnant,
                plateau,
                Partie.NombreDeCoup
            );

        gestionnaireDeDonnee.AjoutPartieJouees(partieJouee);
        gestionnaireDeDonnee.AjoutJoueurs(Partie.GestionnaireDeJoueur.Joueur1!.Pseudonyme);

        if (Partie.GestionnaireDeJoueur.Joueur2 is Humain)
            gestionnaireDeDonnee.AjoutJoueurs(Partie.GestionnaireDeJoueur.Joueur2.Pseudonyme);

        if (joueurGagnant != null)
            pseudonymeGagnant.Text = $"Joueur gagnant : {Partie.GestionnaireDeJoueur.JoueurCourant!.Pseudonyme}";
        else
            pseudonymeGagnant.Text = $"Joueur gagnant : Aucun";

        nombreDeCoups.Text = $"Nombre de coups : {Partie.NombreDeCoup.ToString()}";
        InitialiserPlateau();

        boutonChangeable.Text = "QUITTER";
        boutonChangeable.Clicked += Quitter!;
    }

    public FinPartie(PartieJouee partieJouee, ref GestionnaireDeDonnee gestionnaireDeDonnee )
    {
        InitializeComponent();
        GestionnaireDeDonnee = gestionnaireDeDonnee;

        JoueurEnPartie nouveauJoueurCourant;
        if (partieJouee.JoueurCourant == partieJouee.Joueur1)
            nouveauJoueurCourant = partieJouee.Joueur2;
        else
            nouveauJoueurCourant = partieJouee.Joueur1;

        GestionnaireDeJoueur gestionnaireDeJoueur = new(partieJouee.Joueur1, partieJouee.Joueur2, nouveauJoueurCourant);
        Partie = new(gestionnaireDeJoueur, partieJouee.Plateau);
        BindingContext = this;
        
        if(partieJouee.JoueurGagnant != null)
            pseudonymeGagnant.Text = $"Joueur gagnant : {partieJouee.JoueurGagnant.Pseudonyme}";
        else
            pseudonymeGagnant.Text = $"Joueur gagnant : Aucun";

        nombreDeCoups.Text = $"Nombre de coup : {partieJouee.NbCoupsJoues}";
        InitialiserPlateau();
        boutonChangeable.Text = "Historique";
        boutonChangeable.Clicked += HistoriqueAppuiBouton!;
    }

    private async void Menu(object sender, EventArgs e)
    {
           await Navigation.PopToRootAsync();
    }

    private async void RevancheAppui(object sender, EventArgs e)
    {
        JoueurEnPartie joueur1 = new Humain(Partie.GestionnaireDeJoueur.Joueur1!.Pseudonyme, Partie.GestionnaireDeJoueur.Joueur1.Couleur);
        JoueurEnPartie joueur2;


        if (Partie.GestionnaireDeJoueur.Joueur2 is Humain)
            joueur2 = new Humain(Partie.GestionnaireDeJoueur.Joueur2.Pseudonyme, Partie.GestionnaireDeJoueur.Joueur2.Couleur);
        else
            joueur2 = new Robot(Partie.GestionnaireDeJoueur.Joueur2!.Couleur);

        GestionnaireDeJoueur gestionnaireDeJoueur = new GestionnaireDeJoueur(joueur1, joueur2, Partie.GestionnaireDeJoueur.JoueurCourant!);
        gestionnaireDeJoueur.ChangerJoueur();
        await Navigation.PushAsync(new Jeu(gestionnaireDeJoueur, ref GestionnaireDeDonnee));
    }

    private async void NouvellePartieAppui(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DebutPartie(ref GestionnaireDeDonnee));
    }

    private Image PlateauInitialisation(object sender, EventArgs? e)
    {
        Image imageSource;

        var button = sender as Button;
        if (int.TryParse(button!.ClassId, out int indexPiece))
        {
            Piece? piece = Partie.Plateau.RetournerPiece(indexPiece);
            if (piece != null)
            {
                if (piece.Couleur == "be" || piece.Couleur == "Be" || piece.Couleur == "beige" || piece.Couleur == "Beige")
                    imageSource = new Image { Source = $"{piece.Forme.ToLower()}_beige.png" };
                else
                    imageSource = new Image { Source = $"{piece.Forme.ToLower()}_bordeaux.png" };
            }
            else
            {
                imageSource = new Image { Source = "" };
            }
        }
        else
            imageSource = new Image { Source = "" }; ;

        return imageSource;
    }

    private void InitialiserPlateau()
    {
        for (int i = 0; i < 16; i++)
        {
            Button btn = this.FindByName<Button>($"Case{i}");
            if (btn != null)
            {
                Image img = PlateauInitialisation(btn, null);
                btn.ImageSource = img.Source;
            }
        }
    }

    private void Quitter(object sender, EventArgs e)
    {
        Application.Current!.Quit();
    }

    private async void HistoriqueAppuiBouton(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Historique(ref GestionnaireDeDonnee));
    }
}