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
    internal class FactureDAO
    {
        public static bool AjouterFacture(Facture f)
        {
            string query = @"INSERT INTO Facture (Montant, EstPayee, IdDossier) 
                         VALUES (@Montant, @EstPayee, @IdDossier)";

            var parameters = new Dictionary<string, object>
        {
            {"@Montant", f.Montant},
            {"@EstPayee", f.EstPayee},
            {"@IdDossier", f.IdDossier}
        };

            return DatabaseService.ExecuteUpdate(query, parameters) > 0;
        }

        public static List<DossierAvecClient> GetDossiersNonFacturés()
        {
            string query = @"SELECT d.IdDossier, c.Nom AS NomClient, c.Prenom AS PrenomClient,
                                d.Titre, d.TypeAffaire, d.DateCreation
                         FROM Dossier d
                         JOIN Client c ON d.IdClient = c.IdClient
                         WHERE d.IdDossier NOT IN (SELECT IdDossier FROM Facture)";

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
        public static List<FactureAvecDossierClient> GetToutesFactures()
        {
            string query = @"SELECT f.IdFacture, f.Montant, f.EstPayee,
                            d.Titre AS TitreDossier, d.TypeAffaire, d.Statut,
                            c.Nom AS NomClient, c.Prenom AS PrenomClient
                     FROM Facture f
                     JOIN Dossier d ON f.IdDossier = d.IdDossier
                     JOIN Client c ON d.IdClient = c.IdClient";

            var parameters = new Dictionary<string, object>();
            var result = new List<FactureAvecDossierClient>();

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                while (reader.Read())
                {
                    result.Add(new FactureAvecDossierClient
                    {
                        IdFacture = (int)reader["IdFacture"],
                        NomClient = reader["NomClient"].ToString(),
                        PrenomClient = reader["PrenomClient"].ToString(),
                        TitreDossier = reader["TitreDossier"].ToString(),
                        TypeAffaire = reader["TypeAffaire"].ToString(),
                        Statut = reader["Statut"].ToString(),
                        Montant = (decimal)reader["Montant"],
                        EstPayee = (bool)reader["EstPayee"]
                    });
                }
            }

            return result;
        }

        public static bool MarquerCommePayee(int idFacture)
        {
            string query = "UPDATE Facture SET EstPayee = 1 WHERE IdFacture = @Id";
            var parameters = new Dictionary<string, object> { { "@Id", idFacture } };

            return DatabaseService.ExecuteUpdate(query, parameters) > 0;
        }


    }
}
