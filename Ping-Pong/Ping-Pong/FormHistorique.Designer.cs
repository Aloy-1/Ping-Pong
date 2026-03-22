namespace Ping_Pong
{
    partial class FormHistorique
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
            dataGridViewParties = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            IdJoueur = new DataGridViewTextBoxColumn();
            Niveau = new DataGridViewTextBoxColumn();
            Score = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewParties).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewParties
            // 
            dataGridViewParties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewParties.Columns.AddRange(new DataGridViewColumn[] { Id, IdJoueur, Niveau, Score });
            dataGridViewParties.Location = new Point(12, 12);
            dataGridViewParties.Name = "dataGridViewParties";
            dataGridViewParties.Size = new Size(444, 433);
            dataGridViewParties.TabIndex = 0;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // IdJoueur
            // 
            IdJoueur.HeaderText = "IdJoueur";
            IdJoueur.Name = "IdJoueur";
            // 
            // Niveau
            // 
            Niveau.HeaderText = "Niveau";
            Niveau.Name = "Niveau";
            // 
            // Score
            // 
            Score.HeaderText = "Score";
            Score.Name = "Score";
            // 
            // FormHistorique
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 450);
            Controls.Add(dataGridViewParties);
            Name = "FormHistorique";
            Text = "FomHistorique";
            Load += FormHistorique_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewParties).EndInit();
            ResumeLayout(false);
        }

        #endregion




        private DataGridView dataGridViewParties;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn IdJoueur;
        private DataGridViewTextBoxColumn Niveau;
        private DataGridViewTextBoxColumn Score;
    }
}