using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong
{
    /// <summary>
    /// La classe RaquetteJoueur représente une raquette contrôlée par un joueur humain.
    /// Elle hérite de la classe Raquette.
    /// </summary>
    public class RaquetteJoueur : Raquette
    {
        /// <summary>
        /// Points du joueur associés à cette raquette.
        /// </summary>
        private int pointsJoueur;

        /// <summary>
        /// Constructeur de la classe RaquetteJoueur.
        /// Initialise les propriétés spécifiques au joueur, comme la position initiale, 
        /// la vitesse de déplacement et le score.
        /// </summary>
        public RaquetteJoueur()
        {
            // Définir le rôle de la raquette comme "Participant"
            role = Role.participant;

            // Initialisation des directions par défaut
            directionVerticale = Direction.Aucune;
            directionHorizontale = Direction.Aucune;

            // Position par défaut de la raquette dans la fenêtre du jeu
            pic.Top = 250; // Position verticale
            pic.Left = 73; // Position horizontale

            // Vitesse de déplacement de la raquette
            vitesse = 15;

            // Initialisation des points du joueur à 0
            pointsJoueur = 0;
        }

        /// <summary>
        /// Propriété pour accéder ou modifier les points du joueur.
        /// </summary>
        public int PointsJoueur
        {
            get { return pointsJoueur; }
            set { pointsJoueur = value; }
        }

        /// <summary>
        /// Méthode pour déplacer la raquette vers le haut ou le bas.
        /// Le déplacement est limité par les bords supérieur et inférieur de la fenêtre.
        /// </summary>
        public override void Deplacer()
        {
            // Vérifie si la direction est vers le haut ou vers le bas et si la raquette est dans les limites
            if ((directionVerticale == Direction.Haut && pic.Top > 24.2)
                || (directionVerticale == Direction.Bas && pic.Top < 420))
            {
                base.Deplacer(); // Appelle la méthode Deplacer de la classe parente
            }
        }

        /// <summary>
        /// Méthode pour ajuster la vitesse de la raquette.
        /// Remet la vitesse par défaut à 15.
        /// </summary>
        public override void AjusterVitesse()
        {
            Vitesse = 15;
        }
    }
}
