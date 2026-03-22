using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong
{
    /// <summary>
    /// La classe RaquetteOrdinateur représente une raquette contrôlée par l'IA.
    /// Elle adapte sa vitesse et sa direction en fonction de la position de la balle et du niveau de difficulté du jeu.
    /// </summary>
    public class RaquetteOrdinateur : Raquette
    {
        /// <summary>
        /// Points de l'ordinateur dans le jeu.
        /// </summary>
        private int pointsOrdinateur;

        /// <summary>
        /// Niveau de difficulté de l'ordinateur.
        /// 1 = Facile, 2 = Moyen, 3 = Difficile.
        /// </summary>
        private int niveauOrdinateur;

        /// <summary>
        /// Constructeur de la classe RaquetteOrdinateur.
        /// Initialise les propriétés de position, vitesse, points et niveau.
        /// </summary>
        public RaquetteOrdinateur()
        {
            // Rôle de la raquette défini comme "Ordinateur"
            role = Role.ordinateur;

            // Initialisation des paramètres par défaut
            vitesse = 7;
            pic.Top = 316; // Position verticale initiale
            pic.Left = 1024 - 2 * pic.Width - 77; // Position horizontale initiale
            pointsOrdinateur = 0; // Points initiaux
            niveauOrdinateur = 1; // Niveau initial
        }

        /// <summary>
        /// Propriété pour accéder ou modifier les points de l'ordinateur.
        /// </summary>
        public int PointsOrdinateur
        {
            get { return pointsOrdinateur; }
            set { pointsOrdinateur = value; }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier le niveau de difficulté de l'ordinateur.
        /// </summary>
        public int NiveauOrdinateur
        {
            get { return niveauOrdinateur; }
            set { niveauOrdinateur = value; }
        }

        /// <summary>
        /// Change la direction de déplacement de la raquette et ajuste sa précision en fonction de la position de la balle.
        /// </summary>
        /// <param name="balle">La balle actuelle dans le jeu.</param>
        public void ChangerDirectionEtPrecision(Balle balle)
        {
            // Détermine la direction verticale de la raquette en fonction de la position de la balle
            if (balle.pic.Top >= pic.Top)
            {
                directionVerticale = Direction.Bas;
            }
            else if (balle.pic.Top < pic.Top)
            {
                directionVerticale = Direction.Haut;
            }

            // Ajuste la précision et la vitesse en fonction de la distance à la balle
            Precison(balle);
        }

        /// <summary>
        /// Ajuste la précision et la vitesse de déplacement de la raquette en fonction de la distance à la balle.
        /// </summary>
        /// <param name="balle">La balle actuelle dans le jeu.</param>
        private void Precison(Balle balle)
        {
            // Calcul de la distance entre la raquette et la balle
            int distanceX = balle.pic.Left + 1 / 2 * balle.pic.Width - (pic.Left + 1 / 2 * pic.Width);
            int distanceY = balle.pic.Top + 1 / 2 * balle.pic.Height - (pic.Top + 1 / 2 * pic.Height);
            double distance = Math.Sqrt((distanceX * distanceX) + (distanceY * distanceY));

            // Ajuste la vitesse selon le niveau de difficulté de l'ordinateur
            if (NiveauOrdinateur == 2)
            {
                vitesse = 10 ; // Niveau moyen
            }
            else if (NiveauOrdinateur == 3)
            {
                vitesse = 15; // Niveau difficile
            }

            // Ajuste la direction et la vitesse en fonction de la distance
            if (distance <= 20 && distance >= 15)
            {
                directionVerticale = balle.DirectionVerticale;
                vitesse += 1;
            }
            else if (distance < 15 && distance >= 10)
            {
                directionVerticale = balle.DirectionVerticale;
                vitesse += 2;
            }
            else if (distance < 10 && distance >= 0)
            {
                directionVerticale = balle.DirectionVerticale;
                vitesse += 3;
            }

            // Si la balle se dirige vers la gauche et que la distance est grande, la raquette s'arrête
            if ((balle.DirectionHorizontale == Direction.Gauche) && (distance > 20))
            {
                directionVerticale = Direction.Aucune;
            }
        }

        /// <summary>
        /// Réinitialise la vitesse de la raquette à sa valeur par défaut (7).
        /// </summary>
        public override void AjusterVitesse()
        {
            Vitesse = 7;
        }
    }
}
