using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace QuantikModel
{
    public  class JoueurEnInitialisation : INotifyPropertyChanged
    {
        public delegate void ModificationDuPseudonymeDuJoueur(string? pseudonyme);
        public event ModificationDuPseudonymeDuJoueur? ModificationDuPseudonyme;

        public delegate void ModificationDeLaCouleurDuJoueur(string couleurChoisie);//bool
        public event ModificationDeLaCouleurDuJoueur? ModificationDeLaCouleur;


        public event PropertyChangedEventHandler? PropertyChanged;

        private void ProprieteAEteModifie([CallerMemberName] string attribut = null!)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(attribut));


        private string? _pseudonyme;

        private bool _couleurBordeaux;
        private bool _couleurBeige;



        public string? Pseudonyme
        {
            get => _pseudonyme;
            set
            {
                if (_pseudonyme == value)
                    return;

                _pseudonyme = value;
                ProprieteAEteModifie();
                ModificationDuPseudonyme?.Invoke(_pseudonyme);
            }
        }

        public bool CouleurBordeaux
        {
            get => _couleurBordeaux;
            set
            {
                if (_couleurBordeaux == value)
                    return;

                _couleurBordeaux = value;
                ProprieteAEteModifie();

                if (_couleurBordeaux)
                    ModificationDeLaCouleur?.Invoke("Bordeaux");
                else
                    ModificationDeLaCouleur?.Invoke("");
            }
        }

        public bool CouleurBeige
        {
            get => _couleurBeige;
            set
            {
                if (_couleurBeige == value)
                    return;

                _couleurBeige = value;
                ProprieteAEteModifie();

                if (_couleurBeige)
                    ModificationDeLaCouleur?.Invoke("Beige");
                else
                    ModificationDeLaCouleur?.Invoke("");
            }
        }
    }
}
