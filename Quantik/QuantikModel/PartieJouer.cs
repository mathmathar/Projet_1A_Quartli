using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuantikModel
{
    public struct PartieJouer
    {
        public string PseudoJoueur1 { get; private set; }
        public string PseudoJoueur2 { get; private set; }
        public int JoueurGagnant { get; private set; }
        public string CouleurJoueur1 { get; private set; }
        public string CouleurJoueur2 { get; private set; }
        public int NbCoupsJouer { get; private set; }

        public PartieJouer(string pseudoJoueur1, string pseudoJoueur2, int joueurGagnant, string couleurJoueur1, string couleurJoueur2, int nbCoupJouer)
        {
            PseudoJoueur1 = pseudoJoueur1;
            PseudoJoueur2 = pseudoJoueur2;
            JoueurGagnant = joueurGagnant;
            CouleurJoueur1 = couleurJoueur1;
            CouleurJoueur2 = couleurJoueur2;
            NbCoupsJouer = nbCoupJouer;
        }
    }

}
