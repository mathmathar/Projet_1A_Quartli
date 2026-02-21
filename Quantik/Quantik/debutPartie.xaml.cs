using QuantikModel;
using Persistance;
using System.Collections.ObjectModel;
using System.Threading.Tasks;


namespace Quantik;

public partial class DebutPartie : MasquerLaBarreDeNavigation
{
    private GestionnaireDeJoueur _gestionnaireDeJoueur;
    private GestionnaireDeDonnee _gestionnaireDeDonnee;
    public GestionnaireDeJoueurEnInitialisation GestionnaireDeJoueurEnInitialisation { get; private set; } = new();



    public DebutPartie(ref GestionnaireDeDonnee gestionnaireDeDonnee)
    {
        _gestionnaireDeDonnee = gestionnaireDeDonnee;
        _gestionnaireDeJoueur = new();
        InitializeComponent();

        BindingContext = this;

        GestionnaireDeJoueurEnInitialisation.Joueur1.ModificationDuPseudonyme += (pseudonyme) => ModificationDuPseudonymeDuJoueur1(pseudonyme);
        GestionnaireDeJoueurEnInitialisation.Joueur2.ModificationDuPseudonyme += (pseudonyme) => ModificationDuPseudonymeDuJoueur2(pseudonyme);
        GestionnaireDeJoueurEnInitialisation.Joueur.ModificationDuPseudonyme += (pseudonyme) => ModificationDuPseudonymeDuJoueur(pseudonyme);
    }





    void ModificationDuPseudonymeDuJoueur1(string? pseudonyme)
    {
        AnnulerPseudonymePremierJoueur.IsChecked = false;
        ConfirmerPseudonymePremierJoueur.IsChecked = false;

        MessagePseudonymeIncorrectPremierJoueur.IsVisible = false;
        BordureConfirmationPseudonymePremierJoueur.IsVisible = false;
        PseudonymeInterditPremierJoueur.IsVisible = false;
        PseudonymesNonDifferentsPremierJoueurEtSecondJoueur.IsVisible = false;

        if (_gestionnaireDeJoueur.PseudonymeChoisiAutoriseVerification(pseudonyme, _gestionnaireDeDonnee.PseudonymeInterdit) != -1)
        {
            BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
            MessagePseudonymeIncorrectPremierJoueur.IsVisible = true;
            PseudonymeInterditPremierJoueur.IsVisible = true;
        }
        else
        {
            if (_gestionnaireDeJoueur.PseudonymeChoisiInexistantVerification(pseudonyme, _gestionnaireDeDonnee.Joueurs) != -1)
                BordureConfirmationPseudonymePremierJoueur.IsVisible = true;

            if (GestionnaireDeJoueurEnInitialisation.Joueur1.Pseudonyme == GestionnaireDeJoueurEnInitialisation.Joueur2.Pseudonyme)
            {
                BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
                BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
                PseudonymesNonDifferentsPremierJoueurEtSecondJoueur.IsVisible = true;
            }
            else
                BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["Noir2"];
        }

        if (GestionnaireDeJoueurEnInitialisation.Joueur1.Pseudonyme != GestionnaireDeJoueurEnInitialisation.Joueur2.Pseudonyme
            && !AnnulerPseudonymeSecondJoueur.IsChecked)
            BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current!.Resources["Noir2"];
    }

