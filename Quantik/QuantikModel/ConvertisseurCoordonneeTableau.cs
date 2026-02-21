namespace QuantikModel
{
    public class ConvertisseurCoordonneeTableau
    {
        public int Convertisseur(Coordonnee coordonnee)
            => coordonnee.X + 4 * coordonnee.Y;

        public int ConvertisseurInverseX(int index)
            => index % 4;

        public int ConvertisseurInverseY(int index)
            => index / 4;

        public Coordonnee ConvertisseurInverse(int index)
            => new (index % 4, index / 4);
    }
}
