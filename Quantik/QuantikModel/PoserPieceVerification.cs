namespace QuantikModel
{
    public class PoserPieceVerification
    {
        public delegate void CaseEstInaccessible(string message);
        public event CaseEstInaccessible? CaseInaccessible;

        public bool LigneAccessibleVerification(Plateau plateau, Piece piece, int index)
        {
            Piece? piecePoseeActuellementVerifiee;
            ConvertisseurCoordonneeTableau convertisseur = new();
            int y = convertisseur.ConvertisseurInverseY(index);

            for (Coordonnee coordonnee = new(0, y); coordonnee.X < 4; coordonnee.X++)
            {
                piecePoseeActuellementVerifiee = plateau.RetournerPiece(convertisseur.Convertisseur(coordonnee));
                if (piecePoseeActuellementVerifiee != null && piece.Forme == piecePoseeActuellementVerifiee.Forme && piece.Couleur != piecePoseeActuellementVerifiee.Couleur)
                    return false;
            }
            return true;
        }

        public bool ColonneAccessibleVerification(Plateau plateau, Piece piece, int index)
        {
            Piece? piecePoseeActuellementVerifiee;
            ConvertisseurCoordonneeTableau convertisseur = new();
            int x = convertisseur.ConvertisseurInverseX(index);

            for (Coordonnee coordonnee = new (x, 0); coordonnee.Y < 4; coordonnee.Y++)
            {
                piecePoseeActuellementVerifiee = plateau.RetournerPiece(convertisseur.Convertisseur(coordonnee));
                if (piecePoseeActuellementVerifiee != null && piecePoseeActuellementVerifiee.Forme == piece.Forme && piece.Couleur != piecePoseeActuellementVerifiee.Couleur)
                    return false;
            }
            return true;
        }

        public bool RegionAccessibleVerification(Plateau plateau, Piece piece, int index)
        {
            Piece? piecePoseeActuellementVerifiee;
            ConvertisseurCoordonneeTableau convertisseur = new();

            Coordonnee coordonnee = convertisseur.ConvertisseurInverse(index);

            int maxX, maxY;
            if (coordonnee.X < 2)
            {
                coordonnee.X = 0;
                maxX = 2;
            }
            else
            {
                coordonnee.X = 2;
                maxX = 4;
            }

            if (coordonnee.Y < 2)
                maxY = 2;
            else
                maxY = 4;

            for (; coordonnee.X < maxX; coordonnee.X++)
            {
                coordonnee.Y = maxY-2;
                for (; coordonnee.Y < maxY; coordonnee.Y++)
                {
                    piecePoseeActuellementVerifiee = plateau.RetournerPiece(convertisseur.Convertisseur(coordonnee));
                    if (piecePoseeActuellementVerifiee != null && piecePoseeActuellementVerifiee.Forme == piece.Forme && piece.Couleur != piecePoseeActuellementVerifiee.Couleur)
                        return false;
                }
            }
            return true;
        }

        public bool CaseAccessibleVerification(Plateau plateau, Piece piece, int index)
        {
            if (plateau.RetournerPiece(index) != null)
                return false;
            return true;

        }

        public bool PoserUnePieceVerification(Plateau plateau, Piece piece, int index)
        {
            if (CaseAccessibleVerification(plateau, piece, index))
                if (LigneAccessibleVerification(plateau, piece, index))
                    if (ColonneAccessibleVerification(plateau, piece, index))
                        if (RegionAccessibleVerification(plateau, piece, index))
                            return true;
                        else
                            CaseInaccessible?.Invoke("Vous ne pouvez pas poser cette pièce dans cette région.");
                    else
                        CaseInaccessible?.Invoke("Vous ne pouvez pas poser cette pièce dans cette colonne.");
                else
                    CaseInaccessible?.Invoke("Vous ne pouvez pas poser cette pièce dans cette ligne.");
            else
                CaseInaccessible?.Invoke("Une pièce ne peut pas être posée sur une autre pièce.");


            return false;
        }



        public bool PoserUnePieceEstPossible(Plateau plateau, JoueurEnPartie joueurCourant)
        {
            string[] formeDesPieces = ["cube", "cone", "cylindre", "sphere"];

            Piece[] piecesDuJoueur = new Piece[4];
            for (int indexDesPieces = 0; indexDesPieces < 4; indexDesPieces++)
                piecesDuJoueur[indexDesPieces] = new Piece(formeDesPieces[indexDesPieces], joueurCourant.Couleur);

            for (int indexDeLInventaire = 0; indexDeLInventaire < 4; indexDeLInventaire++)
                if (joueurCourant.Inventaire[indexDeLInventaire] > 0)
                    for (int indexDuPlateau = 0; indexDuPlateau < 16; indexDuPlateau++)
                        if (PoserUnePieceVerification(plateau, piecesDuJoueur[indexDeLInventaire], indexDuPlateau))
                            return true;

            return false;
        }
    }
}
