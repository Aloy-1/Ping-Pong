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
using Ping_Pong.Services;
using Ping_Pong.Repositories;
using Ping_Pong.Domains;

namespace Ping_Pong
{
    /// <summary>
    /// Formulaire permettant d'ajouter ou de modifier un joueur.
    /// Il permet d'afficher un joueur existant ou d'ajouter un nouveau joueur via une interface graphique.
    /// </summary>
    public partial class FormEditerJoueur : Form
    {
        private IData data = new DataMemoire();
        private JoueurService dataJoueur;

        private Joueur joueurEnCours;
        private bool modeAjout = true;
        private bool valide = true;

        /// <summary>
        /// Constructeur du formulaire FormEditerJoueur.
        /// Initialise le formulaire pour ajouter un joueur ou modifier un joueur existant.
        /// </summary>
        /// <param name="ajout">Indique si on est en mode ajout (par défaut true).</param>
        /// <param name="idJoueur">L'ID du joueur à modifier (0 si on est en mode ajout).</param>
        public FormEditerJoueur(bool ajout = true, int idJoueur = 0)
        {
            dataJoueur = new JoueurService(data);

            InitializeComponent();

            // On ne peut pas avoir un joueur null si on est en ajout.
            if (!ajout && idJoueur == 0)
                throw new ArgumentException();

            modeAjout = ajout;

            // Instancier un nouveau joueur ou obtenir celui passé en paramètre.
            if (idJoueur == 0)
                joueurEnCours = new Joueur();
            else
                joueurEnCours = dataJoueur.ObtenirJoueur(idJoueur);
        }

        /// <summary>
        /// Méthode appelée au chargement du formulaire pour remplir les champs avec les données du joueur.
        /// </summary>
        private void FormEditerJoueur_Load(object sender, EventArgs e)
        {
            // Alimenter les TextBox.
            // Si on reçoit un joueur à modifier, il faut permettre à l'utilisateur de voir les données actuelles du joueur.
            // Si on a un nouveau joueur, alors on affectera les valeurs vides aux TextBox.
            txtId.Text = joueurEnCours.Id.ToString();
            txtNom.Text = joueurEnCours.Nom;
            txtPseudonyme.Text = joueurEnCours.Pseudonyme;
        }

        /// <summary>
        /// Méthode appelée lorsque l'utilisateur clique sur le bouton de sauvegarde pour enregistrer un joueur.
        /// Valide les données saisies et sauvegarde le joueur.
        /// </summary>
        private void Sauvegarder_Click(object sender, EventArgs e)
        {
            // Affecter les variables du joueur par les valeurs des TextBox.
            // Le but est que les valeurs saisies par l'utilisateur se retrouvent dans notre instance du joueur.

            if (!modeAjout)
            {
                int id = 0;
                if (int.TryParse(txtId.Text, out id))
                    joueurEnCours.Id = id;
                else
                    listBoxErreurs.Items.Add("L'identifiant doit être un nombre entier.");
            }

            joueurEnCours.Nom = txtNom.Text;
            joueurEnCours.Pseudonyme = txtPseudonyme.Text;

            // Effacer le contenu de la listBox contenant les erreurs
            listBoxErreurs.Items.Clear();

            // Valider le joueur et récupérer les messages d'erreur.
            List<string> listeErreur = joueurEnCours.Validation();
            foreach (string erreur in listeErreur)
            {
                listBoxErreurs.Items.Add(erreur);
            }

            // Mettre à jour la variable « valide »
            valide = listeErreur.Count == 0;

            // S'il n'y a aucune erreur, sauvegarder le joueur et fermer le formulaire.
            if (valide)
            {
                if (modeAjout)
                {
                    joueurEnCours.EstNouveau = true;
                    dataJoueur.Sauvegarder(joueurEnCours);
                }
                else
                {
                    joueurEnCours.EstNouveau = false;
                    dataJoueur.Sauvegarder(joueurEnCours);
                }

                Close();
            }
        }

        /// <summary>
        /// Méthode appelée lorsque l'utilisateur clique sur le bouton annuler pour fermer le formulaire sans sauvegarder.
        /// </summary>
        private void Annuler_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
