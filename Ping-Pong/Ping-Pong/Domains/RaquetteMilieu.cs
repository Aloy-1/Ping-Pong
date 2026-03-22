using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong
{
    /// <summary>
    /// La classe RaquetteMilieu représente une raquette mobile servant d'obstacle au milieu du terrain.
    /// Elle hérite de la classe Raquette.
    /// </summary>
    public class RaquetteMilieu : Raquette
    {
        /// <summary>
        /// Constructeur de la classe RaquetteMilieu.
        /// Initialise les propriétés de la raquette (position, vitesse, direction).
        /// </summary>
        public RaquetteMilieu()
        {
            // Définir le rôle de la raquette comme "Obstacle"
            role = Role.obstacle;

            // Position horizontale initiale au centre du terrain
            pic.Left = 505;

            // Vitesse de déplacement
            vitesse = 10;

            // Direction de déplacement initiale (vers le bas)
            directionVerticale = Direction.Bas;
        }

        /// <summary>
        /// Méthode pour déplacer la raquette automatiquement de haut en bas.
        /// La raquette change de direction lorsqu'elle atteint les limites du terrain.
        /// </summary>
        public override void Deplacer()
        {
            // Si la raquette atteint la limite supérieure
            if (pic.Top <= 23) // Correction : Top <= moitié de la hauteur
            {
                // Réinitialise la position horizontale et change la direction vers le bas
                pic.Left = 505;
                directionVerticale = Direction.Bas;
            }

            // Si la raquette atteint la limite inférieure
            if (pic.Top >= 423) // Vérifie que la raquette est proche du bas
            {
                // Ajuste légèrement la position horizontale et change la direction vers le haut
                pic.Left = 510 - ((2) * (pic.Width));
                directionVerticale = Direction.Haut;
            }

            // Appelle la méthode Deplacer de la classe parent pour appliquer le déplacement
            base.Deplacer();
        }

        /// <summary>
        /// Méthode pour ajuster la vitesse de déplacement de la raquette.
        /// Remet la vitesse par défaut à 10.
        /// </summary>
        public override void AjusterVitesse()
        {
            Vitesse = 10;
        }
    }
}
