using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Ping_Pong.Domains;
using Ping_Pong.Repositories;
using Ping_Pong.Services;

namespace Ping_Pong
{
    /// <summary>
    /// Formulaire principal du jeu Ping Pong, gère la logique du jeu et l'interaction avec l'utilisateur.
    /// </summary>
    public partial class Form1 : Form
    {
        // Déclaration des variables pour les entités du jeu
        private RaquetteJoueur raquetteJoueur;  // Raquette du joueur
        private RaquetteMilieu raquetteObstacle; // Raquette d'obstacle au milieu du terrain
        private RaquetteOrdinateur raquetteOrdinateur; // Raquette de l'ordinateur
        private Balle balle;  // Balle du jeu
        private int niveau = 1; // Niveau actuel du jeu
        private List<Entites> liste = [];  // Liste des entités (raquettes, balle, etc.)
        private bool niveauChange = false; // Indicateur pour savoir si le niveau a changé
        private bool pointChange = false; // Indicateur pour savoir si un point a été marqué
        private bool estTermine = false; // Indicateur pour savoir si la partie est terminée
        private bool messageAffiche = false; // Indicateur pour empêcher l'affichage de plusieurs messages à la fois
        private int idJoueurEnCours; // L'ID du joueur qui a une partie en cours
        private IData typeData; // Le type d'accès aux données
        private int cap = 0;  // Compteur pour gérer la vitesse de la balle
        private int vitessePrecedente;  // Variable pour stocker la vitesse de la balle avant modification

        /// <summary>
        /// Constructeur du formulaire, initialise les entités du jeu.
        /// </summary>
        public Form1(int id, IData type)
        {
            InitializeComponent();  // Initialise les composants graphiques du formulaire

            // Initialisation des objets du jeu et ajout à la liste des entités
            raquetteObstacle = new RaquetteMilieu();
            liste.Add(raquetteObstacle);  // Ajoute la raquette d'obstacle à la liste
            balle = new Balle();
            liste.Add(balle);  // Ajoute la balle à la liste
            raquetteOrdinateur = new RaquetteOrdinateur();
            liste.Add(raquetteOrdinateur);  // Ajoute la raquette de l'ordinateur à la liste
            raquetteJoueur = new RaquetteJoueur();  // Crée la raquette du joueur
            idJoueurEnCours = id; // assigner l'ID recu en paramètre à l'ID du joueur en cours.
            typeData = type; // assigner le type d'accès aux données recu en paramètre.
        }

        /// <summary>
        /// Événement déclenché lors du chargement du formulaire. Initialise les composants graphiques.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Ajoute les contrôles graphiques au formulaire (les images des raquettes et de la balle)
            Controls.Add(raquetteObstacle.pic);
            Controls.Add(balle.pic);
            Controls.Add(raquetteOrdinateur.pic);
            Controls.Add(raquetteJoueur.pic);

            // Démarre le timer pour la réaction
            timerReaction.Start();
        }

        /// <summary>
        /// Événement déclenché à chaque tick du timer de réaction. Démarre le jeu après le message initial.
        /// </summary>
        private void TimerReaction_Tick(object sender, EventArgs e)
        {
            if (!messageAffiche)
            {
                timerAction.Start();  // Lance le timer d'action si aucun message n'est actuellement affiché
            }
        }

