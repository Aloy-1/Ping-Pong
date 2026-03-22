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
using Ping_Pong.Domains;
using Ping_Pong.Repositories;
using Ping_Pong.Services;

namespace Ping_Pong
{
    /// <summary>
    /// Formulaire principal pour l'affichage des joueurs.
    /// Permet d'afficher, ajouter, modifier, supprimer et visualiser l'historique des joueurs.
    /// </summary>
    public partial class FormAffichageJoueur : Form
    {
        private IData data = new DataMemoire();
        private JoueurService dataJoueur;

        /// <summary>
        /// Indicateur qui permet de récupérer le type d'accès aux données utilisé.
        /// </summary>
        public IData Data { get { return data; } }

        /// <summary>
        /// Constructeur par défaut du formulaire.
        /// </summary>
        public FormAffichageJoueur()
        {
            dataJoueur = new JoueurService(data);
            InitializeComponent();
        }

        /// <summary>
        /// Rafraîchit les données affichées dans le DataGridView avec la liste des joueurs.
        /// </summary>
        private void RafraichirDataGridView()
        {
            // Obtenir la liste de contacts
            List<Joueur> listeJoueur = dataJoueur.ObtenirTous();

            // Charger les contacts dans le DtaGridView
            dataGridViewJoueurs.Rows.Clear();
            foreach (Joueur joueur in listeJoueur)
            {
                string[] tableau = new string[] { joueur.Id.ToString(), joueur.Nom, joueur.Pseudonyme };
                dataGridViewJoueurs.Rows.Add(tableau);
            }
        }

        /// <summary>
        /// Événement déclenché lors du chargement du formulaire.
        /// Il rafraîchit les données à afficher.
        /// </summary>
        private void FormAffichageJoueur_Load(object sender, EventArgs e)
        {
            RafraichirDataGridView();
        }

        /// <summary>
        /// Ouvre le formulaire d'édition pour ajouter un nouveau joueur.
        /// </summary>
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            // Construire le 2e formulaire
            using (FormEditerJoueur form = new FormEditerJoueur())
            {
                // Afficher le formulaire
                form.ShowDialog();

                // Actualisation à l'écran
                RafraichirDataGridView();
            }
        }

        /// <summary>
        /// Ouvre le formulaire d'édition pour modifier un joueur existant.
        /// </summary>
        private void btnModifier_Click(object sender, EventArgs e)
        {
            // Si aucun item n'est sélectionné dans la DataGridView, afficher un message et quitter la méthode.
            if (dataGridViewJoueurs.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Veuillez sélectionner un joueur !!!");
                return;
            }

            // Si la ligne sélectionnée ne contient aucune information, afficher un message et quitter la méthode.
            if ((string)dataGridViewJoueurs.SelectedRows[0].Cells[0].Value is null)
            {
                MessageBox.Show("Veuillez sélectionner un joueur !!!");
                return;
            }

            // Trouver l'identifiant de l'item sélectionné dans le DataGridView
            var ligneSelectionnee = dataGridViewJoueurs.SelectedRows[0];
            int idSelectionne = int.Parse((string)ligneSelectionnee.Cells[0].Value);

            // Ouvrir le formulaire et passer le contact sélectionné en paramètre du constructeur
            using (FormEditerJoueur form = new FormEditerJoueur(false, idSelectionne))
            {
                // Afficher le formulaire
                form.ShowDialog();

                // Actualisation à l'écran
                RafraichirDataGridView();
            }
        }

        /// <summary>
        /// Supprime un joueur sélectionné de la liste.
        /// </summary>
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            // Si aucun item n'est sélectionné dans la DataGridView, quitter la méthode.
            if (dataGridViewJoueurs.SelectedRows.Count <= 0)
                return;

            // Si la ligne sélectionnée ne contient aucune information, afficher un message et quitter la méthode.
            if ((string)dataGridViewJoueurs.SelectedRows[0].Cells[0].Value is null)
            {
                MessageBox.Show("Veuillez sélectionner un joueur pour le supprimer!!!");
                return;
            }

            // Demander une confirmation
            DialogResult dialogResult = MessageBox.Show("Êtes-vous sûre de supprimer ce joueur ?", "Gérer les joueurs", MessageBoxButtons.YesNo);
            if (dialogResult != DialogResult.Yes)
                return;

            // Trouver l'identifiant de l'item sélectionné dans le DataGridView
            var ligneSelectionnee = dataGridViewJoueurs.SelectedRows[0];
            int idSelectionne = int.Parse((string)ligneSelectionnee.Cells[0].Value);

            // Sauvegarder la suppression du contact
            dataJoueur.Supprimer(idSelectionne);
        }

        /// <summary>
        /// Ouvre le formulaire d'historique des parties d'un joueur sélectionné.
        /// </summary>
        private void btnHistoriqueJoueur_Click(object sender, EventArgs e)
        {
            // Si aucun item n'est sélectionné dans la DataGridView, afficher un message et quitter la méthode.
            if (dataGridViewJoueurs.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Veuillez sélectionner un joueur !!!");
                return;
            }

            // Si la ligne sélectionnée ne contient aucune information, afficher un message et quitter la méthode.
            if ((string)dataGridViewJoueurs.SelectedRows[0].Cells[0].Value is null)
            {
                MessageBox.Show("Veuillez sélectionner un joueur !!!");
                return;
            }

            // Trouver l'identifiant de l'item sélectionné dans le DataGridView
            var ligneSelectionnee = dataGridViewJoueurs.SelectedRows[0];
            int idSelectionne = int.Parse((string)ligneSelectionnee.Cells[0].Value);

            // Ouvrir le formulaire d'historique des parties 
            using (FormHistorique form = new FormHistorique())
            {

                // Donner au formulaire l' Id du joueur sélectionné
                form.IdSelectionne = idSelectionne;

                // On ne veux pas afficher toutes les parties
                form.AfficherToutesLesParties = false;

                // Afficher le formulaire
                form.ShowDialog();

                // Actualisation à l'écran
                RafraichirDataGridView();
            }
        }

        /// <summary>
        /// Ouvre le formulaire d'historique de toutes les parties.
        /// </summary>
        private void btnHistorique_Click(object sender, EventArgs e)
        {
            // Ouvrir le formulaire d'historique des parties 
            using (FormHistorique form = new FormHistorique())
            {

                // On veux afficher toutes les parties
                 form.AfficherToutesLesParties = true;

                // Afficher le formulaire
                form.ShowDialog();

                // Actualisation à l'écran
                RafraichirDataGridView();
            }
        }

        /// <summary>
        /// Démarre une nouvelle partie avec un joueur sélectionné.
        /// </summary>
        private void btnCommencer_Click(object sender, EventArgs e)
        {
            // Si aucun item n'est sélectionné dans la DataGridView afficher un message et quitter la méthode.
            if (dataGridViewJoueurs.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Veuillez selectionner un joueur pour débuter une partie!!!");
                return;
            }

            // Si la ligne sélectionnée ne contient aucune information, afficher un message et quitter la méthode.
            if ((string)dataGridViewJoueurs.SelectedRows[0].Cells[0].Value is null)
            {
                MessageBox.Show("Veuillez sélectionner un joueur pour débuter une partie!!!");
                return;
            }

            // Trouver l'identifiant de l'item sélectionné dans le DataGridView
            var ligneSelectionnee = dataGridViewJoueurs.SelectedRows[0];
            int idSelectionne = int.Parse((string)ligneSelectionnee.Cells[0].Value);

            using (Form1 form = new Form1(idSelectionne, Data))
            {

                // Afficher le formulaire
                form.ShowDialog();

            }
        }
    }
}
