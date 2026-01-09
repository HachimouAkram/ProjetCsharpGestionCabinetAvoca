using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CabineAvocat.models;
using GestionBanc;

namespace CabineAvocat.dao
{
    internal class DossierDAO
    {
        public static bool AjouterDossier(string titre, string typeAffaire, string statut, int idClient)
        {
            string query = @"INSERT INTO Dossier (Titre, TypeAffaire, Statut, DateCreation, IdClient) 
                         VALUES (@Titre, @TypeAffaire, @Statut, GETDATE(), @IdClient)";

            var parameters = new Dictionary<string, object>
        {
            {"@Titre", titre},
            {"@TypeAffaire", typeAffaire},
            {"@Statut", statut},
            {"@IdClient", idClient}
        };

            return DatabaseService.ExecuteUpdate(query, parameters) > 0;
        }

        public static List<DossierAvecClient> GetDossiersAvecClient()
        {
            string query = @"SELECT d.IdDossier, c.Nom AS NomClient, c.Prenom AS PrenomClient,
                            d.Titre, d.TypeAffaire, d.DateCreation
                     FROM Dossier d
                     INNER JOIN Client c ON d.IdClient = c.IdClient";

            var parameters = new Dictionary<string, object>();
            var result = new List<DossierAvecClient>();

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                while (reader.Read())
                {
                    result.Add(new DossierAvecClient
                    {
                        IdDossier = (int)reader["IdDossier"],
                        NomClient = reader["NomClient"].ToString(),
                        PrenomClient = reader["PrenomClient"].ToString(),
                        Titre = reader["Titre"].ToString(),
                        TypeAffaire = reader["TypeAffaire"].ToString(),
                        DateCreation = (DateTime)reader["DateCreation"]
                    });
                }
            }

            return result;
        }

        
            public static List<DossierAvecClient> GetTousLesDossiersAvecClient()
            {
                string query = @"SELECT d.IdDossier, d.Titre, d.TypeAffaire, d.Statut,
                                c.Nom AS NomClient, c.Prenom AS PrenomClient
                         FROM Dossier d
                         JOIN Client c ON d.IdClient = c.IdClient";

                var result = new List<DossierAvecClient>();
                using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
                {
                    while (reader.Read())
                    {
                        result.Add(new DossierAvecClient
                        {
                            IdDossier = (int)reader["IdDossier"],
                            Titre = reader["Titre"].ToString(),
                            TypeAffaire = reader["TypeAffaire"].ToString(),
                            Statut = reader["Statut"].ToString(),
                            NomClient = reader["NomClient"].ToString(),
                            PrenomClient = reader["PrenomClient"].ToString()
                        });
                    }
                }

                return result;
            }

       
            public static List<DossierAvecClient> GetTousLesDossiers()
            {
                string query = @"
            SELECT d.IdDossier, d.Titre, d.Statut, d.TypeAffaire,
                   c.Nom AS NomClient, c.Prenom AS PrenomClient
            FROM Dossier d
            JOIN Client c ON d.IdClient = c.IdClient";

                var result = new List<DossierAvecClient>();
                using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
                {
                    while (reader.Read())
                    {
                        result.Add(new DossierAvecClient
                        {
                            IdDossier = (int)reader["IdDossier"],
                            Titre = reader["Titre"].ToString(),
                            Statut = reader["Statut"].ToString(),
                            TypeAffaire = reader["TypeAffaire"].ToString(),
                            NomClient = reader["NomClient"].ToString(),
                            PrenomClient = reader["PrenomClient"].ToString()
                        });
                    }
                }
                return result;
            }
        

    }
}
