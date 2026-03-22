namespace Ping_Pong
{
    partial class FormEditerJoueur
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
            label1 = new Label();
            label2 = new Label();
            txtNom = new TextBox();
            txtPseudonyme = new TextBox();
            listBoxErreurs = new ListBox();
            Annuler = new Button();
            Sauvegarder = new Button();
            label3 = new Label();
            txtId = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(53, 62);
            label1.Name = "label1";
            label1.Size = new Size(76, 16);
            label1.TabIndex = 0;
            label1.Text = "Nom :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 98);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 1;
            label2.Text = "Pseudonyme :";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(109, 59);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(286, 23);
            txtNom.TabIndex = 2;
            // 
            // txtPseudonyme
            // 
            txtPseudonyme.Location = new Point(109, 95);
            txtPseudonyme.Name = "txtPseudonyme";
            txtPseudonyme.Size = new Size(286, 23);
            txtPseudonyme.TabIndex = 3;
            // 
            // listBoxErreurs
            // 
            listBoxErreurs.FormattingEnabled = true;
            listBoxErreurs.ItemHeight = 15;
            listBoxErreurs.Location = new Point(14, 154);
            listBoxErreurs.Name = "listBoxErreurs";
            listBoxErreurs.Size = new Size(383, 109);
            listBoxErreurs.TabIndex = 4;
            // 
            // Annuler
            // 
            Annuler.Location = new Point(322, 346);
            Annuler.Name = "Annuler";
            Annuler.Size = new Size(75, 23);
            Annuler.TabIndex = 5;
            Annuler.Text = "Annuler";
            Annuler.UseVisualStyleBackColor = true;
            Annuler.Click += Annuler_Click;
            // 
            // Sauvegarder
            // 
            Sauvegarder.Location = new Point(211, 346);
            Sauvegarder.Name = "Sauvegarder";
            Sauvegarder.Size = new Size(88, 23);
            Sauvegarder.TabIndex = 6;
            Sauvegarder.Text = "Sauvegarder";
            Sauvegarder.UseVisualStyleBackColor = true;
            Sauvegarder.Click += Sauvegarder_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 29);
            label3.Name = "label3";
            label3.Size = new Size(23, 15);
            label3.TabIndex = 7;
            label3.Text = "Id :";
            // 
            // txtId
            // 
            txtId.Location = new Point(109, 26);
            txtId.Name = "txtId";
            txtId.Size = new Size(286, 23);
            txtId.TabIndex = 8;
            // 
            // FormEditerJoueur
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(407, 377);
            Controls.Add(txtId);
            Controls.Add(label3);
            Controls.Add(Sauvegarder);
            Controls.Add(Annuler);
            Controls.Add(listBoxErreurs);
            Controls.Add(txtPseudonyme);
            Controls.Add(txtNom);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormEditerJoueur";
            Text = "FormEditerJoueur";
            Load += FormEditerJoueur_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNom;
        private TextBox txtPseudonyme;
        private ListBox listBoxErreurs;
        private Button Annuler;
        private Button Sauvegarder;
        private Label label3;
        private TextBox txtId;
    }
}