using System.Runtime.Serialization;

namespace QuantikModel
{
    [DataContract]
    public struct PartieJouee
    {
        [DataMember]
        public JoueurEnPartie Joueur1 { get; private set; }

        [DataMember]
        public JoueurEnPartie Joueur2 { get; private set; }

        [DataMember]
        public JoueurEnPartie JoueurCourant { get; private set; }

        [DataMember]
        public JoueurEnPartie? JoueurGagnant { get; private set; }

        [DataMember]
        public int NbCoupsJoues { get; private set; }

        [DataMember]
        public bool PartieFinie { get; private set; }

        [DataMember]
        public Plateau Plateau { get; set; }


        public PartieJouee(JoueurEnPartie joueur1, JoueurEnPartie joueur2, JoueurEnPartie joueurCourant, JoueurEnPartie? joueurGagnant, Plateau plateau, int nbCoupsJoues)
        {
            Joueur1 = joueur1;
            Joueur2 = joueur2;
            JoueurCourant = joueurCourant;
            JoueurGagnant = joueurGagnant;
            Plateau = plateau;
            NbCoupsJoues = nbCoupsJoues;

            if (JoueurGagnant == null)
                PartieFinie = false;
            else
                PartieFinie = true;
        }

        public bool Equals(PartieJouee other)
        {
            if (this.Joueur1 == other.Joueur1
                && this.Joueur2 == other.Joueur2
                && this.JoueurCourant == other.JoueurCourant
                && this.NbCoupsJoues == other.NbCoupsJoues
                && this.PartieFinie == other.PartieFinie
                && this.Plateau == other.Plateau)
                    return true;
            return false;
        }

    }
}
