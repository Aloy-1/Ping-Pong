using MySql.Data.MySqlClient;
using Ping_Pong.Domains;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ping_Pong.Repositories
{
    /// <summary>
    /// Classe permettant d'interagir avec la base de données MySQL pour gérer les joueurs et les parties.
    /// Implémente l'interface IData.
    /// </summary>
    public class DataMysql : IData
    {
        /// <summary>
        /// Chaîne de connexion à la base de données.
        /// </summary>
        protected string chaineConnexion;

        /// <summary>
        /// Constructeur par défaut qui initialise la chaîne de connexion à partir du fichier de configuration.
        /// </summary>
        public DataMysql()
        {
            // Récupère la chaîne de connexion définie dans le fichier de configuration (App.config ou Web.config)
            chaineConnexion = ConfigurationManager.ConnectionStrings["Ping-Pong"].ConnectionString;
        }

        /// <summary>
        /// Constructeur permettant d'initialiser la chaîne de connexion avec une valeur personnalisée.
        /// </summary>
        /// <param name="chaineConnexion">La chaîne de connexion à utiliser pour se connecter à la base de données.</param>
        public DataMysql(string chaineConnexion)
        {
            // Assigne la chaîne de connexion passée en paramètre à la propriété de la classe
            this.chaineConnexion = chaineConnexion;
        }

        /// <summary>
        /// Ajoute un joueur ou une partie à la base de données.
        /// </summary>
        /// <param name="info">L'entité à ajouter (Joueur ou Partie)</param>
        public void Ajouter(Information info)
        {
            if (info is Joueur)
            {
                using (MySqlConnection connection = new MySqlConnection(chaineConnexion))
                {
                    MySqlCommand commande = new MySqlCommand("INSERT INTO Joueur (Nom, Pseudonyme) VALUES (@Nom, @Pseudonyme)", connection);
                    commande.Parameters.AddWithValue("@Nom", info.Nom);
                    commande.Parameters.AddWithValue("@Pseudonyme", info.Pseudonyme);
                    connection.Open();
                    commande.ExecuteNonQuery();
                    info.Id = (int)commande.LastInsertedId;
                }
            }
            if (info is Partie)
            {
                using (MySqlConnection connection = new MySqlConnection(chaineConnexion))
                {
                    MySqlCommand commande = new MySqlCommand("INSERT INTO Partie (IdJoueur, Niveau, Score) VALUES (@IdJoueur, @Niveau, @Score)", connection);
                    commande.Parameters.AddWithValue("@IdJoueur", info.IdJoueur);
                    commande.Parameters.AddWithValue("@Niveau", info.Niveau);
                    commande.Parameters.AddWithValue("@Score", info.Score);
                    connection.Open();
                    commande.ExecuteNonQuery();
                    info.Id = (int)commande.LastInsertedId;
                }
            }
        }

        /// <summary>
        /// Modifie un joueur dans la base de données.
        /// </summary>
        /// <param name="joueur">Le joueur à modifier</param>
        public void Modifier(Joueur joueur)
        {
            using (MySqlConnection connexion = new MySqlConnection(chaineConnexion))
            {
                MySqlCommand commande = new MySqlCommand("UPDATE Joueur SET Nom = @Nom, Pseudonyme = @Pseudonyme WHERE IdJoueur = @Id", connexion);
                commande.Parameters.AddWithValue("@Id", joueur.Id);
                commande.Parameters.AddWithValue("@Nom", joueur.Nom);
                commande.Parameters.AddWithValue("@Pseudonyme", joueur.Pseudonyme);
                connexion.Open();
                commande.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Vérifie si un joueur existe dans la base de données.
        /// </summary>
        /// <param name="id">L'identifiant du joueur</param>
        /// <returns>True si le joueur existe, sinon false</returns>
        public bool Existe(int id)
        {
            try
            {
                var info = ObtenirJoueur(id);
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Récupère un joueur à partir de son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant du joueur</param>
        /// <returns>Le joueur correspondant à l'identifiant</returns>
        /// <exception cref="ArgumentOutOfRangeException">Si aucun joueur n'est trouvé</exception>
        public Joueur ObtenirJoueur(int id)
        {
            using (MySqlConnection connexion = new MySqlConnection(chaineConnexion))
            {
                MySqlCommand commande = new MySqlCommand("SELECT * FROM Joueur WHERE IdJoueur = @Id", connexion);
                commande.Parameters.AddWithValue("@Id", id);
                connexion.Open();
                using (MySqlDataReader reader = commande.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var joueur = new Joueur
                        {
                            Id = (int)reader["IdJoueur"],
                            Nom = (string)reader["Nom"],
                            Pseudonyme = (string)reader["Pseudonyme"]
                        };
                        return joueur;
                    }
                    else { return null; }
                }
            }
            throw new ArgumentOutOfRangeException();
        }

        /// <summary>
        /// Récupère toutes les parties associées à un joueur.
        /// </summary>
        /// <param name="id">L'identifiant du joueur</param>
        /// <returns>La liste des parties du joueur</returns>
        public List<Partie> ObtenirPartiesJoueur(int id)
        {
            var listePartie = new List<Partie>();
            using (MySqlConnection connexion = new MySqlConnection(chaineConnexion))
            {
                MySqlCommand commande = new MySqlCommand("SELECT * FROM Partie WHERE IdJoueur = @Id", connexion);
                commande.Parameters.AddWithValue("@Id", id);
                connexion.Open();
                using (MySqlDataReader reader = commande.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var info = new Partie
                        {
                            Id = (int)reader["IdPartie"],
                            IdJoueur = (int)reader["IdJoueur"],
                            Niveau = (int)reader["Niveau"],
                            Score = (string)reader["Score"]
                        };
                        listePartie.Add(info);
                    }
                }
            }
            return listePartie;
        }

        /// <summary>
        /// Récupère tous les joueurs ou toutes les parties de la base de données.
        /// </summary>
        /// <param name="joueur">Indique si l'on souhaite récupérer les joueurs (par défaut true)</param>
        /// <returns>Une liste de joueurs ou de parties</returns>
        public List<Information> ObtenirTous(bool joueur = true)
        {
            var liste = new List<Information>();
            using (MySqlConnection connexion = new MySqlConnection(chaineConnexion))
            {
                if (joueur)
                {
                    MySqlCommand commande = new MySqlCommand("SELECT * FROM Joueur", connexion);
                    connexion.Open();
                    using (MySqlDataReader reader = commande.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var info = new Joueur
                            {
                                Id = (int)reader["IdJoueur"],
                                Nom = (string)reader["Nom"],
                                Pseudonyme = (string)reader["Pseudonyme"]
                            };
                            liste.Add(info);
                        }
                    }
                }
                else
                {
                    MySqlCommand commande = new MySqlCommand("SELECT * FROM Partie", connexion);
                    connexion.Open();
                    using (MySqlDataReader reader = commande.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var info = new Partie
                            {
                                Id = (int)reader["IdPartie"],
                                IdJoueur = (int)reader["IdJoueur"],
                                Niveau = (int)reader["Niveau"],
                                Score = (string)reader["Score"]
                            };
                            liste.Add(info);
                        }
                    }
                }
            }
            return liste;
        }

        /// <summary>
        /// Supprime un joueur ou une partie de la base de données.
        /// </summary>
        /// <param name="id">L'identifiant du joueur ou de la partie</param>
        /// <param name="joueur">Indique si l'on supprime un joueur (par défaut true)</param>
        public void Supprimer(int id, bool joueur = true)
        {
            if (joueur)
            {
                using (MySqlConnection connexion = new MySqlConnection(chaineConnexion))
                {
                    MySqlCommand commande1 = new MySqlCommand("DELETE FROM Joueur WHERE IdJoueur = @Id", connexion);
                    MySqlCommand commande2 = new MySqlCommand("DELETE FROM Partie WHERE partie.IdJoueur = @Id", connexion);
                    commande1.Parameters.AddWithValue("@Id", id);
                    commande2.Parameters.AddWithValue("@Id", id);
                    connexion.Open();
                    commande2.ExecuteNonQuery();
                    commande1.ExecuteNonQuery();
                }
            }
            else
            {
                using (MySqlConnection connexion = new MySqlConnection(chaineConnexion))
                {
                    MySqlCommand commande = new MySqlCommand("DELETE FROM Partie WHERE partie.IdJoueur = @Id", connexion);
                    commande.Parameters.AddWithValue("@Id", id);
                    connexion.Open();
                    commande.ExecuteNonQuery();
                }
            }
        }
    }
}
