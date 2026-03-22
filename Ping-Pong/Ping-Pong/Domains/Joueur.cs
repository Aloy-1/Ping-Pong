using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Ping_Pong.Domains
{
    /// <summary>
    /// Classe représentant un joueur dans le jeu. 
    /// Elle hérite des informations de la classe de base <see cref="Information"/> et ajoute des fonctionnalités spécifiques aux joueurs.
    /// </summary>
    public class Joueur : Information
    {
        /// <summary>
        /// Indique si le joueur est nouveau. 
        /// Cette propriété peut être utilisée pour déterminer si le joueur a déjà joué une partie.
        /// </summary>
        public bool EstNouveau { get; set; }

        /// <summary>
        /// Constructeur par défaut de la classe <see cref="Joueur"/>.
        /// Initialise les propriétés <see cref="nom"/> et <see cref="pseudonyme"/> à des chaînes vides.
        /// </summary>
        public Joueur()
        {
            nom = "";           // Initialisation du nom du joueur à une chaîne vide
            pseudonyme = "";    // Initialisation du pseudonyme du joueur à une chaîne vide
        }

        /// <summary>
        /// Valide les informations du joueur, notamment le nom et le pseudonyme.
        /// Les deux doivent comporter au moins 3 caractères. 
        /// Si ce n'est pas le cas, des messages d'erreur sont ajoutés à une liste.
        /// </summary>
        /// <returns>
        /// Une liste de chaînes de caractères contenant les erreurs de validation.
        /// Si aucune erreur n'est détectée, la liste sera vide.
        /// </returns>
        public List<string> Validation()
        {
            List<string> listeErreurs = new List<string>();

            // Validation du nom et du pseudonyme (au moins 3 caractères chacun)
            if (nom.Length < 3)
                listeErreurs.Add("Le nom doit avoir au moins 3 caractères.");
            if (pseudonyme.Length < 3)
                listeErreurs.Add("Le pseudonyme doit avoir au moins 3 caractères.");

            return listeErreurs; // Retourne la liste des erreurs de validation
        }
    }
}

