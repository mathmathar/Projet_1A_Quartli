using System.Runtime.Serialization;

namespace QuantikModel
{
    [DataContract]
    public class Piece
    {
        [DataMember]
        public string Forme { get; private set; }
        
        [DataMember]
        public string Couleur { get; private set;  }

        public Piece (string forme, string couleur)
        {
            Forme = forme;
            Couleur = couleur;
        }
        public override string ToString()
        {
            return $"{Forme} ({Couleur})";
        }
    }
}