    void ModificationDuPseudonymeDuJoueur2(string? pseudonyme)
    {
        AnnulerPseudonymeSecondJoueur.IsChecked = false;
        ConfirmerPseudonymeSecondJoueur.IsChecked = false;

        MessagePseudonymeIncorrectSecondJoueur.IsVisible = false;
        BordureConfirmationPseudonymeSecondJoueur.IsVisible = false;
        PseudonymeInterditSecondJoueur.IsVisible = false;
        PseudonymesNonDifferentsPremierJoueurEtSecondJoueur.IsVisible = false;

        if (_gestionnaireDeJoueur.PseudonymeChoisiAutoriseVerification(pseudonyme, _gestionnaireDeDonnee.PseudonymeInterdit) != -1)
        {
            BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
            MessagePseudonymeIncorrectSecondJoueur.IsVisible = true;
            PseudonymeInterditSecondJoueur.IsVisible = true;
        }
        else
        {
            if (_gestionnaireDeJoueur.PseudonymeChoisiInexistantVerification(pseudonyme, _gestionnaireDeDonnee.Joueurs) != -1)
                BordureConfirmationPseudonymeSecondJoueur.IsVisible = true;

            if (GestionnaireDeJoueurEnInitialisation.Joueur2.Pseudonyme == GestionnaireDeJoueurEnInitialisation.Joueur1.Pseudonyme)
            {
                BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
                BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
                PseudonymesNonDifferentsPremierJoueurEtSecondJoueur.IsVisible = true;
            }
            else
                BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current!.Resources["Noir2"];
        }

        if (GestionnaireDeJoueurEnInitialisation.Joueur2.Pseudonyme != GestionnaireDeJoueurEnInitialisation.Joueur1.Pseudonyme
            && !AnnulerPseudonymePremierJoueur.IsChecked)
            BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["Noir2"];
    }

    void ModificationDuPseudonymeDuJoueur(string? pseudonyme)
    {
        AnnulerPseudonymeJoueur.IsChecked = false;
        ConfirmerPseudonymeJoueur.IsChecked = false;

        MessagePseudonymeIncorrectJoueur.IsVisible = false;
        BordureConfirmationPseudonymeJoueur.IsVisible = false;
        PseudonymeInterditJoueur.IsVisible = false;

        if (_gestionnaireDeJoueur.PseudonymeChoisiAutoriseVerification(pseudonyme, _gestionnaireDeDonnee.PseudonymeInterdit) != -1)
        {
            BordureDuChoixDuPseudonymeDuJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
            MessagePseudonymeIncorrectJoueur.IsVisible = true;
            PseudonymeInterditJoueur.IsVisible = true;
        }
        else if (_gestionnaireDeJoueur.PseudonymeChoisiInexistantVerification(pseudonyme, _gestionnaireDeDonnee.Joueurs) != -1)
            BordureConfirmationPseudonymeJoueur.IsVisible = true;
        else
            BordureDuChoixDuPseudonymeDuJoueur.Stroke = (Color)Application.Current!.Resources["Noir2"];
    }





    private async void Menu(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }





    private void JoueurContreJoueur(object sender, EventArgs e)
    {
        if (!VueJoueurContreJoueur.IsVisible)
        {
            VueJoueurContreJoueur.IsVisible = true;
            VueJoueurContreRobot.IsVisible = false;
        }
    }

    private void JoueurContreRobot(object sender, EventArgs e)
    {
        if (!VueJoueurContreRobot.IsVisible)
        {
            VueJoueurContreJoueur.IsVisible = false;
            VueJoueurContreRobot.IsVisible = true;
        }
    }





    private void CouleurPremierJoueurBordeauxChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleurDuPremierJoueurBordeaux.IsChecked)
        {
            CouleurDuPremierJoueurBeige.IsChecked = false;
            CouleurDuSecondJoueurBordeaux.IsChecked = false;
            CouleurDuSecondJoueurBeige.IsChecked = true;
            CouleursAleatoiresJoueurContreJoueur.IsChecked = false;
        }
    }

    private void CouleurPremierJoueurBeigeChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleurDuPremierJoueurBeige.IsChecked)
        {
            CouleurDuPremierJoueurBordeaux.IsChecked = false;
            CouleurDuSecondJoueurBeige.IsChecked = false;
            CouleurDuSecondJoueurBordeaux.IsChecked = true;
            CouleursAleatoiresJoueurContreJoueur.IsChecked = false;
        }
    }

    private void CouleurSecondJoueurBordeauxChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleurDuSecondJoueurBordeaux.IsChecked)
        {
            CouleurDuSecondJoueurBeige.IsChecked = false;
            CouleurDuPremierJoueurBordeaux.IsChecked = false;
            CouleurDuPremierJoueurBeige.IsChecked = true;
            CouleursAleatoiresJoueurContreJoueur.IsChecked = false;
        }
    }

    private void CouleurSecondJoueurBeigeChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleurDuSecondJoueurBeige.IsChecked)
        {
            CouleurDuSecondJoueurBordeaux.IsChecked = false;
            CouleurDuPremierJoueurBeige.IsChecked = false;
            CouleurDuPremierJoueurBordeaux.IsChecked = true;
            CouleursAleatoiresJoueurContreJoueur.IsChecked = false;
        }
    }

    private void CouleursAleatoiresJoueurContreJoueurChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleursAleatoiresJoueurContreJoueur.IsChecked)
        {
            CouleurDuSecondJoueurBordeaux.IsChecked = false;
            CouleurDuPremierJoueurBeige.IsChecked = false;
            CouleurDuPremierJoueurBordeaux.IsChecked = false;
            CouleurDuSecondJoueurBeige.IsChecked = false;
        }
    }

    private void JoueurPremierCommenceLaPartieChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (JoueurPremierCommenceLaPartie.IsChecked)
            JoueurSecondCommenceLaPartie.IsChecked = false;
    }
    private void JoueurSecondCommenceLaPartieChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (JoueurSecondCommenceLaPartie.IsChecked)
            JoueurPremierCommenceLaPartie.IsChecked = false;
    }

    private void CouleurDuJoueurBordeauxChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleurDuJoueurBordeaux.IsChecked)
        {
            CouleurDuJoueurBeige.IsChecked = false;
            CouleursAleatoiresJoueurContreRobot.IsChecked = false;
        }
    }

    private void CouleurDuJoueurBeigeChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleurDuJoueurBeige.IsChecked)
        {
            CouleurDuJoueurBordeaux.IsChecked = false;
            CouleursAleatoiresJoueurContreRobot.IsChecked = false;
        }
    }

    private void CouleursAleatoiresJoueurContreRobotChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (CouleursAleatoiresJoueurContreRobot.IsChecked)
        {
            CouleurDuJoueurBordeaux.IsChecked = false;
            CouleurDuJoueurBeige.IsChecked = false;
        }
    }

    private void JoueurCommenceLaPartieChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (JoueurCommenceLaPartie.IsChecked)
            RobotCommenceLaPartie.IsChecked = false;
    }

    private void RobotCommenceLaPartieChoisi(object sender, CheckedChangedEventArgs e)
    {
        if (RobotCommenceLaPartie.IsChecked)
            JoueurCommenceLaPartie.IsChecked = false;
    }



    private void ConfirmerPseudonymeChoisiPremierJoueur(object sender, CheckedChangedEventArgs e)
    {
        BordureConfirmationPseudonymePremierJoueur.IsVisible = false;
    }

    private void AnnulerPseudonymeChoisiPremierJoueur(object sender, CheckedChangedEventArgs e)
    {
        BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
        BordureConfirmationPseudonymePremierJoueur.IsVisible = false;
    }

    private void ConfirmerPseudonymeChoisiSecondJoueur(object sender, CheckedChangedEventArgs e)
    {
        BordureConfirmationPseudonymeSecondJoueur.IsVisible = false;
    }

    private void AnnulerPseudonymeChoisiSecondJoueur(object sender, CheckedChangedEventArgs e)
    {
        BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
        BordureConfirmationPseudonymeSecondJoueur.IsVisible = false;
    }

    private void ConfirmerPseudonymeChoisiJoueur(object sender, CheckedChangedEventArgs e)
    {
        BordureConfirmationPseudonymeJoueur.IsVisible = false;
    }

    private void AnnulerPseudonymeChoisiJoueur(object sender, CheckedChangedEventArgs e)
    {
        BordureDuChoixDuPseudonymeDuJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
        BordureConfirmationPseudonymeJoueur.IsVisible = false;
    }





    private static (bool, bool) VerificationDesInformationsFourniesParLesJoueursHumains(string?[] pseudonymesDesJoueurs, int[] pseudonymesChoisisAutorises, int[] pseudonymesChoisisInexistants, string?[] couleursDesJoueurs, bool couleursDesJoueursAleatoires, bool[] couleursChoisiesVerification, int joueurQuiCommenceLaPartie, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes, GestionnaireDeJoueur gestionnaireDeJoueur)
    {
        bool pseudonymesChoisisDifferents = gestionnaireDeJoueur.PseudonymesChoisisVerificationDeuxJoueursHumains(pseudonymesDesJoueurs, listeJoueurExistant, interdictionDesPseudonymes, pseudonymesChoisisAutorises, pseudonymesChoisisInexistants);
        gestionnaireDeJoueur.CouleursChoisiesVerificationDeuxJoueursHumains(couleursDesJoueurs, couleursDesJoueursAleatoires, couleursChoisiesVerification);
        bool joueurQuiCommenceLaPartieChoisi = gestionnaireDeJoueur.JoueurQuiCommenceLaPartieVerification(joueurQuiCommenceLaPartie);

        return (pseudonymesChoisisDifferents, joueurQuiCommenceLaPartieChoisi);
    }

    private static (bool, int, int) VerificationDesInformationsFourniesParLeJoueurHumain(string? pseudonymeDuJoueurHumain, string?[] couleurDuJoueurHumain, bool couleursDesJoueursAleatoires, bool[] couleursChoisiesVerification, int joueurQuiCommenceLaPartie, List<Joueur> listeJoueurExistant, string[] interdictionDesPseudonymes, GestionnaireDeJoueur gestionnaireDeJoueur)
    {
        (int pseudonymeChoisiAutorise, int pseudonymeChoisiInexistant) = gestionnaireDeJoueur.PseudonymesChoisisVerificationUnJoueurHumain(pseudonymeDuJoueurHumain, listeJoueurExistant, interdictionDesPseudonymes);
        gestionnaireDeJoueur.CouleursChoisiesVerificationUnJoueurHumain(couleurDuJoueurHumain, couleursDesJoueursAleatoires, couleursChoisiesVerification);
        bool joueurQuiCommenceLaPartieChoisi = gestionnaireDeJoueur.JoueurQuiCommenceLaPartieVerification(joueurQuiCommenceLaPartie);

        return (joueurQuiCommenceLaPartieChoisi, pseudonymeChoisiAutorise, pseudonymeChoisiInexistant);
    }

    private (int[], bool, int[], bool[], bool, string?[], string?[], bool, int) RecuperationDesInformationsDesJoueursHumains()
    {
        string?[] pseudonymesDesJoueurs = [PseudonymeDuPremierJoueur.Text, PseudonymeDuSecondJoueur.Text];

        string?[] couleursDesJoueurs = new string[2];
        if (CouleurDuPremierJoueurBordeaux.IsChecked)
            couleursDesJoueurs[0] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[0];
        else if (CouleurDuPremierJoueurBeige.IsChecked)
            couleursDesJoueurs[0] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[1];

        if (CouleurDuSecondJoueurBordeaux.IsChecked)
            couleursDesJoueurs[1] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[0];
        else if (CouleurDuSecondJoueurBeige.IsChecked)
            couleursDesJoueurs[1] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[1];

        bool couleursDesJoueursAleatoires = false;
        if (CouleursAleatoiresJoueurContreJoueur.IsChecked)
            couleursDesJoueursAleatoires = true;

        int joueurQuiCommenceLaPartie;
        if (JoueurPremierCommenceLaPartie.IsChecked)
            joueurQuiCommenceLaPartie = 1;
        else if (JoueurSecondCommenceLaPartie.IsChecked)
            joueurQuiCommenceLaPartie = 2;
        else
            joueurQuiCommenceLaPartie = 0;

        int[] pseudonymesChoisisAutorises = new int[2];
        int[] pseudonymesChoisisInexistants = new int[2];
        bool[] couleursChoisiesVerification = new bool[3];
        (bool pseudonymesChoisisDifferents, bool joueurQuiCommenceLaPartieChoisi) = VerificationDesInformationsFourniesParLesJoueursHumains(pseudonymesDesJoueurs, pseudonymesChoisisAutorises, pseudonymesChoisisInexistants, couleursDesJoueurs, couleursDesJoueursAleatoires, couleursChoisiesVerification, joueurQuiCommenceLaPartie, _gestionnaireDeDonnee.Joueurs, _gestionnaireDeDonnee.PseudonymeInterdit, _gestionnaireDeJoueur);

        return (pseudonymesChoisisAutorises, pseudonymesChoisisDifferents, pseudonymesChoisisInexistants, couleursChoisiesVerification, joueurQuiCommenceLaPartieChoisi, pseudonymesDesJoueurs, couleursDesJoueurs, couleursDesJoueursAleatoires, joueurQuiCommenceLaPartie);
    }

    private (int, int, bool[], bool, string?, string?[], bool, int) RecuperationDesInformationsDuJoueurHumain()
    {
        string? pseudonymeDuJoueurHumain = PseudonymeDuJoueur.Text;

        string?[] couleurDuJoueurHumain = new string[2];
        if (CouleurDuJoueurBordeaux.IsChecked)
            couleurDuJoueurHumain[0] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[0];
        else if (CouleurDuJoueurBeige.IsChecked)
            couleurDuJoueurHumain[0] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[1];

        bool couleursDesJoueursAleatoires = false;
        if (CouleursAleatoiresJoueurContreRobot.IsChecked)
            couleursDesJoueursAleatoires = true;

        int joueurQuiCommenceLaPartie;
        if (JoueurCommenceLaPartie.IsChecked)
            joueurQuiCommenceLaPartie = 1;
        else if (RobotCommenceLaPartie.IsChecked)
            joueurQuiCommenceLaPartie = 2;
        else
            joueurQuiCommenceLaPartie = 0;


        bool[] couleurChoisieVerification = new bool[2];
        (bool joueurQuiCommenceLaPartieChoisi, int pseudonymeChoisiAutorise, int pseudonymeChoisiInexistant) = VerificationDesInformationsFourniesParLeJoueurHumain(pseudonymeDuJoueurHumain, couleurDuJoueurHumain, couleursDesJoueursAleatoires, couleurChoisieVerification, joueurQuiCommenceLaPartie, _gestionnaireDeDonnee.Joueurs, _gestionnaireDeDonnee.PseudonymeInterdit, _gestionnaireDeJoueur);

        return (pseudonymeChoisiAutorise, pseudonymeChoisiInexistant, couleurChoisieVerification, joueurQuiCommenceLaPartieChoisi, pseudonymeDuJoueurHumain, couleurDuJoueurHumain, couleursDesJoueursAleatoires, joueurQuiCommenceLaPartie);
    }



    private string[] ChoixAleatoireDesCouleursDesJoueurs()
    {
        string[] couleursDesJoueurs = new string[2];
        DateTime heure = DateTime.Now;
        int milliemeDeSeconde = heure.Millisecond;
        if (milliemeDeSeconde < 500)
        {
            couleursDesJoueurs[0] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[0];
            couleursDesJoueurs[1] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[1];
        }
        else
        {
            couleursDesJoueurs[0] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[1];
            couleursDesJoueurs[1] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[0];
        }

        return couleursDesJoueurs;
    }



    private bool AfficherLesErreursDesInformationsEntreesParLesJoueursHumains(int[] pseudonymesChoisisAutorises, bool pseudonymesChoisisDifferents, int[] pseudonymesChoisisInexistants, bool[] couleursChoisiesVerification, bool joueurQuiCommenceLaPartieChoisi, string?[] pseudonymesDesJoueurs, string?[] couleursDesJoueurs, bool couleursDesJoueursAleatoires, int joueurQuiCommenceLaPartie)
    {
        if (pseudonymesChoisisAutorises[0] != -1)
            BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
        else
            BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current!.Resources["Noir2"];

        if (pseudonymesChoisisAutorises[1] != -1)
            BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
        else
            BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current.Resources["Noir2"];

        if (pseudonymesChoisisAutorises[0] == -1
            && pseudonymesChoisisAutorises[1] == -1)
            if (!pseudonymesChoisisDifferents)
            {
                BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
                BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
                PseudonymesNonDifferentsPremierJoueurEtSecondJoueur.IsVisible = true;
            }
            else
            {
                BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current.Resources["Noir2"];
                BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current.Resources["Noir2"];
            }

        bool confirmerJoueur1 = false;
        if (AnnulerPseudonymePremierJoueur.IsChecked)
        {
            BordureDuChoixDuPseudonymeDuPremierJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
            if (!BordureConfirmationPseudonymePremierJoueur.IsVisible)
            {
                MessagePseudonymeIncorrectPremierJoueur.IsVisible = true;
                PseudonymeDejaUtilisePremierJoueur.IsVisible = true;
            }
        }
        else if (ConfirmerPseudonymePremierJoueur.IsChecked)
            confirmerJoueur1 = true;

        bool confirmerJoueur2 = false;
        if (AnnulerPseudonymeSecondJoueur.IsChecked)
        {
            BordureDuChoixDuPseudonymeDuSecondJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
            if (!BordureConfirmationPseudonymeSecondJoueur.IsVisible)
            {
                MessagePseudonymeIncorrectSecondJoueur.IsVisible = true;
                PseudonymeDejaUtiliseSecondJoueur.IsVisible = true;
            }
        }
        else if (ConfirmerPseudonymeSecondJoueur.IsChecked)
            confirmerJoueur2 = true;



        BordureDuChoixDeLaCouleurDuPremierJoueur.Stroke = (Color)Application.Current.Resources["Noir2"];
        BordureDuChoixDeLaCouleurDuSecondJoueur.Stroke = (Color)Application.Current.Resources["Noir2"];
        BordureDuChoixDesCouleursAleatoires.Stroke = (Color)Application.Current.Resources["Noir2"];
        if (!couleursChoisiesVerification[0])
        {
            if (!couleursChoisiesVerification[1])
            {
                BordureDuChoixDeLaCouleurDuPremierJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
                BordureDuChoixDesCouleursAleatoires.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
            }
            if (!couleursChoisiesVerification[2])
            {
                BordureDuChoixDeLaCouleurDuSecondJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
                BordureDuChoixDesCouleursAleatoires.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
            }
        }



        if (!joueurQuiCommenceLaPartieChoisi)
            BordureDuChoixDuJoueurQuiCommenceLaPartieJoueurContreJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
        else
            BordureDuChoixDuJoueurQuiCommenceLaPartieJoueurContreJoueur.Stroke = (Color)Application.Current.Resources["Noir2"];



        if (pseudonymesChoisisDifferents
        && (pseudonymesChoisisInexistants[0] == -1 || confirmerJoueur1)
        && (pseudonymesChoisisInexistants[1] == -1 || confirmerJoueur2)
        && (couleursChoisiesVerification[0] || couleursChoisiesVerification[1] && couleursChoisiesVerification[2])
        && joueurQuiCommenceLaPartieChoisi)
        {
            if (couleursChoisiesVerification[0])
                couleursDesJoueurs = ChoixAleatoireDesCouleursDesJoueurs();

            _gestionnaireDeJoueur.InitialiserJoueurs(pseudonymesDesJoueurs!, couleursDesJoueurs!, joueurQuiCommenceLaPartie);
            return true;
        }

        return false;
    }

    private bool AfficherLesErreursDesInformationsEntreesParLeJoueurHumain(int pseudonymeChoisiAutorise, int pseudonymeChoisiInexistant, bool[] couleurChoisieVerification, bool joueurQuiCommenceLaPartieChoisi, string? pseudonymeDuJoueurHumain, string?[] couleursDesJoueurs, bool couleursDesJoueursAleatoires, int joueurQuiCommenceLaPartie)
    {
        if (pseudonymeChoisiAutorise != -1)
            BordureDuChoixDuPseudonymeDuJoueur.Stroke = (Color)Application.Current!.Resources["BordeauxFonce"];
        else
            BordureDuChoixDuPseudonymeDuJoueur.Stroke = (Color)Application.Current!.Resources["Noir2"];

        bool confirmerJoueur = false;
        if (AnnulerPseudonymeJoueur.IsChecked)
        {
            BordureDuChoixDuPseudonymeDuJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
            if (!BordureConfirmationPseudonymeJoueur.IsVisible)
            {
                MessagePseudonymeIncorrectJoueur.IsVisible = true;
                PseudonymeDejaUtiliseJoueur.IsVisible = true;
            }
        }
        else if (ConfirmerPseudonymeJoueur.IsChecked)
            confirmerJoueur = true;



        BordureDuChoixDeLaCouleurDuJoueur.Stroke = (Color)Application.Current.Resources["Noir2"];
        if (!couleurChoisieVerification[1])
            BordureDuChoixDeLaCouleurDuJoueur.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];



        if (!joueurQuiCommenceLaPartieChoisi)
            BordureDuChoixDuJoueurQuiCommenceLaPartieJoueurContreRobot.Stroke = (Color)Application.Current.Resources["BordeauxFonce"];
        else
            BordureDuChoixDuJoueurQuiCommenceLaPartieJoueurContreRobot.Stroke = (Color)Application.Current.Resources["Noir2"];



        if (pseudonymeChoisiAutorise == -1
        && (pseudonymeChoisiInexistant == -1 || confirmerJoueur)
        && (couleurChoisieVerification[0] || couleurChoisieVerification[1])
        && joueurQuiCommenceLaPartieChoisi)
        {
            if (couleurChoisieVerification[0])
                couleursDesJoueurs = ChoixAleatoireDesCouleursDesJoueurs();
            else
                if (couleursDesJoueurs[0] == _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[0])
                    couleursDesJoueurs[1] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[1];
                else
                    couleursDesJoueurs[1] = _gestionnaireDeDonnee.TableauDesCouleursSelectionnablesParLesJoueurs[0];

                _gestionnaireDeJoueur.InitialiserJoueurs(pseudonymeDuJoueurHumain!, couleursDesJoueurs!, joueurQuiCommenceLaPartie);
            return true;
        }

        return false;
    }

    private async void CommencerLaPartie(object sender, EventArgs e)
    {
        bool InformationsDesJoueursToutesJustes;
        if (VueJoueurContreJoueur.IsVisible)
        {
            (int[] pseudonymesChoisisAutorises, bool pseudonymesChoisisDifferents, int[] pseudonymesChoisisInexistants, bool[] couleursChoisiesVerification, bool joueurQuiCommenceLaPartieChoisi, string?[] pseudonymesDesJoueurs, string?[] couleursDesJoueurs, bool couleursDesJoueursAleatoires, int joueurQuiCommenceLaPartie) = RecuperationDesInformationsDesJoueursHumains();
            InformationsDesJoueursToutesJustes = AfficherLesErreursDesInformationsEntreesParLesJoueursHumains(pseudonymesChoisisAutorises, pseudonymesChoisisDifferents, pseudonymesChoisisInexistants, couleursChoisiesVerification, joueurQuiCommenceLaPartieChoisi, pseudonymesDesJoueurs, couleursDesJoueurs, couleursDesJoueursAleatoires, joueurQuiCommenceLaPartie);
        }
        else
        {
            (int pseudonymeChoisiAutorise, int pseudonymeChoisiInexistant, bool[] couleurChoisieVerification, bool joueurQuiCommenceLaPartieChoisi, string? pseudonymeDuJoueurHumain, string?[] couleurDuJoueurHumain, bool couleursDesJoueursAleatoires, int joueurQuiCommenceLaPartie) = RecuperationDesInformationsDuJoueurHumain();
            InformationsDesJoueursToutesJustes = AfficherLesErreursDesInformationsEntreesParLeJoueurHumain(pseudonymeChoisiAutorise, pseudonymeChoisiInexistant, couleurChoisieVerification, joueurQuiCommenceLaPartieChoisi, pseudonymeDuJoueurHumain, couleurDuJoueurHumain, couleursDesJoueursAleatoires, joueurQuiCommenceLaPartie);
        }
        

        if (InformationsDesJoueursToutesJustes)
            await Navigation.PushAsync(new Jeu(_gestionnaireDeJoueur, ref _gestionnaireDeDonnee));
    }
}