        /// <summary>
        /// Événement déclenché à chaque tick du timer d'action. Gère le déplacement des entités et les collisions.
        /// </summary>
        private void TimerAction_Tick(object sender, EventArgs e)
        {
            if (estTermine)
            {
                var partie = new Partie
                {
                    IdJoueur = idJoueurEnCours,
                    Niveau = niveau,
                    Score = raquetteJoueur.PointsJoueur.ToString() + " - " + raquetteOrdinateur.PointsOrdinateur.ToString()
                };
                var service = new PartieService(typeData);
                service.Sauvegarder(partie); // si le jeu est terminé, sauvegarder la partie jouée.
                return;  // Si le jeu est terminé, arrêter l'exécution.
            }

            // Déplace chaque entité dans la liste
            foreach (var item in liste)
            {
                if (item != null)
                {
                    item.Deplacer();  // Déplace l'entité

                    // Si l'élément n'est pas une balle, vérifie les collisions avec la balle
                    if (item is not Balle)
                    {
                        balle.VerifierCollision(item);  // Vérifie la collision de la balle avec l'entité
                    }

                    // Si l'élément est la raquette de l'ordinateur, change sa direction et précision
                    if (item is RaquetteOrdinateur)
                    {
                        raquetteOrdinateur.ChangerDirectionEtPrecision(balle);
                    }
                }
            }

            // Déplace la raquette du joueur et la balle
            raquetteJoueur.Deplacer();
            balle.Deplacer();

            // Vérifie la collision entre la balle et la raquette du joueur
            balle.VerifierCollision(raquetteJoueur);

            // Met à jour le niveau en fonction des points
            niveau = ChangementNiveau(niveau);
            if (niveauChange)
            {
                MiseAJourNiveau();  // Met à jour le niveau si nécessaire
            }

            // Gère l'attribution des points et la réinitialisation de la balle si un point a été marqué
            Point();
            if (pointChange)
            {
                // Réinitialise la position de la balle après un point marqué
                balle.Repositionner(raquetteJoueur.pic.Left + raquetteJoueur.pic.Width + 2, raquetteJoueur.pic.Top + (0.5 * raquetteJoueur.pic.Height) - (0.5 * balle.pic.Height));
                vitessePrecedente = balle.Vitesse;
                balle.Vitesse = 0;  // Met la vitesse de la balle à zéro temporairement

                // Augmente le compteur "cap" jusqu'à 20
                while (cap < 20)
                {
                    cap++;
                }

                balle.Vitesse = vitessePrecedente;  // Restaure la vitesse de la balle
                pointChange = false;  // Réinitialise l'indicateur de changement de point
            }

            // Affiche les messages de fin de partie si nécessaire
            MessageAfficher();
        }

        /// <summary>
        /// Met à jour les paramètres du niveau (positions des raquettes, du ballon, etc.) lorsque le niveau change.
        /// </summary>
        private void MiseAJourNiveau()
        {
            // Repositionne les éléments en fonction du niveau
            raquetteOrdinateur.Repositionner(1024 - 2 * raquetteOrdinateur.pic.Width - 77, 316);
            raquetteJoueur.Repositionner(73, 250);
            balle.Repositionner(raquetteJoueur.pic.Left + raquetteJoueur.pic.Width, raquetteJoueur.pic.Height + raquetteJoueur.pic.Height);

            // Met à jour l'affichage du niveau et des scores
            labelNiveau.Text = "Niveau : " + niveau.ToString();
            raquetteJoueur.PointsJoueur = 0;  // Réinitialise les points du joueur
            labelJoueur.Text = "Joueur : " + 0.ToString();
            raquetteOrdinateur.PointsOrdinateur = 0;  // Réinitialise les points de l'ordinateur
            labelOrdinateur.Text = "Ordinateur : " + 0.ToString();
            raquetteOrdinateur.NiveauOrdinateur += 1;  // Augmente le niveau de l'ordinateur
            niveauChange = false;  // Réinitialise l'indicateur de changement de niveau
        }

        /// <summary>
        /// Change le niveau en fonction des points du joueur.
        /// </summary>
        private int ChangementNiveau(int niveau)
        {
            // Si le joueur a marqué assez de points, augmente le niveau
            if (niveau == 1 && raquetteJoueur.PointsJoueur == 5)
            {
                niveau++;
                niveauChange = true;  // Indique qu'un changement de niveau a eu lieu
            }
            if (niveau == 2 && raquetteJoueur.PointsJoueur == 3)
            {
                niveau++;
                niveauChange = true;
            }
            return niveau;
        }

