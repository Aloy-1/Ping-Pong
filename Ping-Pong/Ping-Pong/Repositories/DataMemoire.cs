using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong.Repositories
{
    public class DataMemoire : IData
    {
        private List<Joueur> listeJoueur;
        private List<Partie> listePartie;

        public List<Joueur> ListeJoueur { get { return listeJoueur; } set { } }
        public List<Partie> ListePartie { get { return listePartie; } set { listePartie = value; } }

        /// <summary>
        ///   Constructeur de la classe qui initialise les listes de joueurs et de parties.
        ///   Ces listes simulent l'interaction avec une base de données en mémoire.
        /// </summary>
        public DataMemoire()
        {
            listeJoueur = new List<Joueur>
            {
                new Joueur
                {
                    Id = 1,
                    Nom = "joueur 1",
                    Pseudonyme = "pseudonyme 1"
                },
                new Joueur
                {
                    Id = 2,
                    Nom = "joueur 2",
                    Pseudonyme = "pseudonyme 2"
                }
            };

            listePartie = new List<Partie>
            {
                new Partie
                {
                    Id = 1,
                    IdJoueur = 1,
                    Niveau = 1,
                    Score = "5 - 1"
                },
                new Partie
                {
                    Id = 2,
                    IdJoueur = 1,
                    Niveau = 2,
                    Score = "2 - 3"
                },
                new Partie
                {
                    Id = 3,
                    IdJoueur = 2,
                    Niveau = 1,
                    Score = "5 - 0"
                }
            };
        }

        /// <summary>
        ///   Ajoute une information dans la liste appropriée (Joueur ou Partie) selon le type de l'objet.
        ///   L'ID de l'objet est mis à jour avant l'ajout à la liste.
        /// </summary>
        /// <param name="info">Information à ajouter, soit un Joueur soit une Partie</param>
        public void Ajouter(Information info)
        {
            if (info is Joueur)
            {
                info.Id = listeJoueur.Count + 1; // Mettre à jour l'ID du joueur.
                listeJoueur.Add((Joueur)info); // Ajouter le joueur à la liste.
            }
            else
            {
                info.Id = listePartie.Count + 1; // Mettre à jour l'ID de la partie.
                listePartie.Add((Partie)info); // Ajouter la partie à la liste.
            }
        }

        /// <summary>
        ///   Vérifie si un joueur existe dans la liste en fonction de son ID.
        /// </summary>
        /// <param name="id">L'ID du joueur à vérifier</param>
        /// <returns>Vrai si le joueur existe, sinon faux</returns>
        public bool Existe(int id)
        {
            return listeJoueur.Any(c => c.Id == id);
        }

        /// <summary>
        ///   Modifie un joueur dans la liste en utilisant son ID. Si le joueur n'existe pas, une exception est levée.
        /// </summary>
        /// <param name="joueur">Le joueur à modifier</param>
        /// <exception cref="ArgumentOutOfRangeException">L'exception est levée si le joueur n'existe pas dans la liste</exception>
        public void Modifier(Joueur joueur)
        {
            int index = listeJoueur.FindIndex(c => c.Id == joueur.Id); // Récupérer l'index du joueur.

            if (index == -1) // Si le joueur n'est pas trouvé, lever une exception.
                throw new ArgumentOutOfRangeException();

            listeJoueur.RemoveAt(index); // Supprimer l'ancien joueur.
            listeJoueur.Insert(index, joueur); // Ajouter le joueur modifié à sa nouvelle position.
        }

        /// <summary>
        ///   Obtient un joueur en fonction de son ID.
        /// </summary>
        /// <param name="id">L'ID du joueur à obtenir</param>
        /// <returns>Le joueur correspondant à l'ID ou null si le joueur n'est pas trouvé</returns>
        public Joueur ObtenirJoueur(int id)
        {
            try
            {
                return listeJoueur.First(c => c.Id == id);
            }
            catch
            {
                return null; // Retourner null si le joueur n'est pas trouvé.
            }
        }

        /// <summary>
        ///   Obtient toutes les parties associées à un joueur donné en fonction de son ID.
        /// </summary>
        /// <param name="id">L'ID du joueur dont on veut obtenir les parties</param>
        /// <returns>Une liste des parties du joueur</returns>
        public List<Partie> ObtenirPartiesJoueur(int id)
        {
            return listePartie.Where(c => c.IdJoueur == id).ToList(); // Filtrer les parties du joueur par ID.
        }

        /// <summary>
        ///   Obtient toutes les informations (Joueurs ou Parties) selon le paramètre spécifié.
        /// </summary>
        /// <param name="joueur">Si vrai, retourne une liste de Joueurs, sinon une liste de Parties</param>
        /// <returns>Une liste des informations (Joueurs ou Parties)</returns>
        public List<Information> ObtenirTous(bool joueur = true)
        {
            List<Information> liste = new List<Information>();

            if (joueur)
            {
                foreach (Joueur j in listeJoueur)
                    liste.Add(j); // Ajouter tous les joueurs à la liste.
            }
            else
            {
                foreach (Partie p in listePartie)
                    liste.Add(p); // Ajouter toutes les parties à la liste.
            }

            return liste; // Retourner la liste des informations.
        }

        /// <summary>
        ///   Supprime un joueur ou une partie en fonction de l'ID.
        ///   Si le paramètre joueur est vrai, un joueur est supprimé, sinon toutes les parties du joueur sont supprimées.
        /// </summary>
        /// <param name="id">L'ID du joueur ou de la partie à supprimer</param>
        /// <param name="joueur">Si vrai, supprime un joueur, sinon supprime toutes les parties associées au joueur</param>
        public void Supprimer(int id, bool joueur = true)
        {
            if (joueur)
            {
                int index = listeJoueur.FindIndex(c => c.Id == id); // Trouver l'index du joueur.
                listeJoueur.RemoveAt(index); // Supprimer le joueur.
            }
            else
            {
                List<Partie> listePartieASupprimer = listePartie.Where(c => c.IdJoueur == id).ToList(); // Trouver toutes les parties du joueur.
                foreach (Partie partie in listePartieASupprimer)
                {
                    listePartie.Remove(partie); // Supprimer chaque partie du joueur.
                }
            }
        }
    }
}
