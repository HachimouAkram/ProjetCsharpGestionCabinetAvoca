using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class Client
    {
        public int IdClient { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }
        public string TypeClient { get; set; }

        public Client(int idClient, string nom, string prenom, string email, string telephone, string adresse, string typeClient)
        {
            IdClient = idClient;
            Nom = nom;
            Prenom = prenom;
            Email = email;
            Telephone = telephone;
            Adresse = adresse;
            TypeClient = typeClient;
        }

        public Client()
        {
        }

        public Client(string nom, string prenom, string email, string telephone, string adresse, string typeClient)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
            Telephone = telephone;
            Adresse = adresse;
            TypeClient = typeClient;
        }
    }
}
