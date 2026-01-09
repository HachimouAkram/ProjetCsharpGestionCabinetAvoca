using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class Facture
    {
        public int IdFacture { get; set; }
        public DateTime DateFacture { get; set; }
        public decimal Montant { get; set; }
        public bool EstPayee { get; set; }

        public int IdDossier { get; set; }
        public Dossier Dossier { get; set; }

        public Facture(int idFacture, DateTime dateFacture, decimal montant, bool estPayee, int idDossier, Dossier dossier)
        {
            IdFacture = idFacture;
            DateFacture = dateFacture;
            Montant = montant;
            EstPayee = estPayee;
            IdDossier = idDossier;
            Dossier = dossier;
        }

        public Facture(DateTime dateFacture, decimal montant, bool estPayee, int idDossier, Dossier dossier)
        {
            DateFacture = dateFacture;
            Montant = montant;
            EstPayee = estPayee;
            IdDossier = idDossier;
            Dossier = dossier;
        }

        public Facture()
        {
        }
    }
}
