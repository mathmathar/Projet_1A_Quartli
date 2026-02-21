using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuantikModel;

namespace Persistance
{
    public interface IChargeur
    {
        public List<PartieJouee> ChargementHistoriquePartie();

        public List<Joueur> ChargementJoueur();

        public string[] ChargementPseudonymeInterdit();

        public ReadOnlyCollection<string> ChargementTableauDesCouleursSelectionnablesParLesJoueurs();
    }
}
