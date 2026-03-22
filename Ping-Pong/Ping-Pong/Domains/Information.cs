using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ping_Pong.Domains
{
    /// <summary>
    /// Classe abstraite représentant les informations de base pour un joueur dans le jeu ou une partie jouée.
    /// Elle contient des informations générales telles que l'id, le nom, le pseudonyme, le niveau et le score.
    /// </summary>
    public abstract class Information
    {
        /// <summary>
        /// Identifiant unique de l'information.
        /// </summary>
        protected int id = 0;

        /// <summary>
        /// Nom réel de l'information.
        /// </summary>
        protected string nom;

        /// <summary>
        /// Pseudonyme ou alias du joueur.
        /// </summary>
        protected string pseudonyme;

        /// <summary>
        /// Identifiant de l'information, utilisé lorsque l'information est un joueur pour l'identifier spécifiquement.
        /// </summary>
        protected int idJoueur;

        /// <summary>
        /// Le niveau maximal atteint à la fin d'une partie.
        /// </summary>
        protected int niveau;

        /// <summary>
        /// Score d'une partie jouée sous forme de chaîne de caractères.
        /// </summary>
        protected string score;

        /// <summary>
        /// Propriété pour accéder ou modifier l'identifiant unique de l'information.
        /// </summary>
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier le nom du joueur.
        /// </summary>
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier le pseudonyme du joueur.
        /// </summary>
        public string Pseudonyme
        {
            get { return pseudonyme; }
            set { pseudonyme = value; }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier l'identifiant du joueur.
        /// </summary>
        public int IdJoueur
        {
            get { return idJoueur; }
            set { idJoueur = value; }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier le niveau maximal atteint à la fin d'une partie.
        /// </summary>
        public int Niveau
        {
            get { return niveau; }
            set { niveau = value; }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier le score d'une partie jouée sous forme de chaîne de caractères.
        /// </summary>
        public string Score
        {
            get { return score; }
            set { score = value; }
        }
    }
}
