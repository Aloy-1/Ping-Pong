using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong
{
    /// <summary>
    /// Classe représentant la balle dans le jeu.
    /// Elle gère le déplacement, les rebonds, et les collisions de la balle.
    /// </summary>
    public class Balle : Entites
    {
        /// <summary>
        /// Constructeur de la classe Balle. 
        /// Initialise la balle avec une taille, une position initiale, et une direction de déplacement.
        /// </summary>
        public Balle()
        {
            // Initialisation de la balle avec une taille de 15x15 et une position initiale.
            pic.Width = 15;
            pic.Height = 15;
            pic.Left = 300;
            pic.Top = 500;

            // Définition de la vitesse et de la direction initiale de la balle
            vitesse = 5;
            directionHorizontale = Direction.Droite;
            directionVerticale = Direction.Haut;
        }

        /// <summary>
        /// Déplace la balle en fonction de sa direction et gère les rebonds sur les bords de l'écran.
        /// </summary>
        public override void Deplacer()
        {
            // Gestion du rebond vertical lorsqu'on touche le haut ou le bas de l'écran.
            if (pic.Top >= 480 && directionVerticale == Direction.Bas)
            {
                directionVerticale = Direction.Haut;
            }
            else if (pic.Top <= 24 && directionVerticale == Direction.Haut)
            {
                directionVerticale = Direction.Bas;
            }

            // Gestion du rebond horizontal lorsqu'on touche la gauche ou la droite de l'écran.
            if (pic.Left <= 0 && directionHorizontale == Direction.Gauche)
            {
                directionHorizontale = Direction.Droite;
            }
            else if (pic.Left >= 1024 - pic.Width * 2 && directionHorizontale == Direction.Droite)
            {
                directionHorizontale = Direction.Gauche;
            }

            // Appel à la méthode de déplacement de la classe parente
            base.Deplacer();
        }

        /// <summary>
        /// Repositionne la balle à une nouvelle position donnée en X et Y.
        /// La direction horizontale est réinitialisée à "Droite" après le repositionnement.
        /// </summary>
        /// <param name="x">Nouvelle position horizontale (X).</param>
        /// <param name="y">Nouvelle position verticale (Y).</param>
        public override void Repositionner(double x, double y)
        {
            base.Repositionner(x, y);
            directionHorizontale = Direction.Droite;
        }

        /// <summary>
        /// Gère le rebond vertical de la balle en fonction de la position de l'autre entité.
        /// </summary>
        /// <param name="autreEntites">L'autre entité avec laquelle la balle peut rebondir.</param>
        public void RebondSelonLaVerticale(Entites autreEntites)
        {
            // Si la direction est vers le haut et qu'une collision est détectée, on inverse la direction verticale
            if (directionVerticale == Direction.Haut)
            {
                if (autreEntites.pic.Top + 0.5 * autreEntites.pic.Height <= pic.Top)
                    directionVerticale = Direction.Bas;
                else
                    directionVerticale = Direction.Haut;
            }
            else if (directionVerticale == Direction.Bas)
            {
                if (autreEntites.pic.Top + 0.5 * autreEntites.pic.Height <= pic.Top)
                    directionVerticale = Direction.Haut;
                else
                    directionVerticale = Direction.Bas;
            }
        }

        /// <summary>
        /// Gère le rebond horizontal de la balle en fonction de la position de l'autre entité.
        /// </summary>
        /// <param name="autreEntites">L'autre entité avec laquelle la balle peut rebondir.</param>
        public void RebondSelonLHorizontale(Entites autreEntites)
        {
            // Si la balle touche l'autre entité sur le côté gauche, on inverse la direction horizontale
            if (pic.Left >= autreEntites.pic.Left && (autreEntites.DirectionHorizontale == Direction.Aucune && directionHorizontale == Direction.Gauche))
            {
                directionHorizontale = Direction.Droite;
            }
            // Si la balle touche l'autre entité sur le côté droit, on inverse la direction horizontale
            else if ((pic.Left <= autreEntites.pic.Left) && (autreEntites.DirectionHorizontale == Direction.Aucune && directionHorizontale == Direction.Droite))
            {
                directionHorizontale = Direction.Gauche;
            }
        }

        /// <summary>
        /// Gère le rebond complet de la balle en fonction de l'autre entité (vertical et horizontal).
        /// </summary>
        /// <param name="autreEntites">L'autre entité avec laquelle la balle peut rebondir.</param>
        public void Rebond(Entites autreEntites)
        {
            // Appel des méthodes de rebond vertical et horizontal
            RebondSelonLaVerticale(autreEntites);
            RebondSelonLHorizontale(autreEntites);
        }

        /// <summary>
        /// Vérifie si une collision se produit avec une autre entité et effectue les actions nécessaires en cas de collision.
        /// </summary>
        /// <param name="autreEntites">L'autre entité avec laquelle la balle pourrait entrer en collision.</param>
        /// <returns>Retourne true si une collision est détectée, sinon false.</returns>
        public override bool VerifierCollision(Entites autreEntites)
        {
            // Si une collision est détectée avec l'entité
            if (base.VerifierCollision(autreEntites))
            {
                // Effectue le rebond en fonction de la collision
                Rebond(autreEntites);

                // Ajuste la vitesse de l'entité après collision
                autreEntites.AjusterVitesse();

                // Déplace la balle
                base.Deplacer();
                return true;   // Collision réussie
            }
            return false;  // Pas de collision
        }
    }
}
