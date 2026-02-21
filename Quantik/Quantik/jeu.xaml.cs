using Persistance;
using QuantikModel;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Runtime.CompilerServices;

namespace Quantik;

public partial class Jeu : MasquerLaBarreDeNavigation, INotifyPropertyChanged
{
    public Partie Partie { get; private set; }

    public GestionnaireDeDonnee _gestionnaireDeDonnee;

    private Piece? _pieceAPoser = null;



    public new event PropertyChangedEventHandler? PropertyChanged;

    private void ChangementDEtatDesBoutonsDesPiecesDUnJoueur([CallerMemberName] string attribut = null!)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(attribut));

    private bool _boutonCubePieceJoueur1Appuyable { get; set; }
    private bool _boutonConePieceJoueur1Appuyable { get; set; }
    private bool _boutonCylindrePieceJoueur1Appuyable { get; set; }
    private bool _boutonSpherePieceJoueur1Appuyable { get; set; }

    private bool _boutonCubePieceJoueur2Appuyable { get; set; }
    private bool _boutonConePieceJoueur2Appuyable { get; set; }
    private bool _boutonCylindrePieceJoueur2Appuyable { get; set; }
    private bool _boutonSpherePieceJoueur2Appuyable { get; set; }



    public bool BoutonCubePieceJoueur1Appuyable
    {
        get => _boutonCubePieceJoueur1Appuyable;
        set
        {
            if (_boutonCubePieceJoueur1Appuyable == value)
                return;

            _boutonCubePieceJoueur1Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }

    public bool BoutonConePieceJoueur1Appuyable
    {
        get => _boutonConePieceJoueur1Appuyable;
        set
        {
            if (_boutonConePieceJoueur1Appuyable == value)
                return;

            _boutonConePieceJoueur1Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }

    public bool BoutonCylindrePieceJoueur1Appuyable
    {
        get => _boutonCylindrePieceJoueur1Appuyable;
        set
        {
            if (_boutonCylindrePieceJoueur1Appuyable == value)
                return;

            _boutonCylindrePieceJoueur1Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }

    public bool BoutonSpherePieceJoueur1Appuyable
    {
        get => _boutonSpherePieceJoueur1Appuyable;
        set
        {
            if (_boutonSpherePieceJoueur1Appuyable == value)
                return;

            _boutonSpherePieceJoueur1Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }

    public bool BoutonCubePieceJoueur2Appuyable
    {
        get => _boutonCubePieceJoueur2Appuyable;
        set
        {
            if (_boutonCubePieceJoueur2Appuyable == value)
                return;

            _boutonCubePieceJoueur2Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }

    public bool BoutonConePieceJoueur2Appuyable
    {
        get => _boutonConePieceJoueur2Appuyable;
        set
        {
            if (_boutonConePieceJoueur2Appuyable == value)
                return;

            _boutonConePieceJoueur2Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }

    public bool BoutonCylindrePieceJoueur2Appuyable
    {
        get => _boutonCylindrePieceJoueur2Appuyable;
        set
        {
            if (_boutonCylindrePieceJoueur2Appuyable == value)
                return;

            _boutonCylindrePieceJoueur2Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }

    public bool BoutonSpherePieceJoueur2Appuyable
    {
        get => _boutonSpherePieceJoueur2Appuyable;
        set
        {
            if (_boutonSpherePieceJoueur2Appuyable == value)
                return;

            _boutonSpherePieceJoueur2Appuyable = value;
            ChangementDEtatDesBoutonsDesPiecesDUnJoueur();
        }
    }





    public Jeu(GestionnaireDeJoueur gestionnaireDeJoueur, ref GestionnaireDeDonnee gestionnaireDeDonnee)
    {
        InitializeComponent();
        _gestionnaireDeDonnee = gestionnaireDeDonnee;
        Partie = new(gestionnaireDeJoueur);

        JoueurQuiJoue.Text = gestionnaireDeJoueur.JoueurCourant!.Pseudonyme;
        AssignationCouleur(Partie.GestionnaireDeJoueur.Joueur1!);
        ChangerLAccessibiliteDesBoutonsDesPiecesDesJoueurs();

        BindingContext = this;

        if (Partie.GestionnaireDeJoueur.JoueurCourant is Robot)
            RobotJoue();
    }

    public Jeu(PartieJouee partieJouee, ref GestionnaireDeDonnee gestionnaireDeDonnee)
    {
        InitializeComponent();
        GestionnaireDeJoueur gestionnaireDeJoueur = new(partieJouee.Joueur1, partieJouee.Joueur2, partieJouee.JoueurCourant!);
        Partie = new Partie(gestionnaireDeJoueur, partieJouee.Plateau);
        _gestionnaireDeDonnee = gestionnaireDeDonnee;

        JoueurQuiJoue.Text = Partie.GestionnaireDeJoueur.JoueurCourant!.Pseudonyme;
        AssignationCouleur(partieJouee.Joueur1);
        InitialiserPlateauDUnePartieCommencee();
        ChangerLAccessibiliteDesBoutonsDesPiecesDesJoueurs();

        BindingContext = this;

        if (Partie.GestionnaireDeJoueur.JoueurCourant is Robot)
            RobotJoue();
    }





    private void RobotJoue()
    {
        if (Partie.GestionnaireDeJoueur.JoueurCourant is Robot)
        {
            ConvertisseurCoordonneeTableau convertisseur = new ConvertisseurCoordonneeTableau();
            int indexPiece;
            string[] InventaireNom = ["cube", "cone", "cylindre", "sphere"];
            _pieceAPoser = Partie.GestionnaireDeJoueur.JoueurCourant.SelectionnerPiece(Partie.Plateau);
            Coordonnee coordonneePiece = Partie.GestionnaireDeJoueur.JoueurCourant.PoserPiece(new Coordonnee(0, 0), _pieceAPoser, Partie.Plateau);

            for (int i = 0; i < 4; i++)
                if (_pieceAPoser.Forme == InventaireNom[i])
                {
                    CubeJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2!.Inventaire[0]}";
                    ConeJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2.Inventaire[1]}";
                    CylindreJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2.Inventaire[2]}";
                    SphereJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2.Inventaire[3]}";

                    indexPiece = convertisseur.Convertisseur(coordonneePiece);

                    Partie.Plateau.RecevoirPiece( indexPiece, _pieceAPoser);

                    Button bouton = this.FindByName<Button>($"Case{indexPiece}");
                    Image img = PlateauInitialisation(bouton, null);
                    bouton.ImageSource = img.Source;

                    Partie.NombreDeCoup++;
                    Victoire(indexPiece);

                    if (!ChangerJoueur())
                        PartieNulle();

                    JoueurQuiJoue.Text = Partie.GestionnaireDeJoueur.JoueurCourant.Pseudonyme;
                    _pieceAPoser = null;
                    return;
                }
        }
    }



    private async void Menu(object sender, EventArgs e)
    {
        PartieJouee partieJouee = new (
            Partie.GestionnaireDeJoueur.Joueur1!,
            Partie.GestionnaireDeJoueur.Joueur2!,
            Partie.GestionnaireDeJoueur.JoueurCourant!,
            null,
            Partie.Plateau,
            Partie.NombreDeCoup
        );

        _gestionnaireDeDonnee.AjoutPartieJouees(partieJouee);
        _gestionnaireDeDonnee.AjoutJoueurs(Partie.GestionnaireDeJoueur.Joueur1!.Pseudonyme);

        if (Partie.GestionnaireDeJoueur.Joueur2 is Humain)
            _gestionnaireDeDonnee.AjoutJoueurs(Partie.GestionnaireDeJoueur.Joueur2.Pseudonyme);

        await Navigation.PopToRootAsync();
    }



    private void AssignationCouleur(JoueurEnPartie joueur)
    {
        if (joueur.Couleur == "be" || joueur.Couleur == "Beige" || joueur.Couleur == "beige" || joueur.Couleur == "Be")
        {
            CubeJoueur1.ImageSource = "cube_beige.png";
            ConeJoueur1.ImageSource = "cone_beige.png";
            CylindreJoueur1.ImageSource = "cylindre_beige.png";
            SphereJoueur1.ImageSource = "sphere_beige.png";

            CubeJoueur2.ImageSource = "cube_bordeaux.png";
            ConeJoueur2.ImageSource = "cone_bordeaux.png";
            CylindreJoueur2.ImageSource = "cylindre_bordeaux.png";
            SphereJoueur2.ImageSource = "sphere_bordeaux.png";
        }
        else
        {
            CubeJoueur1.ImageSource = "cube_bordeaux.png";
            ConeJoueur1.ImageSource = "cone_bordeaux.png";
            CylindreJoueur1.ImageSource = "cylindre_bordeaux.png";
            SphereJoueur1.ImageSource = "sphere_bordeaux.png";

            CubeJoueur2.ImageSource = "cube_beige.png";
            ConeJoueur2.ImageSource = "cone_beige.png";
            CylindreJoueur2.ImageSource = "cylindre_beige.png";
            SphereJoueur2.ImageSource = "sphere_beige.png";
        }
    }



    private void AfficherPieceSelectionnee(ImageSource? imageSource)
    {
        afficherPieceSelectionnee.Source = imageSource;
    }

    private void PieceSelectionnee(object sender, EventArgs e)
    {
        Button? button = (Button)sender;
        Piece anciennePieceAPoser = new Piece(button!.ClassId, Partie.GestionnaireDeJoueur.JoueurCourant!.Couleur);

        if (_pieceAPoser != anciennePieceAPoser)
            AfficherPieceSelectionnee(null);

        MessageCaseInaccessibleCacher();


        string[] InventaireNom = ["cube", "cone", "cylindre", "sphere"];

        for (int i = 0; i < 4; i++)
        {
            if (button.ClassId == InventaireNom[i]
                && Partie.GestionnaireDeJoueur.JoueurCourant.Inventaire[i] > 0)
            {
                _pieceAPoser = new Piece(button.ClassId, Partie.GestionnaireDeJoueur.JoueurCourant.Couleur);
                if (_pieceAPoser.Couleur == "be" || _pieceAPoser.Couleur == "Be" || _pieceAPoser.Couleur == "beige" || _pieceAPoser.Couleur == "Beige")
                    AfficherPieceSelectionnee($"{_pieceAPoser.Forme.ToLower()}_beige.png");
                else
                    AfficherPieceSelectionnee($"{_pieceAPoser.Forme.ToLower()}_bordeaux.png");
            }
        }
    }





   private async void Victoire(int indexPieceJouee)
    {
        VictoireVerification victoireVerification = new VictoireVerification();
        if (victoireVerification.VictoireDUnJoueur(Partie.Plateau, indexPieceJouee))
        {
            await Navigation.PushAsync(new FinPartie(Partie, ref _gestionnaireDeDonnee, Partie.GestionnaireDeJoueur.JoueurCourant!, Partie.Plateau));
        }
    }

    private async void PartieNulle()
    {
        await Navigation.PushAsync(new FinPartie(Partie, ref _gestionnaireDeDonnee, null, Partie.Plateau));
    }



    private void MessageCaseInaccessibleCacher()
    {
        BordureNiveauHautCaseInaccesible.IsVisible = false;
    }

    private void MessageCaseInaccessibleAfficher(string message)
    {
        BordureNiveauHautCaseInaccesible.IsVisible = true;
        LabelCaseInaccessible.Text = message;
    }

    private void ChangerLAccessibiliteDesBoutonsDesPiecesDesJoueurs()
    {
        if (Partie.GestionnaireDeJoueur.JoueurCourant == Partie.GestionnaireDeJoueur.Joueur1)
        {
            if (Partie.GestionnaireDeJoueur.Joueur1!.Inventaire[0] != 0)
                BoutonCubePieceJoueur1Appuyable = true;

            if (Partie.GestionnaireDeJoueur.Joueur1.Inventaire[1] != 0)
                BoutonConePieceJoueur1Appuyable = true;

            if (Partie.GestionnaireDeJoueur.Joueur1.Inventaire[2] != 0)
                BoutonCylindrePieceJoueur1Appuyable = true;

            if (Partie.GestionnaireDeJoueur.Joueur1.Inventaire[3] != 0)
                BoutonSpherePieceJoueur1Appuyable = true;

            BoutonCubePieceJoueur2Appuyable = false;
            BoutonConePieceJoueur2Appuyable = false;
            BoutonCylindrePieceJoueur2Appuyable = false;
            BoutonSpherePieceJoueur2Appuyable = false;
        }
        else
        {
            BoutonCubePieceJoueur1Appuyable = false;
            BoutonConePieceJoueur1Appuyable = false;
            BoutonCylindrePieceJoueur1Appuyable = false;
            BoutonSpherePieceJoueur1Appuyable = false;

            if (Partie.GestionnaireDeJoueur.Joueur2!.Inventaire[0] != 0)
                BoutonCubePieceJoueur2Appuyable = true;

            if (Partie.GestionnaireDeJoueur.Joueur2.Inventaire[1] != 0)
                BoutonConePieceJoueur2Appuyable = true;

            if (Partie.GestionnaireDeJoueur.Joueur2.Inventaire[2] != 0)
                BoutonCylindrePieceJoueur2Appuyable = true;

            if (Partie.GestionnaireDeJoueur.Joueur2.Inventaire[3] != 0)
                BoutonSpherePieceJoueur2Appuyable = true;
        }
    }

    private bool ChangerJoueur()
    {
        Partie.GestionnaireDeJoueur.ChangerJoueur();
        ChangerLAccessibiliteDesBoutonsDesPiecesDesJoueurs();

        PoserPieceVerification poserPieceVerification = new();
        return poserPieceVerification.PoserUnePieceEstPossible(Partie.Plateau, Partie.GestionnaireDeJoueur.JoueurCourant!);
    }

    private void PieceJouee(object sender, EventArgs e)
    {
        PoserPieceVerification poserPieceVerification = new();
        poserPieceVerification.CaseInaccessible += (message) => MessageCaseInaccessibleAfficher(message);
        string[] InventaireNom = ["cube", "cone", "cylindre", "sphere"];

        int indexPiece;
        Button? button = (Button)sender;
        if (int.TryParse(button!.ClassId, out indexPiece)
            && _pieceAPoser != null
            && Partie.Plateau.RetournerPiece(indexPiece) == null
            && poserPieceVerification.PoserUnePieceVerification(Partie.Plateau, _pieceAPoser, indexPiece))
            for (int i = 0; i < 4; i++)
                if (_pieceAPoser.Forme == InventaireNom[i])
                {
                    Partie.GestionnaireDeJoueur.JoueurCourant!.DecrementerInventaire(i);

                    if (Partie.GestionnaireDeJoueur.JoueurCourant == Partie.GestionnaireDeJoueur.Joueur1)
                    {
                        CubeJoueur1.Text = $" × {Partie.GestionnaireDeJoueur.Joueur1.Inventaire[0]}";
                        ConeJoueur1.Text = $" × {Partie.GestionnaireDeJoueur.Joueur1.Inventaire[1]}";
                        CylindreJoueur1.Text = $" × {Partie.GestionnaireDeJoueur.Joueur1.Inventaire[2]}";
                        SphereJoueur1.Text = $" × {Partie.GestionnaireDeJoueur.Joueur1.Inventaire[3]}";
                    }
                    else
                    {
                        CubeJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2!.Inventaire[0]}";
                        ConeJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2.Inventaire[1]}";
                        CylindreJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2.Inventaire[2]}";
                        SphereJoueur2.Text = $" × {Partie.GestionnaireDeJoueur.Joueur2.Inventaire[3]}";
                    }


                    MessageCaseInaccessibleCacher();

                    Partie.Plateau.RecevoirPiece(indexPiece, _pieceAPoser);
                    button.ImageSource = afficherPieceSelectionnee.Source;
                    AfficherPieceSelectionnee(null);
                    _pieceAPoser = null;
                    Partie.NombreDeCoup++;

                    Victoire(indexPiece);

                    if (!ChangerJoueur())
                        PartieNulle();

                    JoueurQuiJoue.Text = Partie.GestionnaireDeJoueur.JoueurCourant.Pseudonyme;
                    _pieceAPoser = null;
                    RobotJoue();
                    break;
                }
    }



    private Image PlateauInitialisation(object sender, EventArgs? e) 
    {
        Image imageSource = new Image();

        int indexPiece;
        Button? button = (Button)sender;
        if (int.TryParse(button!.ClassId, out indexPiece))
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

    private void InitialiserPlateauDUnePartieCommencee()
    {
        for (int i = 0; i < 16; i++)
        {
            Button bouton = this.FindByName<Button>($"Case{i}");
            if (bouton != null)
            {
                Image img = PlateauInitialisation(bouton, null);
                bouton.ImageSource = img.Source;
            }
        }
    }
}