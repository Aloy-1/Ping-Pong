using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ping_Pong.Domains
{
    // Classe abstraite représentant les entités du jeu (par exemple, une balle ou une raquette)
    public abstract class Entites
    {
        // PictureBox pour représenter visuellement l'entité sur l'interface utilisateur
        public PictureBox pic;

        // Direction horizontale et verticale de déplacement de l'entité
        protected Direction directionHorizontale;
        protected Direction directionVerticale;

        // Vitesse de déplacement de l'entité
        protected int vitesse;

        /// <summary>
        ///  Constructeur par défaut de la classe Entites
        /// </summary>
        protected Entites()
        {
            pic = new PictureBox();
            // Configuration par défaut de la taille de l'entité
            // pic.SizeMode = PictureBoxSizeMode.StretchImage; // Option pour redimensionner l'image (commentée)
            pic.Width = 15;  // Largeur par défaut
            pic.Height = 60; // Hauteur par défaut
        }

        // Propriétés pour accéder et modifier les directions et la vitesse de l'entité
        public Direction DirectionVerticale
        {
            get { return directionVerticale; }
            set { directionVerticale = value; }
        }

        public Direction DirectionHorizontale
        {
            get { return directionHorizontale; }
            set { directionHorizontale = value; }
        }

        public int Vitesse
        {
            get { return vitesse; }
            set { vitesse = value; }
        }

        /// <summary>
        /// Méthode virtuelle pour déplacer l'entité selon sa direction et sa vitesse
        /// </summary>
        public virtual void Deplacer()
        {
            // Gestion du déplacement horizontal
            switch (directionHorizontale)
            {
                case Direction.Aucune:
                    break; // Pas de déplacement horizontal
                case Direction.Droite:
                    // Vérifie que l'entité ne dépasse pas la limite droite
                    if (pic.Left < 1024 - pic.Width * 2)
                        pic.Left += vitesse;
                    break;
                case Direction.Gauche:
                    // Vérifie que l'entité ne dépasse pas la limite gauche
                    if (pic.Left > 0)
                        pic.Left -= vitesse;
                    break;
                default:
                    break;
            }

            // Gestion du déplacement vertical
            switch (directionVerticale)
            {
                case Direction.Aucune:
                    break; // Pas de déplacement vertical
                case Direction.Haut:
                    // Vérifie que l'entité ne dépasse pas la limite supérieure
                    if (pic.Top > 22)
                        pic.Top -= vitesse;
                    break;
                case Direction.Bas:
                    // Vérifie que l'entité ne dépasse pas la limite inférieure
                    if (pic.Top < 490)
                        pic.Top += vitesse;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Méthode pour vérifier si l'entité entre en collision avec une autre entité
        /// </summary>
        /// <param name="autreEntites"></param>
        /// <returns></returns>
        public virtual bool VerifierCollision(Entites autreEntites)
        {
            // Vérifie si les zones (Bounds) des deux entités se chevauchent
            if (pic.Bounds.IntersectsWith(autreEntites.pic.Bounds))
                autreEntites.vitesse = 0; // Arrête l'autre entité en cas de collision
            return pic.Bounds.IntersectsWith(autreEntites.pic.Bounds);
        }

        /// <summary>
        /// Méthode pour repositionner l'entité à une position donnée
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public virtual void Repositionner(double x, double y)
        {
            pic.Left = (int)x; // Position horizontale
            pic.Top = (int)y;  // Position verticale
        }

        /// <summary>
        /// Méthode pour ajuster la vitesse de l'entité (ici, remise à zéro)
        /// </summary>
        public virtual void AjusterVitesse()
        {
            Vitesse = 0;
        }
    }
}
