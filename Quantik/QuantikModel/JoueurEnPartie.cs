using QuantikModel.evenement;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace QuantikModel
{
    [DataContract]
    [KnownType(typeof(Humain))]
    [KnownType(typeof(Robot))]
    public abstract class JoueurEnPartie : INotifyPropertyChanged
    {
        public delegate void EventHandler<in TEventArgs>(object sender, TEventArgs e) where TEventArgs : EventArgs;

        public event EventHandler<InventaireVideEventArgs>? InventaireVide;

        protected virtual void OnPremierJoueurAJouerInvalide(string pseudo)
            => InventaireVide?.Invoke(this, new InventaireVideEventArgs(pseudo));

        public event EventHandler<ErreurPosePieceEventArgs>? ErreurPosePiece;

        protected virtual void OnErreurPosePiece(Coordonnee coordonnee)
            => ErreurPosePiece?.Invoke(this, new ErreurPosePieceEventArgs(coordonnee));

        public delegate int ChoixIndexPiece();
        public ChoixIndexPiece? ChoixPiece { get; set; }

        public delegate Coordonnee ObtenirCoordonneesPiece();
        public ObtenirCoordonneesPiece CoordonneesPiece { get; set; }



        public event PropertyChangedEventHandler? PropertyChanged;

        void ModificationDuNombreDePieceRestanteDUnJoueur(int nombreDePiece)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombreDePiece.ToString()));
        }


        [DataMember]
        private int[] inventaire = [2, 2, 2, 2];

        public int[] Inventaire
        {
            get => inventaire;
            private set => inventaire = value;
        }

        public int this[int index]
        {
            get => Inventaire[index];
            set
            {
                Inventaire[index] = value;
            }
        }

        public int[] InventaireModificationBinding
        {
            get => Inventaire;
            set
            {
                if (Inventaire == value)
                    return;

                for (int index = 0; index < 4; index++)
                    if (Inventaire[index] != value[index])
                    {
                        Inventaire[index] = value[index];
                        ModificationDuNombreDePieceRestanteDUnJoueur(value[index]);
                        return;
                    }
            }
        }

        [DataMember]
        public string Pseudonyme { get; set; }
        [DataMember]
        public string Couleur { get; set; }


        protected JoueurEnPartie(string pseudonyme, string couleur)
        {
            Pseudonyme = pseudonyme;
            Couleur = couleur;
        }

        public abstract Piece SelectionnerPiece(Plateau plateau);

        public bool PeutSelectionnerPiece(int indexPiece)
        {
            if (Inventaire[indexPiece] == 0) return false;
            return true;
        }

        protected bool piecePosable(Plateau plateau, Piece piece)
        {
            ConvertisseurCoordonneeTableau convertisseur = new();
            PoserPieceVerification conditionPosePiece = new();
            for (int x = 0; x < 4; x++)
                for (int y = 0; y < 4; y++)
                {
                    Coordonnee coordonnneeCasesVides = new(x, y);
                    if (conditionPosePiece.PoserUnePieceVerification(plateau, piece, convertisseur.Convertisseur(coordonnneeCasesVides)))
                        return true;
                }

            return false;
        }

        public bool InventaireEstVide()
        {
            for (int i = 0; i < Inventaire.Count(); i++)
            {
                if (Inventaire[i] != 0)
                    return false;
            }
            OnPremierJoueurAJouerInvalide(Pseudonyme);
            return true;
        }

        public abstract Coordonnee PoserPiece(Coordonnee coordonnee, Piece piece, Plateau plateau);

        public void DecrementerInventaire(int indexPiece)
        {
            inventaire[indexPiece] -= 1;
            ModificationDuNombreDePieceRestanteDUnJoueur(Inventaire[indexPiece]);
        }


        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Pseudonyme);
            hash.Add(Couleur);
            return hash.ToHashCode();
        }

        public override bool Equals(object? obj)
        {
            if (obj is JoueurEnPartie other)
            {
                return Pseudonyme == other.Pseudonyme
                    && Couleur == other.Couleur
                    && Inventaire != null
                    && other.Inventaire != null
                    && Inventaire.SequenceEqual(other.Inventaire);
            }
            return false;
        }
    }
}
