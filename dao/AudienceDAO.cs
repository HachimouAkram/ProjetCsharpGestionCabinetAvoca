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
    internal class AudienceDAO
    {
        public static bool AjouterAudience(Audience audience)
        {
            string query = @"INSERT INTO Audience (DateAudience, Lieu, Objectif, IdDossier)
                         VALUES (@DateAudience, @Lieu, @Objectif, @IdDossier)";

            var parameters = new Dictionary<string, object>
        {
            {"@DateAudience", audience.DateAudience},
            {"@Lieu", audience.Lieu},
            {"@Objectif", audience.Objectif},
            {"@IdDossier", audience.IdDossier}
        };

            return DatabaseService.ExecuteUpdate(query, parameters) > 0;
        }

      
        public static List<AudienceAvecClient> GetToutesAudiences()
        {
            string query = @"
                    SELECT a.IdAudience, a.DateAudience, a.Lieu,
                            c.Nom AS NomClient, c.Prenom AS PrenomClient,
                            d.Titre AS TitreDossier, d.TypeAffaire, Objectif
                    FROM Audience a
                    JOIN Dossier d ON a.IdDossier = d.IdDossier
                    JOIN Client c ON d.IdClient = c.IdClient";

            var result = new List<AudienceAvecClient>();
            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
            {
                while (reader.Read())
                {
                    result.Add(new AudienceAvecClient
                    {
                        IdAudience = (int)reader["IdAudience"],
                        DateAudience = (DateTime)reader["DateAudience"],
                        Lieu = reader["Lieu"].ToString(),
                        NomClient = reader["NomClient"].ToString(),
                        PrenomClient = reader["PrenomClient"].ToString(),
                        TitreDossier = reader["TitreDossier"].ToString(),
                        TypeAffaire = reader["TypeAffaire"].ToString(),
                        Objectif = reader["Objectif"].ToString()
                    });
                }
            }

            return result;
        }
    }
}
