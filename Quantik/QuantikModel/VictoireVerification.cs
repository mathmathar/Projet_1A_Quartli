namespace QuantikModel
{
    public class VictoireVerification
    {

        public bool LigneVictoireVerification(Plateau plateau, int index)
        {
            List<Piece> ligne = new List<Piece>();
            Piece? pieceActuellementVerifiee;
            ConvertisseurCoordonneeTableau convertisseur = new();
            int y = convertisseur.ConvertisseurInverseY(index);
            for (int x = 0; x < 4; x++)
            {
                Coordonnee coordonnee = new Coordonnee(x, y);
                pieceActuellementVerifiee = plateau.RetournerPiece(convertisseur.Convertisseur(coordonnee));
                if (pieceActuellementVerifiee == null)
                {
                    return false;
                }
                else
                    ligne.Add(pieceActuellementVerifiee);
            }
            if (ligne[0].Forme == ligne[1].Forme
                || ligne[0].Forme == ligne[2].Forme
                || ligne[0].Forme == ligne[3].Forme
                || ligne[1].Forme == ligne[2].Forme
                || ligne[1].Forme == ligne[3].Forme
                || ligne[2].Forme == ligne[3].Forme)
                return false;
            return true;
        }

        public bool ColonneVictoireVerification(Plateau plateau, int index)
        {
            List<Piece> colonne = new List<Piece>();
            Piece? pieceActuellementVerifiee;
            ConvertisseurCoordonneeTableau convertisseur = new();
            int x = convertisseur.ConvertisseurInverseX(index);
            for (int y = 0; y < 4; y++)
            {
                Coordonnee coordonnee = new Coordonnee(x, y);
                pieceActuellementVerifiee = plateau.RetournerPiece(convertisseur.Convertisseur(coordonnee));
                if (pieceActuellementVerifiee == null)
                    return false;
                else
                    colonne.Add(pieceActuellementVerifiee);
            }
            if (colonne[0].Forme == colonne[1].Forme
                || colonne[0].Forme == colonne[2].Forme
                || colonne[0].Forme == colonne[3].Forme
                || colonne[1].Forme == colonne[2].Forme
                || colonne[1].Forme == colonne[3].Forme
                || colonne[2].Forme == colonne[3].Forme)
                return false;
            return true;
        }

        public bool RegionVictoireVerification(Plateau plateau, int index)
        {
            List<Piece> region = new();
            ConvertisseurCoordonneeTableau convertisseur = new();
            Coordonnee coordonnee = convertisseur.ConvertisseurInverse(index);

            int startX;
            int startY;

            if (coordonnee.X < 2)
                startX = 0;
            else
                startX = 2;

            if (coordonnee.Y < 2)
                startY = 0;
            else
                startY = 2;

            for (int x = startX; x < startX + 2; x++)
            {
                for (int y = startY; y < startY + 2; y++)
                {
                    Piece? pieceActuellementVerifiee = plateau.RetournerPiece(convertisseur.Convertisseur(new Coordonnee(x, y)));
                    if (pieceActuellementVerifiee == null)
                        return false;

                    region.Add(pieceActuellementVerifiee);
                }
            }
            if (region.Count != 4)
                return false;

            string piece1 = region[0].Forme;
            string piece2 = region[1].Forme;
            string piece3 = region[2].Forme;
            string piece4 = region[3].Forme;

            if (piece1 != piece2 && piece1 != piece3 && piece1 != piece4 && piece2 != piece3 && piece2 != piece4 && piece3 != piece4)
                return true;
            return false;
        }

        public bool VictoireDUnJoueur(Plateau plateau, int index)
        {
            if (LigneVictoireVerification(plateau, index)
                || ColonneVictoireVerification(plateau, index)
                || RegionVictoireVerification(plateau, index))
                return true;
            return false;
        }
    }
}
