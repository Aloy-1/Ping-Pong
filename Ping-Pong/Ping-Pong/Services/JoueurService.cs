using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;
using Ping_Pong.Repositories;

namespace Ping_Pong.Services
{
    /// <summary>
    /// Service responsable des opérations liées aux joueurs, comme l'obtention, la sauvegarde, et la suppression des joueurs.
    /// </summary>
    public class JoueurService
    {
        /// <summary>
        /// Propriété pour accéder aux données liées aux joueurs via l'interface IData.
        /// </summary>
        protected IData Joueur { get; }

        /// <summary>
        /// Constructeur du service qui initialise l'accès aux données des joueurs.
        /// </summary>
        /// <param name="pdataJoueur">Objet qui implémente l'interface IData pour accéder aux données des joueurs.</param>
        public JoueurService(IData pdataJoueur)
        {
            Joueur = pdataJoueur;
        }

        /// <summary>
        /// Méthode pour obtenir un joueur en fonction de son identifiant.
        /// </summary>
        /// <param name="id">Identifiant du joueur à récupérer.</param>
        /// <returns>Le joueur correspondant à l'identifiant donné.</returns>
        public Joueur ObtenirJoueur(int id)
        {
            // Récupère un joueur à partir de l'interface IData, puis retourne le joueur.
            Joueur joueur = (Joueur)Joueur.ObtenirJoueur(id);
            return joueur;
        }

        /// <summary>
        /// Méthode pour obtenir tous les joueurs enregistrés.
        /// </summary>
        /// <returns>Liste de tous les joueurs.</returns>
        public List<Joueur> ObtenirTous()
        {
            List<Joueur> listeJoueur = new List<Joueur>();
            // Récupère tous les objets Information et les convertit en objets Joueur.
            List<Information> liste = Joueur.ObtenirTous();
            foreach (Information info in liste)
            {
                listeJoueur.Add((Joueur)info);
            }

            return listeJoueur;
        }

        /// <summary>
        /// Méthode qui sauvegarde un joueur (ajoute un nouveau joueur ou met à jour un joueur existant).
        /// </summary>
        /// <param name="joueur">Le joueur à sauvegarder (ajouter ou modifier).</param>
        public void Sauvegarder(Joueur joueur)
        {
            // Si le joueur est nouveau, il est ajouté, sinon il est modifié.
            if (joueur.EstNouveau)
                Joueur.Ajouter(joueur);
            else
                Joueur.Modifier(joueur);
        }

        /// <summary>
        /// Méthode qui supprime un joueur en fonction de son identifiant.
        /// </summary>
        /// <param name="id">Identifiant du joueur à supprimer.</param>
        public void Supprimer(int id)
        {
            // Supprime le joueur correspondant à l'identifiant.
            Joueur.Supprimer(id);
        }
    }
}
