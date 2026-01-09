using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class DocumentAvecClient
    {
        public int IdDocument { get; set; }
        public string NomFichier { get; set; }
        public string CheminFichier { get; set; }
        public string TypeDocument { get; set; }
        public DateTime DateAjout { get; set; }
        public string NomClient { get; set; }
        public string PrenomClient { get; set; }
        public string TitreDossier { get; set; }
    }
}
