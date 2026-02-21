using System.Runtime.Serialization;
using System.Security.Cryptography;

namespace QuantikModel
{
    [DataContract]
    public class Robot : JoueurEnPartie
    {


        public Robot(string couleur) : base("Robot", couleur) { }

        private static int GetSecureRandomInt(int maxValue)
        {
             RandomNumberGenerator randomGenerator = RandomNumberGenerator.Create();

            if (maxValue <= 0)
                throw new ArgumentException("MaxValue must be positive", nameof(maxValue));

            byte[] randomBytes = new byte[4];
            randomGenerator.GetBytes(randomBytes);
            uint randomUint = BitConverter.ToUInt32(randomBytes, 0);
            return (int)(randomUint % (uint)maxValue);
        }


        public override Piece SelectionnerPiece(Plateau plateau)
        {
            string[] InventaireNom = ["cube", "cone", "cylindre", "sphere"];

            List<int> piecesDisponibles = new List<int>();
            for (int i = 0; i < 4; i++)
            {
                if (PeutSelectionnerPiece(i))
                {
                    Piece pieceAPoser = new Piece(InventaireNom[i], Couleur);
                    if (piecePosable(plateau, pieceAPoser))
                        piecesDisponibles.Add(i);
                }
            }

            int indexAleatoire = GetSecureRandomInt(piecesDisponibles.Count);
            int pieceIndex = piecesDisponibles[indexAleatoire];

            Piece piece = new(InventaireNom[pieceIndex], Couleur);
            return piece;
        }

        public override Coordonnee PoserPiece(Coordonnee coordonnee, Piece piece, Plateau plateau)
        {
            PoserPieceVerification conditionPoserPiece = new();
            ConvertisseurCoordonneeTableau convertisseur = new();

            List<Coordonnee> coordonneesDisponibles = new List<Coordonnee>();

            for (int x = 0; x < 4; x++)
                for (int y = 0; y < 4; y++)
                {
                    Coordonnee coordonnneeCasesVides = new(x, y);
                    if (conditionPoserPiece.PoserUnePieceVerification(plateau, piece, convertisseur.Convertisseur(coordonnneeCasesVides)))
                        coordonneesDisponibles.Add(coordonnneeCasesVides);
                }

            int indexAleatoire = GetSecureRandomInt(coordonneesDisponibles.Count);
            if (piece.Forme == "cube")
                DecrementerInventaire(0);
            else if (piece.Forme == "cone")
                DecrementerInventaire(1);
            else if (piece.Forme == "cylindre")
                DecrementerInventaire(2);
            else
                DecrementerInventaire(3);

            return coordonneesDisponibles[indexAleatoire];
        }
    }
}