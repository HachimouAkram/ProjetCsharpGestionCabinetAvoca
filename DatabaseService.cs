using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CabineAvocat.ui;
using GestionBanc.Extensions;


namespace GestionBanc
{
    /// <summary>
    /// Classe de service qui gère toutes les opérations liées à la base de données SQL Server :
    /// configuration, connexion et exécution des requêtes
    /// </summary>
    public class DatabaseService
    {
        // Constantes pour la connexion à la base de données
        private static readonly string CONNECTION_STRING = "Data Source=HAHCHIMOU_AKRAM\\SQLEXPRESS;Initial Catalog=CabinetAvocatDB;Integrated Security=True";
        // Alternative avec identifiants explicites :
        // private static readonly string CONNECTION_STRING = "Data Source=localhost;Initial Catalog=mabase;User ID=sa;Password=votre_mot_de_passe";

        // Instance unique de connexion (pattern Singleton)
        private static SqlConnection connection = null;

        /// <summary>
        /// Constructeur privé pour empêcher l'instanciation
        /// </summary>
        private DatabaseService()
        {
        }

        /// <summary>
        /// Établit une connexion à la base de données si elle n'existe pas déjà
        /// </summary>
        /// <returns>Une instance de SqlConnection</returns>
        /// <exception cref="SqlException">En cas d'erreur de connexion</exception>
        public static SqlConnection GetConnection()
        {
            if (connection == null || connection.State == ConnectionState.Closed)
            {
                try
                {
                    connection = new SqlConnection(CONNECTION_STRING);
                    connection.Open();
                    Console.WriteLine("Connexion à la base de données établie avec succès");
                }
                catch (SqlException e)
                {
                    Console.Error.WriteLine("Erreur de connexion à la base de données : " + e.Message);
                    throw;
                }
            }
            return connection;
        }

        /// <summary>
        /// Ferme la connexion à la base de données
        /// </summary>
        /// <exception cref="SqlException">En cas d'erreur lors de la fermeture</exception>
        public static void CloseConnection()
        {
            if (connection != null && connection.State != ConnectionState.Closed)
            {
                connection.Close();
                Console.WriteLine("Connexion à la base de données fermée");
            }
        }

        /// <summary>
        /// Exécute une requête SELECT et retourne les résultats sous forme de SqlDataReader
        /// </summary>
        /// <param name="query">La requête SQL à exécuter</param>
        /// <param name="parameters">Les paramètres à insérer dans la requête</param>
        /// <returns>Le SqlDataReader contenant les résultats de la requête</returns>
        /// <exception cref="SqlException">En cas d'erreur SQL</exception>
        public static SqlDataReader ExecuteQuery(string query, Dictionary<string, object> parameters)
        {
            SqlConnection conn = GetConnection();
            SqlCommand cmd = new SqlCommand(query, conn);

            foreach (var param in parameters)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value); // @Nom, @Email, etc.
            }

            return cmd.ExecuteReader();
        }


        /// <summary>
        /// Exécute une requête INSERT, UPDATE ou DELETE
        /// </summary>
        /// <param name="query">La requête SQL à exécuter</param>
        /// <param name="parameters">Les paramètres à insérer dans la requête</param>
        /// <returns>Le nombre de lignes affectées</returns>
        /// <exception cref="SqlException">En cas d'erreur SQL</exception>
        public static int ExecuteUpdate(string query, Dictionary<string, object> parameters)
        {
            SqlConnection conn = GetConnection();
            SqlCommand cmd = new SqlCommand(query, conn);

            foreach (var param in parameters)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value);
            }

            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Exécute une requête INSERT et retourne la clé générée automatiquement
        /// </summary>
        /// <param name="query">La requête SQL à exécuter</param>
        /// <param name="parameters">Les paramètres à insérer dans la requête</param>
        /// <returns>La clé générée automatiquement</returns>
        /// <exception cref="SqlException">En cas d'erreur SQL</exception>
        public static long ExecuteInsertWithGeneratedKey(string query, params object[] parameters)
        {
            SqlConnection conn = GetConnection();
            SqlCommand cmd = new SqlCommand();

            for (int i = 0; i < parameters.Length; i++)
            {
                string paramName = $"@p{i + 1}";
                query = query.ReplaceFirst("?", paramName); // Utilise une extension ReplaceFirst si besoin
                cmd.Parameters.AddWithValue(paramName, parameters[i]);
            }

            cmd.CommandText = query;
            cmd.Connection = conn;

            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt64(result) : -1;
        }
        public static object ExecuteScalar(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = new SqlConnection(Connexion.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }

                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }

    }
}