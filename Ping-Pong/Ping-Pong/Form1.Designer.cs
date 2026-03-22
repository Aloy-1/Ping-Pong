namespace Ping_Pong
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            timerAction = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            labelJoueur = new Label();
            labelNiveau = new Label();
            labelOrdinateur = new Label();
            timerReaction = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // timerAction
            // 
            timerAction.Interval = 15;
            timerAction.Tick += TimerAction_Tick;
            // 
            // label1
            // 
            label1.BackColor = Color.Maroon;
            label1.Location = new Point(0, 505);
            label1.Name = "label1";
            label1.Size = new Size(1000, 77);
            label1.TabIndex = 0;
            // 
            // labelJoueur
            // 
            labelJoueur.BackColor = Color.Lime;
            labelJoueur.Location = new Point(0, 542);
            labelJoueur.Name = "labelJoueur";
            labelJoueur.Size = new Size(157, 30);
            labelJoueur.TabIndex = 1;
            // 
            // labelNiveau
            // 
            labelNiveau.BackColor = Color.Red;
            labelNiveau.Location = new Point(423, 542);
            labelNiveau.Name = "labelNiveau";
            labelNiveau.Size = new Size(157, 30);
            labelNiveau.TabIndex = 2;
            // 
            // labelOrdinateur
            // 
            labelOrdinateur.BackColor = Color.Yellow;
            labelOrdinateur.Location = new Point(843, 542);
            labelOrdinateur.Name = "labelOrdinateur";
            labelOrdinateur.Size = new Size(157, 30);
            labelOrdinateur.TabIndex = 3;
            // 
            // timerReaction
            // 
            timerReaction.Interval = 75;
            timerReaction.Tick += TimerReaction_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1001, 572);
            Controls.Add(labelOrdinateur);
            Controls.Add(labelNiveau);
            Controls.Add(labelJoueur);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown_1;
            KeyUp += Form1_KeyUp;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer timerAction;
        private Label label1;
        private Label labelJoueur;
        private Label labelNiveau;
        private Label labelOrdinateur;
        private System.Windows.Forms.Timer timerReaction;
    }
}
