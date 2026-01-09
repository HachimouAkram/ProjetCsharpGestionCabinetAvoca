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
    internal class ClientDAO
    {
        public static bool AjouterClient(Client client)
        {
            string query = @"INSERT INTO Client (Nom, Prenom, Email, Telephone, Adresse, TypeClient) 
                         VALUES (@Nom, @Prenom, @Email, @Telephone, @Adresse, @TypeClient)";

            var parameters = new Dictionary<string, object>
        {
            {"@Nom", client.Nom},
            {"@Prenom", client.Prenom},
            {"@Email", client.Email},
            {"@Telephone", client.Telephone},
            {"@Adresse", client.Adresse},
            {"@TypeClient", client.TypeClient}
        };

            return DatabaseService.ExecuteUpdate(query, parameters) > 0;
        }
        public static int AjouterClientEtRetournerId(Client client)
        {
            string query = @"INSERT INTO Client (Nom, Prenom, Email, Telephone, Adresse, TypeClient) 
                     VALUES (@Nom, @Prenom, @Email, @Telephone, @Adresse, @TypeClient);
                     SELECT CAST(SCOPE_IDENTITY() AS int);";

            var parameters = new Dictionary<string, object>
    {
        {"@Nom", client.Nom},
        {"@Prenom", client.Prenom},
        {"@Email", client.Email},
        {"@Telephone", client.Telephone},
        {"@Adresse", client.Adresse},
        {"@TypeClient", client.TypeClient}
    };

            object result = DatabaseService.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : -1;
        }


        public static List<Client> GetAllClients()
        {
            List<Client> clients = new List<Client>();
            string query = "SELECT * FROM Client";
            var parameters = new Dictionary<string, object>(); // vide

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                while (reader.Read())
                {
                    clients.Add(new Client
                    {
                        IdClient = (int)reader["IdClient"],
                        Nom = reader["Nom"].ToString(),
                        Prenom = reader["Prenom"].ToString(),
                        Email = reader["Email"].ToString(),
                        Telephone = reader["Telephone"].ToString(),
                        Adresse = reader["Adresse"].ToString(),
                        TypeClient = reader["TypeClient"].ToString()
                    });
                }
            }

            return clients;
        }

        public static Client GetClientById(int id)
        {
            string query = "SELECT * FROM Client WHERE IdClient = @Id";
            var parameters = new Dictionary<string, object> { { "@Id", id } };

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, parameters))
            {
                if (reader.Read())
                {
                    return new Client
                    {
                        IdClient = (int)reader["IdClient"],
                        Nom = reader["Nom"].ToString(),
                        Prenom = reader["Prenom"].ToString(),
                        Email = reader["Email"].ToString(),
                        Telephone = reader["Telephone"].ToString(),
                        Adresse = reader["Adresse"].ToString(),
                        TypeClient = reader["TypeClient"].ToString()
                    };
                }
            }

            return null;
        }

        public static List<ClientRésumé> GetClientsAvecStats()
        {
            string query = @"
                SELECT c.IdClient, c.Nom, c.Prenom,
                       COUNT(DISTINCT d.IdDossier) AS NombreDossiers,
                       COUNT(DISTINCT a.IdAudience) AS NombreAudiences
                FROM Client c
                LEFT JOIN Dossier d ON d.IdClient = c.IdClient
                LEFT JOIN Audience a ON a.IdDossier = d.IdDossier
                GROUP BY c.IdClient, c.Nom, c.Prenom
            ";

            var result = new List<ClientRésumé>();
            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
            {
                while (reader.Read())
                {
                    result.Add(new ClientRésumé
                    {
                        IdClient = (int)reader["IdClient"],
                        Nom = reader["Nom"].ToString(),
                        Prenom = reader["Prenom"].ToString(),
                        NombreDossiers = (int)reader["NombreDossiers"],
                        NombreAudiences = (int)reader["NombreAudiences"]
                    });
                }
            }

            return result;
        }

        public static List<Client> GetTousLesClients()
        {
            string query = "SELECT * FROM Client";
            var clients = new List<Client>();

            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
            {
                while (reader.Read())
                {
                    clients.Add(new Client
                    {
                        IdClient = (int)reader["IdClient"],
                        Nom = reader["Nom"].ToString(),
                        Prenom = reader["Prenom"].ToString(),
                        Email = reader["Email"].ToString(),
                        Telephone = reader["Telephone"].ToString(),
                        Adresse = reader["Adresse"].ToString(),
                        TypeClient = reader["TypeClient"].ToString()
                    });
                }
            }

            return clients;
        }


    }
}