        /// <summary>
        /// Gère l'attribution des points lorsqu'une balle dépasse la raquette adverse.
        /// </summary>
        private void Point()
        {
            // Vérifie si la balle dépasse la raquette de l'ordinateur
            if (balle.pic.Left + 0.5 * balle.pic.Width > 1024 - 2 * balle.pic.Width - 77)
            {
                raquetteJoueur.PointsJoueur += 1;  // Le joueur marque un point
                pointChange = true;  // Indique qu'un point a été marqué
            }

            // Vérifie si la balle dépasse la raquette du joueur
            if (balle.pic.Left + 0.5 * balle.pic.Width < 73)
            {
                raquetteOrdinateur.PointsOrdinateur += 1;  // L'ordinateur marque un point
                pointChange = true;
            }

            // Met à jour les affichages des scores et du niveau
            labelJoueur.Text = "Joueur : " + raquetteJoueur.PointsJoueur.ToString();
            labelOrdinateur.Text = "Ordinateur : " + raquetteOrdinateur.PointsOrdinateur.ToString();
            labelNiveau.Text = "Niveau : " + niveau.ToString();
        }

        /// <summary>
        /// Affiche les messages de fin de jeu et gère la terminaison du jeu.
        /// </summary>
        private void MessageAfficher()
        {
            // Affiche des messages de fin de partie selon les conditions de victoire ou défaite
            if (niveau == 1 && raquetteJoueur.PointsJoueur < 5 && raquetteOrdinateur.PointsOrdinateur == 5)
            {
                estTermine = true;
                messageAffiche = true;
                MessageBox.Show("Première partie terminée, vous avez perdu !");
                messageAffiche = false;
            }
            else if (niveau == 1 && raquetteJoueur.PointsJoueur == 5)
            {
                messageAffiche = true;
                timerAction.Stop();  // Arrête le timer d'action
                MessageBox.Show("Première partie terminée, Félicitations vous avez gagné ! Vous passez au Niveau 2");
                messageAffiche = false;
            }
            else if (niveau == 2 && raquetteJoueur.PointsJoueur < 3 && raquetteOrdinateur.PointsOrdinateur == 3)
            {
                estTermine = true;
                messageAffiche = true;
                MessageBox.Show("Deuxième partie terminée, vous avez perdu !");
                messageAffiche = false;
            }
            else if (niveau == 2 && raquetteJoueur.PointsJoueur == 3)
            {
                messageAffiche = true;
                timerAction.Stop();
                MessageBox.Show("Deuxième partie terminée, Félicitations vous avez gagné ! Vous passez au Niveau 3");
                messageAffiche = false;
            }
            else if (niveau == 3 && raquetteJoueur.PointsJoueur < 2 && raquetteOrdinateur.PointsOrdinateur == 2)
            {
                estTermine = true;
                messageAffiche = true;
                MessageBox.Show("Troisième partie terminée, vous avez perdu !");
                messageAffiche = false;
            }
            else if (niveau == 3 && raquetteJoueur.PointsJoueur == 2)
            {
                estTermine = true;
                messageAffiche = true;
                MessageBox.Show("Troisième partie terminée, Félicitations vous avez gagné !");
                messageAffiche = false;
            }
        }

        /// <summary>
        /// Gère les mouvements de la raquette du joueur lorsqu'une touche est enfoncée.
        /// </summary>
        private void Form1_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (raquetteJoueur is null)
                return;
            switch (e.KeyCode)
            {
                case Keys.Up:
                    raquetteJoueur.DirectionVerticale = Direction.Haut;  // Déplace la raquette vers le haut
                    raquetteJoueur.DirectionHorizontale = Direction.Aucune;
                    break;
                case Keys.Down:
                    raquetteJoueur.DirectionVerticale = Direction.Bas;  // Déplace la raquette vers le bas
                    raquetteJoueur.DirectionHorizontale = Direction.Aucune;
                    break;
            }
        }

        /// <summary>
        /// Arrête le mouvement de la raquette du joueur lorsque la touche est relâchée.
        /// </summary>
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (raquetteJoueur is null)
                return;
            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (raquetteJoueur.DirectionVerticale == Direction.Haut)
                    {
                        raquetteJoueur.DirectionVerticale = Direction.Aucune;  // Arrête le mouvement vers le haut
                    }
                    break;
                case Keys.Down:
                    if (raquetteJoueur.DirectionVerticale == Direction.Bas)
                    {
                        raquetteJoueur.DirectionVerticale = Direction.Aucune;  // Arrête le mouvement vers le bas
                    }
                    break;
            }
        }

    }
}
