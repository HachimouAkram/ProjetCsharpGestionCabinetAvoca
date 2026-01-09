using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class Document
    {
        public int IdDocument { get; set; }
        public string NomFichier { get; set; }
        public string TypeDocument { get; set; }
        public string CheminFichier { get; set; }
        public DateTime DateAjout { get; set; }

        public int IdDossier { get; set; }
        public Dossier Dossier { get; set; }

        public Document(int idDocument, string nomFichier, string typeDocument, string cheminFichier, DateTime dateAjout, int idDossier, Dossier dossier)
        {
            IdDocument = idDocument;
            NomFichier = nomFichier;
            TypeDocument = typeDocument;
            CheminFichier = cheminFichier;
            DateAjout = dateAjout;
            IdDossier = idDossier;
            Dossier = dossier;
        }

        public Document(string nomFichier, string typeDocument, string cheminFichier, DateTime dateAjout, int idDossier, Dossier dossier)
        {
            NomFichier = nomFichier;
            TypeDocument = typeDocument;
            CheminFichier = cheminFichier;
            DateAjout = dateAjout;
            IdDossier = idDossier;
            Dossier = dossier;
        }

        public Document()
        {
        }
    }
}
