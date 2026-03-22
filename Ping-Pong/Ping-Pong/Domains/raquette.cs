using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong
{
    /// <summary>
    /// La classe Raquette hérite de la classe Entites et représente une raquette dans le jeu.
    /// Elle peut avoir différents rôles (Participant, Obstacle, Ordinateur).
    /// </summary>
    public class Raquette : Entites
    {
        /// <summary>
        /// Rôle de la raquette dans le jeu.
        /// Peut être Participant, Obstacle ou Ordinateur.
        /// </summary>
        public Role role;

        /// <summary>
        /// Constructeur de la classe Raquette.
        /// Initialise les directions à "Aucune" et la vitesse à 0.
        /// Configure l'image de la raquette en fonction de son rôle.
        /// </summary>
        public Raquette()
        {
            // Initialisation des directions et de la vitesse par défaut
            directionVerticale = Direction.Aucune;
            directionHorizontale = Direction.Aucune;
            vitesse = 0;

            // Configuration de l'image de la raquette en fonction de son rôle
            switch (role)
            {
                case Role.participant:
                    // TODO : Ajouter l'image de la raquette pour le participant
                    // pic.Image = Image.FromFile("participant.png");
                    break;

                case Role.obstacle:
                    // Chargement de l'image pour le rôle d'obstacle
                    pic.Image = Image.FromFile("bar.png");
                    break;

                case Role.ordinateur:
                    // TODO : Ajouter l'image de la raquette pour l'ordinateur
                    // pic.Image = Image.FromFile("ordinateur.png");
                    break;
            }
        }
    }
}
