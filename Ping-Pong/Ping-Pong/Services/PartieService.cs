using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;
using Ping_Pong.Repositories;

namespace Ping_Pong.Services
{
    public class PartieService
    {
        protected IData Partie { get; }

        /// <summary>
        /// Constructeur du service de gestion des parties.
        /// Initialise la référence à l'interface IData pour accéder aux données des parties.
        /// </summary>
        /// <param name="pdataPartie">Interface IData utilisée pour l'accès aux données des parties</param>
        public PartieService(IData pdataPartie)
        {
            Partie = pdataPartie;
        }

        /// <summary>
        /// Méthode qui récupère toutes les parties d'un joueur spécifique.
        /// </summary>
        /// <param name="id">Identifiant du joueur pour lequel récupérer les parties</param>
        /// <returns>Liste des parties du joueur</returns>
        public List<Partie> ObtenirPartiesJoueur(int id)
        {
            return Partie.ObtenirPartiesJoueur(id);
        }

        /// <summary>
        /// Méthode qui récupère toutes les parties.
        /// </summary>
        /// <returns>Liste de toutes les parties</returns>
        public List<Partie> ObtenirTous()
        {
            List<Partie> liste1 = new List<Partie>();
            List<Information> liste2 = Partie.ObtenirTous(false);

            // Conversion de la liste d'Information en liste de Partie
            foreach (Information info in liste2)
            {
                liste1.Add((Partie)info);
            }

            return liste1;
        }

        /// <summary>
        /// Méthode qui sauvegarde une partie dans la base de données.
        /// Si la partie est nouvelle, elle est ajoutée. Sinon, elle est modifiée.
        /// </summary>
        /// <param name="joueur">La partie à sauvegarder</param>
        public void Sauvegarder(Partie joueur)
        {
            Partie.Ajouter(joueur);
        }

        /// <summary>
        /// Méthode qui supprime une partie de la base de données.
        /// </summary>
        /// <param name="id">Identifiant de la partie à supprimer</param>
        public void Supprimer(int id)
        {
            Partie.Supprimer(id, false);
        }
    }
}
