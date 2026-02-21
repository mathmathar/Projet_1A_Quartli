using System.Runtime.Serialization;

namespace QuantikModel
{
    [DataContract]
    public class Joueur : IEqualityComparer<Joueur>
    {
        [DataMember]
        public string Pseudonyme { get; init; }

        [DataMember]
        public int NbParties { get; set; }

        public Joueur(string pseudonyme, int nbPartie)
        {
            Pseudonyme = pseudonyme;
            NbParties = nbPartie;
        }

        public bool Equals(Joueur autre)
        {
            if (this.Pseudonyme == autre.Pseudonyme)
                return true;
            return false;
        }

        public bool Equals(Joueur? x, Joueur? y)
        {
            if (x == null || y == null)
                return false;
            return x.Pseudonyme == y.Pseudonyme;
        }

        public int GetHashCode(Joueur obj)
        {
            return obj.Pseudonyme.GetHashCode();
        }
    }
}
