using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class Audience
    {
        public int IdAudience { get; set; }
        public DateTime DateAudience { get; set; }
        public string Lieu { get; set; }
        public string Objectif { get; set; }

        public int IdDossier { get; set; }
        public Dossier Dossier { get; set; }

        public Audience(int idAudience, DateTime dateAudience, string lieu, string objectif, int idDossier, Dossier dossier)
        {
            IdAudience = idAudience;
            DateAudience = dateAudience;
            Lieu = lieu;
            Objectif = objectif;
            IdDossier = idDossier;
            Dossier = dossier;
        }

        public Audience(DateTime dateAudience, string lieu, string objectif, int idDossier, Dossier dossier)
        {
            DateAudience = dateAudience;
            Lieu = lieu;
            Objectif = objectif;
            IdDossier = idDossier;
            Dossier = dossier;
        }

        public Audience()
        {
        }
    }
}
