namespace Ping_Pong
{
    partial class FormAffichageJoueur
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnHistoriqueJoueur = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            btnHistorique = new Button();
            btnCommencer = new Button();
            dataGridViewJoueurs = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Nom = new DataGridViewTextBoxColumn();
            Pseudonyme = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewJoueurs).BeginInit();
            SuspendLayout();
            // 
            // btnHistoriqueJoueur
            // 
            btnHistoriqueJoueur.Location = new Point(336, 424);
            btnHistoriqueJoueur.Name = "btnHistoriqueJoueur";
            btnHistoriqueJoueur.Size = new Size(212, 23);
            btnHistoriqueJoueur.TabIndex = 0;
            btnHistoriqueJoueur.Text = "Historique de(s) partie(s) du joueur sélectionné";
            btnHistoriqueJoueur.UseVisualStyleBackColor = true;
            btnHistoriqueJoueur.Click += btnHistoriqueJoueur_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(174, 424);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(75, 23);
            btnSupprimer.TabIndex = 1;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(93, 424);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(75, 23);
            btnModifier.TabIndex = 2;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(12, 424);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(75, 23);
            btnAjouter.TabIndex = 3;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnHistorique
            // 
            btnHistorique.Location = new Point(255, 424);
            btnHistorique.Name = "btnHistorique";
            btnHistorique.Size = new Size(75, 23);
            btnHistorique.TabIndex = 4;
            btnHistorique.Text = "Historique";
            btnHistorique.UseVisualStyleBackColor = true;
            btnHistorique.Click += btnHistorique_Click;
            // 
            // btnCommencer
            // 
            btnCommencer.Location = new Point(554, 424);
            btnCommencer.Name = "btnCommencer";
            btnCommencer.Size = new Size(113, 23);
            btnCommencer.TabIndex = 5;
            btnCommencer.Text = "Commencer";
            btnCommencer.UseVisualStyleBackColor = true;
            btnCommencer.Click += btnCommencer_Click;
            // 
            // dataGridViewJoueurs
            // 
            dataGridViewJoueurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewJoueurs.Columns.AddRange(new DataGridViewColumn[] { Id, Nom, Pseudonyme });
            dataGridViewJoueurs.Location = new Point(12, 12);
            dataGridViewJoueurs.Name = "dataGridViewJoueurs";
            dataGridViewJoueurs.Size = new Size(652, 406);
            dataGridViewJoueurs.TabIndex = 6;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // Nom
            // 
            Nom.HeaderText = "Nom";
            Nom.Name = "Nom";
            // 
            // Pseudonyme
            // 
            Pseudonyme.HeaderText = "Pseudonyme";
            Pseudonyme.Name = "Pseudonyme";
            // 
            // FormAffichageJoueur
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(676, 450);
            Controls.Add(dataGridViewJoueurs);
            Controls.Add(btnCommencer);
            Controls.Add(btnHistorique);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(btnSupprimer);
            Controls.Add(btnHistoriqueJoueur);
            Name = "FormAffichageJoueur";
            Text = "FormAffichageJoueur";
            Load += FormAffichageJoueur_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewJoueurs).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Nom;
        private DataGridViewTextBoxColumn Pseudonyme;
        private Button btnHistoriqueJoueur;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnAjouter;
        private Button btnHistorique;
        private Button btnCommencer;
        private DataGridView dataGridViewJoueurs;
    }
}