using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class FactureAvecDossierClient
    {
        public int IdFacture { get; set; }
        public string NomClient { get; set; }
        public string PrenomClient { get; set; }
        public string TitreDossier { get; set; }
        public string TypeAffaire { get; set; }
        public string Statut { get; set; }
        public decimal Montant { get; set; }
        public bool EstPayee { get; set; }
    }
}
