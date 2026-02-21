using QuantikModel.evenement;

namespace QuantikModel
{
    public class Partie
    {
        public delegate void EventHandler<in TEventArgs>(object sender, TEventArgs e) where TEventArgs : EventArgs;

        public delegate void PseudoJoueurGagnant(object sender, FinDeLaPartieEventArgs e);
        public event PseudoJoueurGagnant? PseudoDuJoueurGagnant;

        public int Duree { get; private set; }
        public Date Date { get; private set; }
        public int NombreDeCoup { get; set; }
        public GestionnaireDeJoueur GestionnaireDeJoueur { get; private set; }
        public Plateau Plateau { get; private set; }




        public Partie(GestionnaireDeJoueur gestionnaireDeJoueur)
        {

            GestionnaireDeJoueur = gestionnaireDeJoueur;
            Plateau = new Plateau();
        }

        public Partie(GestionnaireDeJoueur gestionnaireDeJoueur, Plateau plateau)
        {

            GestionnaireDeJoueur = gestionnaireDeJoueur;
            Plateau = plateau;
        }



        public void FinDeLaPartie(string? pseudoJoueurGagnant)
        {
            PseudoDuJoueurGagnant?.Invoke(this, new FinDeLaPartieEventArgs(pseudoJoueurGagnant, NombreDeCoup));
        }
    }
}
