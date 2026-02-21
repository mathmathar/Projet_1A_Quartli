using System.Runtime.Serialization;

namespace QuantikModel
{
    [DataContract]
    public class Humain : JoueurEnPartie
    {
        public Humain(string pseudo, string couleur) : base(pseudo, couleur) {}

        public override Piece SelectionnerPiece(Plateau plateau)
        {
            string[] InventaireNom = ["cube", "cone", "cylindre", "sphere"];
            int indexPiece = ChoixPiece!();
            Piece pieceAPoser;

            pieceAPoser = new Piece(InventaireNom[indexPiece], Couleur);

            return pieceAPoser;
        }

        public override Coordonnee PoserPiece(Coordonnee coordonnee, Piece piece, Plateau plateau)
        {
            Coordonnee coordonneePiece = coordonnee;
            PoserPieceVerification poserPieceVerification = new();
            ConvertisseurCoordonneeTableau convertisseur = new();

            while (!poserPieceVerification.PoserUnePieceVerification(plateau, piece, convertisseur.Convertisseur(coordonneePiece)))
            {
                OnErreurPosePiece(coordonnee);
                coordonneePiece = CoordonneesPiece();
            }
            if (piece.Forme == "cube")
                DecrementerInventaire(0);
            else if (piece.Forme == "cone")
                DecrementerInventaire(1);
            else if (piece.Forme == "cylindre")
                DecrementerInventaire(2);
            else
                DecrementerInventaire(3);
            return coordonneePiece;
        }
    }
}
