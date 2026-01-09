using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class AudienceAvecClient
    {
        public int IdAudience { get; set; }
        public DateTime DateAudience { get; set; }
        public string Lieu { get; set; }
        public string NomClient { get; set; }
        public string PrenomClient { get; set; }
        public string TitreDossier { get; set; }
        public string TypeAffaire { get; set; }
        public string Objectif {  get; set; }
    }
}
