using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using CabineAvocat.models;
using GestionBanc;
using GestionBanc.Helpers;



namespace CabineAvocat.dao
{
    internal class UtilisateurDAO
    {
        public static bool AjouterUtilisateur(string nom, string email, Role role)
        {
            string motDePasseDefaut = "passer123";
            string motDePasseCrypte = SecurityHelper.HashPassword(motDePasseDefaut);

            string query = "INSERT INTO Utilisateur (Nom, Email, MotDePasse, Role) VALUES (@Nom, @Email, @MotDePasse, @Role)";
            var parameters = new Dictionary<string, object>
            {
                {"@Nom", nom},
                {"@Email", email},
                {"@MotDePasse", motDePasseCrypte},
                {"@Role", role.ToString()}
            };

            int lignes = DatabaseService.ExecuteUpdate(query, parameters);
            return lignes > 0;
        }

        public static Utilisateur Connexion(string email, string motDePasse)
        {
            string hash = SecurityHelper.HashPassword(motDePasse);
            string query = "SELECT * FROM Utilisateur WHERE Email = @Email AND MotDePasse = @MotDePasse";

            var parameters = new Dictionary<string, object>
            {
                {"@Email", email},
                {"@MotDePasse", hash}
            };

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                if (reader.Read())
                {
                    return new Utilisateur
                    {
                        IdUtilisateur = (int)reader["IdUtilisateur"],
                        Nom = reader["Nom"].ToString(),
                        Email = reader["Email"].ToString(),
                        MotDePasse = reader["MotDePasse"].ToString(),
                        Role = (Role)Enum.Parse(typeof(Role), reader["Role"].ToString())
                    };
                }
            }

            return null;
        }

        public static void ChangerMotDePasse(int idUtilisateur, string nouveauMotDePasse)
        {
            string hash = SecurityHelper.HashPassword(nouveauMotDePasse);
            string query = "UPDATE Utilisateur SET MotDePasse = @MotDePasse WHERE IdUtilisateur = @Id";

            var parameters = new Dictionary<string, object>
        {
            {"@MotDePasse", hash},
            {"@Id", idUtilisateur}
        };

            DatabaseService.ExecuteUpdate(query, parameters);
        }

        public static string GetNomCompletUtilisateur(int idUtilisateur)
        {
            string query = "SELECT Nom FROM Utilisateur WHERE IdUtilisateur = @Id";

            var parameters = new Dictionary<string, object>
            {
                { "@Id", idUtilisateur }
            };

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                if (reader.Read())
                {
                    string nom = reader["Nom"].ToString();
                    return $"{nom}"; // 🧠 Format : "Prénom Nom"
                }
            }

            return "Utilisateur inconnu";
        }

        public static Utilisateur GetUtilisateurById(int id)
        {
            string query = "SELECT * FROM Utilisateur WHERE IdUtilisateur = @Id";
            var parameters = new Dictionary<string, object>
            {
                { "@Id", id }
            };

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                if (reader.Read())
                {
                    Role roleEnum = Enum.TryParse(reader["Role"].ToString(), out Role r) ? r : Role.SECRETAIRE;

                    return new Utilisateur
                    {
                        IdUtilisateur = (int)reader["IdUtilisateur"],
                        Nom = reader["Nom"].ToString(),
                        Email = reader["Email"].ToString(),
                        Role = roleEnum
                        // ajout ...
                    };
                }
                return null;
            }
        }
        public static List<Utilisateur> GetTousLesUtilisateursSansMotDePasse()
        {
            string query = "SELECT IdUtilisateur, Nom, Email, Role FROM Utilisateur";
            var utilisateurs = new List<Utilisateur>();

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
            {
                while (reader.Read())
                {
                    Role roleEnum = Enum.TryParse(reader["Role"].ToString(), out Role r) ? r : Role.SECRETAIRE;

                    utilisateurs.Add(new Utilisateur
                    {
                        IdUtilisateur = (int)reader["IdUtilisateur"],
                        Nom = reader["Nom"].ToString(),
                        Email = reader["Email"].ToString(),
                        Role = roleEnum
                        // MotDePasse n’est pas assigné volontairement
                    });
                }
            }

            return utilisateurs;
        }

    }
}
