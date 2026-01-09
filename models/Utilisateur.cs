using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabineAvocat.models
{
    internal class Utilisateur
    {
        public int IdUtilisateur { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }
        public Role Role { get; set; }

        public Utilisateur(int idUtilisateur, string nom, string email, string motDePasse, Role role)
        {
            IdUtilisateur = idUtilisateur;
            Nom = nom;
            Email = email;
            MotDePasse = motDePasse;
            Role = role;
        }

        public Utilisateur(string nom, string email, string motDePasse, Role role)
        {
            Nom = nom;
            Email = email;
            MotDePasse = motDePasse;
            Role = role;
        }

        public Utilisateur()
        {
        }
    }
}
