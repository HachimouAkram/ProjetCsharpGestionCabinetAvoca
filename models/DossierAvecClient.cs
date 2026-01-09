using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class DossierAvecClient
    {
        public int IdDossier { get; set; }
        public string NomClient { get; set; }
        public string PrenomClient { get; set; }
        public string Titre { get; set; }
        public string Statut { get; set; }
        public string TypeAffaire { get; set; }
        public DateTime DateCreation { get; set; }
    }
}
