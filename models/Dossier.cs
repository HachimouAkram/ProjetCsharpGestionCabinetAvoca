using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class Dossier
    {
        public int IdDossier { get; set; }
        public string Titre { get; set; }
        public string TypeAffaire { get; set; }
        public string Statut { get; set; }
        public DateTime DateCreation { get; set; }

        public int IdClient { get; set; }
        public Client Client { get; set; }

        public ICollection<Document> Documents { get; set; }
        public ICollection<Audience> Audiences { get; set; }

        public Dossier(int idDossier, string titre, string typeAffaire, string statut, DateTime dateCreation, int idClient, Client client, ICollection<Document> documents, ICollection<Audience> audiences)
        {
            IdDossier = idDossier;
            Titre = titre;
            TypeAffaire = typeAffaire;
            Statut = statut;
            DateCreation = dateCreation;
            IdClient = idClient;
            Client = client;
            Documents = documents;
            Audiences = audiences;
        }

        public Dossier(string titre, string typeAffaire, string statut, DateTime dateCreation, int idClient, Client client, ICollection<Document> documents, ICollection<Audience> audiences)
        {
            Titre = titre;
            TypeAffaire = typeAffaire;
            Statut = statut;
            DateCreation = dateCreation;
            IdClient = idClient;
            Client = client;
            Documents = documents;
            Audiences = audiences;
        }

        public Dossier()
        {
        }

    }
}
