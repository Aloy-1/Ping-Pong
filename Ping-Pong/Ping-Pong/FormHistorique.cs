using Ping_Pong.Repositories;
using Ping_Pong.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization.DataContracts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Org.BouncyCastle.Utilities.IO;
using Ping_Pong.Domains;

namespace Ping_Pong
{
    /// <summary>
    /// Formulaire affichant l'historique des parties d'un joueur ou de toutes les parties.
    /// Permet d'afficher, de filtrer et de gérer l'affichage des résultats des parties dans un DataGridView.
    /// </summary>
    public partial class FormHistorique : Form
    {
        private IData data = new DataMemoire(); // Instance pour l'accès aux données
        private PartieService dataPartie; // Service pour gérer les parties
        private bool afficherToutesLesParties; // Indicateur pour afficher toutes les parties ou seulement celles d'un joueur


        /// <summary>
        /// Identifiant du joueur sélectionné pour afficher ses parties dans l'historique.
        /// </summary>
        public int IdSelectionne { get; set; }

        /// <summary>
        /// Indicateur qui détermine si toutes les parties doivent être affichées ou seulement celles du joueur sélectionné.
        /// </summary>
        public bool AfficherToutesLesParties { get { return afficherToutesLesParties; } set { afficherToutesLesParties = value; } }

        /// <summary>
        /// Constructeur de la fenêtre FormHistorique.
        /// Initialise le service PartieService et les composants de l'interface utilisateur.
        /// </summary>
        public FormHistorique()
        {
            dataPartie = new PartieService(data); // Initialisation du service de gestion des parties
            InitializeComponent(); // Initialisation des composants de l'interface graphique
        }

        /// <summary>
        /// Rafraîchit le DataGridView avec les parties, soit toutes les parties, soit celles d'un joueur spécifique.
        /// </summary>
        /// <param name="idJoueur">Identifiant du joueur dont on souhaite afficher les parties.</param>
        private void RafraichirDataGridView(int idJoueur)
        {
            if (afficherToutesLesParties == true)
            {
                // Obtenir la liste de toutes les Parties
                List<Partie> listePartie = dataPartie.ObtenirTous();

                // Charger les parties dans le DataGridView
                dataGridViewParties.Rows.Clear(); // Effacer les lignes existantes
                foreach (Partie partie in listePartie)
                {
                    // Ajouter les données de chaque partie sous forme de tableau
                    string[] tableau = new string[] { partie.Id.ToString(), partie.IdJoueur.ToString(), partie.Niveau.ToString(), partie.Score };
                    dataGridViewParties.Rows.Add(tableau); // Ajouter chaque ligne au DataGridView
                }
            }
            else
            {
                // Obtenir la liste des Parties jouées par un joueur spécifique
                List<Partie> listePartie = dataPartie.ObtenirPartiesJoueur(idJoueur);

                // Charger les parties dans le DataGridView
                dataGridViewParties.Rows.Clear(); // Effacer les lignes existantes
                foreach (Partie partie in listePartie)
                {
                    // Ajouter les données de chaque partie sous forme de tableau
                    string[] tableau = new string[] { partie.Id.ToString(), partie.IdJoueur.ToString(), partie.Niveau.ToString(), partie.Score };
                    dataGridViewParties.Rows.Add(tableau); // Ajouter chaque ligne au DataGridView
                }
            }
        }

        /// <summary>
        /// Événement de chargement de la fenêtre FormHistorique.
        /// Rafraîchit le DataGridView pour afficher les parties du joueur sélectionné.
        /// </summary>
        /// <param name="sender">Objet qui a généré l'événement.</param>
        /// <param name="e">Données de l'événement.</param>
        private void FormHistorique_Load(object sender, EventArgs e)
        {
            // Appel de la méthode pour rafraîchir les parties à afficher au moment du chargement de la fenêtre
            RafraichirDataGridView(IdSelectionne);
        }
    }
}
