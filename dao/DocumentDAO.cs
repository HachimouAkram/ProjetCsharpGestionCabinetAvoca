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
    internal class DocumentDAO
    {
        // ✅ Ajout d'un document
        public static bool AjouterDocument(Document doc)
        {
            string query = @"INSERT INTO Document (NomFichier, TypeDocument, CheminFichier, IdDossier)
                         VALUES (@NomFichier, @TypeDocument, @CheminFichier, @IdDossier)";

            var parameters = new Dictionary<string, object>
        {
            {"@NomFichier", doc.NomFichier},
            {"@TypeDocument", doc.TypeDocument},
            {"@CheminFichier", doc.CheminFichier},
            {"@IdDossier", doc.IdDossier}
        };

            return DatabaseService.ExecuteUpdate(query, parameters) > 0;
        }

        // 📥 Liste des documents par dossier
        public static List<Document> GetDocumentsParDossier(int idDossier)
        {
            List<Document> liste = new List<Document>();
            string query = "SELECT * FROM Document WHERE IdDossier = @IdDossier";

            var parameters = new Dictionary<string, object> { { "@IdDossier", idDossier } };

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                while (reader.Read())
                {
                    liste.Add(new Document
                    {
                        IdDocument = (int)reader["IdDocument"],
                        NomFichier = reader["NomFichier"].ToString(),
                        TypeDocument = reader["TypeDocument"].ToString(),
                        CheminFichier = reader["CheminFichier"].ToString(),
                        IdDossier = (int)reader["IdDossier"],
                        DateAjout = reader["DateAjout"] != DBNull.Value
                            ? (DateTime)reader["DateAjout"]
                            : DateTime.Now
                    });
                }
            }

            return liste;
        }

        // 🗑️ Suppression d'un document (optionnel)
        public static bool SupprimerDocument(int idDocument)
        {
            string query = "DELETE FROM Document WHERE IdDocument = @IdDocument";
            var parameters = new Dictionary<string, object> { { "@IdDocument", idDocument } };

            return DatabaseService.ExecuteUpdate(query, parameters) > 0;
        }

        public static List<DocumentAvecClient> GetTousLesDocuments()
        {
            string query = @"
            SELECT doc.IdDocument, doc.NomFichier, doc.TypeDocument,doc.CheminFichier, doc.DateAjout,
                   c.Nom AS NomClient, c.Prenom AS PrenomClient,
                   d.Titre AS TitreDossier
            FROM Document doc
            JOIN Dossier d ON doc.IdDossier = d.IdDossier
            JOIN Client c ON d.IdClient = c.IdClient";

            var result = new List<DocumentAvecClient>();
            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
            {
                while (reader.Read())
                {
                    result.Add(new DocumentAvecClient
                    {
                        IdDocument = (int)reader["IdDocument"],
                        NomFichier = reader["NomFichier"].ToString(),
                        TypeDocument = reader["TypeDocument"].ToString(),
                        CheminFichier = reader["CheminFichier"].ToString(),
                        DateAjout = (DateTime)reader["DateAjout"],
                        NomClient = reader["NomClient"].ToString(),
                        PrenomClient = reader["PrenomClient"].ToString(),
                        TitreDossier = reader["TitreDossier"].ToString()
                    });
                }
            }

            return result;
        }
    }
}
