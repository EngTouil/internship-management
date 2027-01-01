namespace GestionStages
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            pnlCarte = new Carte();
            picLogo = new PictureBox();
            lblTitre = new Texte();
            lblSousTitre = new Texte();
            lblUtilisateur = new Texte();
            txtUtilisateur = new ChampTexte();
            lblMotDePasse = new Texte();
            txtMotDePasse = new ChampTexte();
            chkAfficher = new CaseACocher();
            lblMajuscules = new Texte();
            lblErreur = new Texte();
            btnConnexion = new BoutonRond();
            btnQuitter = new BoutonRond();
            lblPied = new Texte();
            tmrBlocage = new System.Windows.Forms.Timer(components);
            pnlCarte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            //
            // pnlCarte
            //
            pnlCarte.Controls.Add(picLogo);
            pnlCarte.Controls.Add(lblTitre);
            pnlCarte.Controls.Add(lblSousTitre);
            pnlCarte.Controls.Add(lblUtilisateur);
            pnlCarte.Controls.Add(txtUtilisateur);
            pnlCarte.Controls.Add(lblMotDePasse);
            pnlCarte.Controls.Add(txtMotDePasse);
            pnlCarte.Controls.Add(chkAfficher);
            pnlCarte.Controls.Add(lblMajuscules);
            pnlCarte.Controls.Add(lblErreur);
            pnlCarte.Controls.Add(btnConnexion);
            pnlCarte.Controls.Add(btnQuitter);
            pnlCarte.Controls.Add(lblPied);
            pnlCarte.Anchor = AnchorStyles.None;
            pnlCarte.Location = new Point(280, 61);
            pnlCarte.Size = new Size(440, 518);
            pnlCarte.TabIndex = 0;
            pnlCarte.Name = "pnlCarte";
            //
            // picLogo
            //
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(186, 26);
            picLogo.Size = new Size(68, 68);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;
            picLogo.Name = "picLogo";
            //
            // lblTitre
            //
            lblTitre.BackColor = Color.FromArgb(255, 255, 255);
            lblTitre.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitre.ForeColor = Color.FromArgb(11, 11, 12);
            lblTitre.Location = new Point(30, 100);
            lblTitre.Size = new Size(380, 42);
            lblTitre.Text = "Internship Management";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            lblTitre.Name = "lblTitre";
            //
            // lblSousTitre
            //
            lblSousTitre.BackColor = Color.FromArgb(255, 255, 255);
            lblSousTitre.Font = new Font("Segoe UI", 10F);
            lblSousTitre.ForeColor = Color.FromArgb(95, 95, 104);
            lblSousTitre.Location = new Point(30, 142);
            lblSousTitre.Size = new Size(380, 24);
            lblSousTitre.Text = "Log in to the application";
            lblSousTitre.TextAlign = ContentAlignment.MiddleCenter;
            lblSousTitre.Name = "lblSousTitre";
            //
            // lblUtilisateur
            //
            lblUtilisateur.BackColor = Color.FromArgb(255, 255, 255);
            lblUtilisateur.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUtilisateur.ForeColor = Color.FromArgb(95, 95, 104);
            lblUtilisateur.Location = new Point(40, 176);
            lblUtilisateur.Size = new Size(360, 24);
            lblUtilisateur.Text = "Username";
            lblUtilisateur.TextAlign = ContentAlignment.BottomLeft;
            lblUtilisateur.Name = "lblUtilisateur";
            //
            // txtUtilisateur
            //
            txtUtilisateur.Font = new Font("Segoe UI", 12F);
            txtUtilisateur.Location = new Point(40, 202);
            txtUtilisateur.MaxLength = 50;
            txtUtilisateur.Size = new Size(360, 38);
            txtUtilisateur.TabIndex = 0;
            txtUtilisateur.Name = "txtUtilisateur";
            //
            // lblMotDePasse
            //
            lblMotDePasse.BackColor = Color.FromArgb(255, 255, 255);
            lblMotDePasse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMotDePasse.ForeColor = Color.FromArgb(95, 95, 104);
            lblMotDePasse.Location = new Point(40, 248);
            lblMotDePasse.Size = new Size(360, 24);
            lblMotDePasse.Text = "Password";
            lblMotDePasse.TextAlign = ContentAlignment.BottomLeft;
            lblMotDePasse.Name = "lblMotDePasse";
            //
            // txtMotDePasse
            //
            txtMotDePasse.Font = new Font("Segoe UI", 12F);
            txtMotDePasse.Location = new Point(40, 274);
            txtMotDePasse.MaxLength = 50;
            txtMotDePasse.Size = new Size(360, 38);
            txtMotDePasse.TabIndex = 1;
            txtMotDePasse.UseSystemPasswordChar = true;
            txtMotDePasse.KeyUp += txtMotDePasse_KeyUp;
            txtMotDePasse.Name = "txtMotDePasse";
            //
            // chkAfficher
            //
            chkAfficher.AutoSize = true;
            chkAfficher.BackColor = Color.FromArgb(255, 255, 255);
            chkAfficher.ForeColor = Color.FromArgb(95, 95, 104);
            chkAfficher.Location = new Point(40, 322);
            chkAfficher.TabIndex = 2;
            chkAfficher.Text = "Show password";
            chkAfficher.UseVisualStyleBackColor = false;
            chkAfficher.CheckedChanged += chkAfficher_CheckedChanged;
            chkAfficher.Name = "chkAfficher";
            //
            // lblMajuscules
            //
            lblMajuscules.BackColor = Color.FromArgb(255, 255, 255);
            lblMajuscules.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMajuscules.ForeColor = Color.FromArgb(85, 51, 204);
            lblMajuscules.Location = new Point(240, 322);
            lblMajuscules.Size = new Size(160, 22);
            lblMajuscules.Text = "Caps Lock is on";
            lblMajuscules.TextAlign = ContentAlignment.MiddleRight;
            lblMajuscules.Name = "lblMajuscules";
            //
            // lblErreur
            //
            lblErreur.BackColor = Color.FromArgb(255, 255, 255);
            lblErreur.Font = new Font("Segoe UI", 9.5F);
            lblErreur.ForeColor = Color.FromArgb(190, 30, 30);
            lblErreur.Location = new Point(40, 348);
            lblErreur.Size = new Size(360, 24);
            lblErreur.Text = "";
            lblErreur.TextAlign = ContentAlignment.MiddleLeft;
            lblErreur.Name = "lblErreur";
            //
            // btnConnexion
            //
            btnConnexion.BackColor = Color.FromArgb(109, 74, 232);
            btnConnexion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnConnexion.ForeColor = Color.FromArgb(255, 255, 255);
            btnConnexion.Location = new Point(40, 378);
            btnConnexion.Size = new Size(360, 44);
            btnConnexion.TabIndex = 3;
            btnConnexion.Text = "Log in";
            btnConnexion.UseVisualStyleBackColor = false;
            btnConnexion.Click += btnConnexion_Click;
            btnConnexion.Name = "btnConnexion";
            //
            // btnQuitter
            //
            btnQuitter.BackColor = Color.FromArgb(233, 231, 241);
            btnQuitter.ForeColor = Color.FromArgb(39, 39, 42);
            btnQuitter.Location = new Point(40, 432);
            btnQuitter.Size = new Size(360, 38);
            btnQuitter.TabIndex = 4;
            btnQuitter.Text = "Exit";
            btnQuitter.UseVisualStyleBackColor = false;
            btnQuitter.Click += btnQuitter_Click;
            btnQuitter.Name = "btnQuitter";
            //
            // lblPied
            //
            lblPied.BackColor = Color.FromArgb(255, 255, 255);
            lblPied.Font = new Font("Segoe UI", 8.5F);
            lblPied.ForeColor = Color.FromArgb(95, 95, 104);
            lblPied.Location = new Point(30, 480);
            lblPied.Size = new Size(380, 24);
            lblPied.Text = "ISGA  ·  3ISI  ·  .NET project 2026-2027";
            lblPied.TextAlign = ContentAlignment.MiddleCenter;
            lblPied.Name = "lblPied";
            //
            // tmrBlocage
            //
            tmrBlocage.Interval = 1000;
            tmrBlocage.Tick += tmrBlocage_Tick;
            //
            // frmLogin
            //
            AcceptButton = btnConnexion;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(11, 10, 16);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            CancelButton = btnQuitter;
            ClientSize = new Size(1000, 640);
            Controls.Add(pnlCarte);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(500, 560);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Internship Management - Login";
            WindowState = FormWindowState.Maximized;
            Load += frmLogin_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlCarte.ResumeLayout(false);
            pnlCarte.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Carte pnlCarte;
        private PictureBox picLogo;
        private Texte lblTitre;
        private Texte lblSousTitre;
        private Texte lblUtilisateur;
        private ChampTexte txtUtilisateur;
        private Texte lblMotDePasse;
        private ChampTexte txtMotDePasse;
        private CaseACocher chkAfficher;
        private Texte lblMajuscules;
        private Texte lblErreur;
        private BoutonRond btnConnexion;
        private BoutonRond btnQuitter;
        private Texte lblPied;
        private System.Windows.Forms.Timer tmrBlocage;
    }
}
