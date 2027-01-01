namespace GestionStages
{
    partial class frmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            pnlBarre = new Panel();
            pnlLogo = new Panel();
            picLogo = new PictureBox();
            lblNomApplication = new Label();
            lblEcole = new Label();
            pnlNavigation = new Panel();
            pnlRepere = new Panel();
            btnAccueil = new BoutonMenu();
            lblSectionDonnees = new Label();
            btnEntreprises = new BoutonMenu();
            btnOffres = new BoutonMenu();
            btnEtudiants = new BoutonMenu();
            btnEncadrants = new BoutonMenu();
            lblSectionStages = new Label();
            btnAffectation = new BoutonMenu();
            btnStages = new BoutonMenu();
            btnEvaluations = new BoutonMenu();
            lblSectionResultats = new Label();
            btnFicheEtudiant = new BoutonMenu();
            btnStatistiques = new BoutonMenu();
            pnlBas = new Panel();
            btnQuitter = new BoutonMenu();
            pnlEntete = new Panel();
            lblTitrePage = new Label();
            lblUtilisateur = new Label();
            pnlPages = new ZonePages();
            tmrPreparation = new System.Windows.Forms.Timer(components);
            pnlBarre.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlNavigation.SuspendLayout();
            pnlRepere.SuspendLayout();
            pnlBas.SuspendLayout();
            pnlEntete.SuspendLayout();
            pnlPages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            //
            // pnlBarre
            //
            pnlBarre.Controls.Add(pnlNavigation);
            pnlBarre.Controls.Add(pnlBas);
            pnlBarre.Controls.Add(pnlLogo);
            pnlBarre.BackColor = Color.FromArgb(11, 10, 16);
            pnlBarre.Dock = DockStyle.Left;
            pnlBarre.Width = 232;
            pnlBarre.TabIndex = 0;
            pnlBarre.Name = "pnlBarre";
            //
            // pnlLogo
            //
            pnlLogo.Controls.Add(picLogo);
            pnlLogo.Controls.Add(lblNomApplication);
            pnlLogo.Controls.Add(lblEcole);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Height = 76;
            pnlLogo.Name = "pnlLogo";
            //
            // picLogo
            //
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(14, 18);
            picLogo.Size = new Size(42, 42);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;
            picLogo.Name = "picLogo";
            //
            // lblNomApplication
            //
            lblNomApplication.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblNomApplication.ForeColor = Color.FromArgb(255, 255, 255);
            lblNomApplication.Location = new Point(62, 16);
            lblNomApplication.Size = new Size(176, 26);
            lblNomApplication.Text = "Internship Management";
            lblNomApplication.TextAlign = ContentAlignment.MiddleLeft;
            lblNomApplication.Name = "lblNomApplication";
            //
            // lblEcole
            //
            lblEcole.Font = new Font("Segoe UI", 8.5F);
            lblEcole.ForeColor = Color.FromArgb(185, 166, 255);
            lblEcole.Location = new Point(63, 41);
            lblEcole.Size = new Size(160, 20);
            lblEcole.Text = "ISGA  ·  3ISI";
            lblEcole.Name = "lblEcole";
            //
            // pnlNavigation
            //
            pnlNavigation.AutoScroll = true;
            pnlNavigation.Controls.Add(pnlRepere);
            pnlNavigation.Controls.Add(btnAccueil);
            pnlNavigation.Controls.Add(lblSectionDonnees);
            pnlNavigation.Controls.Add(btnEntreprises);
            pnlNavigation.Controls.Add(btnOffres);
            pnlNavigation.Controls.Add(btnEtudiants);
            pnlNavigation.Controls.Add(btnEncadrants);
            pnlNavigation.Controls.Add(lblSectionStages);
            pnlNavigation.Controls.Add(btnAffectation);
            pnlNavigation.Controls.Add(btnStages);
            pnlNavigation.Controls.Add(btnEvaluations);
            pnlNavigation.Controls.Add(lblSectionResultats);
            pnlNavigation.Controls.Add(btnFicheEtudiant);
            pnlNavigation.Controls.Add(btnStatistiques);
            pnlNavigation.Dock = DockStyle.Fill;
            pnlNavigation.TabIndex = 0;
            pnlNavigation.Name = "pnlNavigation";
            //
            // pnlRepere
            //
            pnlRepere.BackColor = Color.FromArgb(109, 74, 232);
            pnlRepere.Location = new Point(0, 11);
            pnlRepere.Size = new Size(4, 22);
            pnlRepere.Name = "pnlRepere";
            //
            // btnAccueil
            //
            btnAccueil.Icone = "\uE80F";
            btnAccueil.Location = new Point(10, 4);
            btnAccueil.Size = new Size(200, 36);
            btnAccueil.TabIndex = 1;
            btnAccueil.Text = "Home";
            btnAccueil.UseVisualStyleBackColor = false;
            btnAccueil.Click += btnAccueil_Click;
            btnAccueil.Name = "btnAccueil";
            //
            // lblSectionDonnees
            //
            lblSectionDonnees.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSectionDonnees.ForeColor = Color.FromArgb(161, 161, 170);
            lblSectionDonnees.Location = new Point(20, 51);
            lblSectionDonnees.Size = new Size(180, 18);
            lblSectionDonnees.Text = "DATA";
            lblSectionDonnees.Name = "lblSectionDonnees";
            //
            // btnEntreprises
            //
            btnEntreprises.Icone = "\uE825";
            btnEntreprises.Location = new Point(10, 73);
            btnEntreprises.Size = new Size(200, 36);
            btnEntreprises.TabIndex = 2;
            btnEntreprises.Text = "1. Companies";
            btnEntreprises.UseVisualStyleBackColor = false;
            btnEntreprises.Click += btnEntreprises_Click;
            btnEntreprises.Name = "btnEntreprises";
            //
            // btnOffres
            //
            btnOffres.Icone = "\uE821";
            btnOffres.Location = new Point(10, 112);
            btnOffres.Size = new Size(200, 36);
            btnOffres.TabIndex = 3;
            btnOffres.Text = "2. Internship offers";
            btnOffres.UseVisualStyleBackColor = false;
            btnOffres.Click += btnOffres_Click;
            btnOffres.Name = "btnOffres";
            //
            // btnEtudiants
            //
            btnEtudiants.Icone = "\uE7BE";
            btnEtudiants.Location = new Point(10, 151);
            btnEtudiants.Size = new Size(200, 36);
            btnEtudiants.TabIndex = 4;
            btnEtudiants.Text = "3. Students";
            btnEtudiants.UseVisualStyleBackColor = false;
            btnEtudiants.Click += btnEtudiants_Click;
            btnEtudiants.Name = "btnEtudiants";
            //
            // btnEncadrants
            //
            btnEncadrants.Icone = "\uE77B";
            btnEncadrants.Location = new Point(10, 190);
            btnEncadrants.Size = new Size(200, 36);
            btnEncadrants.TabIndex = 5;
            btnEncadrants.Text = "4. Supervisors";
            btnEncadrants.UseVisualStyleBackColor = false;
            btnEncadrants.Click += btnEncadrants_Click;
            btnEncadrants.Name = "btnEncadrants";
            //
            // lblSectionStages
            //
            lblSectionStages.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSectionStages.ForeColor = Color.FromArgb(161, 161, 170);
            lblSectionStages.Location = new Point(20, 237);
            lblSectionStages.Size = new Size(180, 18);
            lblSectionStages.Text = "INTERNSHIPS";
            lblSectionStages.Name = "lblSectionStages";
            //
            // btnAffectation
            //
            btnAffectation.Icone = "\uE71B";
            btnAffectation.Location = new Point(10, 259);
            btnAffectation.Size = new Size(200, 36);
            btnAffectation.TabIndex = 6;
            btnAffectation.Text = "5. Assignment";
            btnAffectation.UseVisualStyleBackColor = false;
            btnAffectation.Click += btnAffectation_Click;
            btnAffectation.Name = "btnAffectation";
            //
            // btnStages
            //
            btnStages.Icone = "\uE787";
            btnStages.Location = new Point(10, 298);
            btnStages.Size = new Size(200, 36);
            btnStages.TabIndex = 7;
            btnStages.Text = "6. Tracking";
            btnStages.UseVisualStyleBackColor = false;
            btnStages.Click += btnStages_Click;
            btnStages.Name = "btnStages";
            //
            // btnEvaluations
            //
            btnEvaluations.Icone = "\uE734";
            btnEvaluations.Location = new Point(10, 337);
            btnEvaluations.Size = new Size(200, 36);
            btnEvaluations.TabIndex = 8;
            btnEvaluations.Text = "7. Evaluations";
            btnEvaluations.UseVisualStyleBackColor = false;
            btnEvaluations.Click += btnEvaluations_Click;
            btnEvaluations.Name = "btnEvaluations";
            //
            // lblSectionResultats
            //
            lblSectionResultats.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSectionResultats.ForeColor = Color.FromArgb(161, 161, 170);
            lblSectionResultats.Location = new Point(20, 384);
            lblSectionResultats.Size = new Size(180, 18);
            lblSectionResultats.Text = "RESULTS";
            lblSectionResultats.Name = "lblSectionResultats";
            //
            // btnFicheEtudiant
            //
            btnFicheEtudiant.Icone = "\uE8A5";
            btnFicheEtudiant.Location = new Point(10, 406);
            btnFicheEtudiant.Size = new Size(200, 36);
            btnFicheEtudiant.TabIndex = 9;
            btnFicheEtudiant.Text = "8. Student record";
            btnFicheEtudiant.UseVisualStyleBackColor = false;
            btnFicheEtudiant.Click += btnFicheEtudiant_Click;
            btnFicheEtudiant.Name = "btnFicheEtudiant";
            //
            // btnStatistiques
            //
            btnStatistiques.Icone = "\uE9D2";
            btnStatistiques.Location = new Point(10, 445);
            btnStatistiques.Size = new Size(200, 36);
            btnStatistiques.TabIndex = 10;
            btnStatistiques.Text = "9. Statistics";
            btnStatistiques.UseVisualStyleBackColor = false;
            btnStatistiques.Click += btnStatistiques_Click;
            btnStatistiques.Name = "btnStatistiques";
            //
            // pnlBas
            //
            pnlBas.Controls.Add(btnQuitter);
            pnlBas.Dock = DockStyle.Bottom;
            pnlBas.Height = 56;
            pnlBas.TabIndex = 1;
            pnlBas.Name = "pnlBas";
            //
            // btnQuitter
            //
            btnQuitter.Icone = "\uE7E8";
            btnQuitter.Location = new Point(10, 8);
            btnQuitter.Size = new Size(200, 38);
            btnQuitter.TabIndex = 0;
            btnQuitter.Text = "Exit";
            btnQuitter.UseVisualStyleBackColor = false;
            btnQuitter.Click += btnQuitter_Click;
            btnQuitter.Name = "btnQuitter";
            //
            // pnlEntete
            //
            pnlEntete.Controls.Add(lblTitrePage);
            pnlEntete.Controls.Add(lblUtilisateur);
            pnlEntete.Dock = DockStyle.Top;
            pnlEntete.Height = 64;
            pnlEntete.Padding = new Padding(32, 12, 32, 4);
            pnlEntete.Name = "pnlEntete";
            //
            // lblTitrePage
            //
            lblTitrePage.Dock = DockStyle.Fill;
            lblTitrePage.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitrePage.ForeColor = Color.FromArgb(11, 11, 12);
            lblTitrePage.Text = "Home";
            lblTitrePage.TextAlign = ContentAlignment.MiddleLeft;
            lblTitrePage.Name = "lblTitrePage";
            //
            // lblUtilisateur
            //
            lblUtilisateur.Dock = DockStyle.Right;
            lblUtilisateur.ForeColor = Color.FromArgb(95, 95, 104);
            lblUtilisateur.Text = "";
            lblUtilisateur.TextAlign = ContentAlignment.MiddleRight;
            lblUtilisateur.Width = 320;
            lblUtilisateur.Name = "lblUtilisateur";
            //
            // pnlPages
            //
            pnlPages.Dock = DockStyle.Fill;
            pnlPages.TabIndex = 1;
            pnlPages.Name = "pnlPages";
            //
            // tmrPreparation
            //
            tmrPreparation.Interval = 150;
            tmrPreparation.Tick += tmrPreparation_Tick;
            //
            // frmMenu
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlPages);
            Controls.Add(pnlEntete);
            Controls.Add(pnlBarre);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(980, 560);
            Name = "frmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Internship Management";
            WindowState = FormWindowState.Maximized;
            FormClosing += frmMenu_FormClosing;
            Load += frmMenu_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlBarre.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlNavigation.ResumeLayout(false);
            pnlRepere.ResumeLayout(false);
            pnlBas.ResumeLayout(false);
            pnlEntete.ResumeLayout(false);
            pnlPages.ResumeLayout(false);
            pnlBarre.PerformLayout();
            pnlLogo.PerformLayout();
            pnlNavigation.PerformLayout();
            pnlRepere.PerformLayout();
            pnlBas.PerformLayout();
            pnlEntete.PerformLayout();
            pnlPages.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBarre;
        private Panel pnlLogo;
        private PictureBox picLogo;
        private Label lblNomApplication;
        private Label lblEcole;
        private Panel pnlNavigation;
        private Panel pnlRepere;
        private BoutonMenu btnAccueil;
        private Label lblSectionDonnees;
        private BoutonMenu btnEntreprises;
        private BoutonMenu btnOffres;
        private BoutonMenu btnEtudiants;
        private BoutonMenu btnEncadrants;
        private Label lblSectionStages;
        private BoutonMenu btnAffectation;
        private BoutonMenu btnStages;
        private BoutonMenu btnEvaluations;
        private Label lblSectionResultats;
        private BoutonMenu btnFicheEtudiant;
        private BoutonMenu btnStatistiques;
        private Panel pnlBas;
        private BoutonMenu btnQuitter;
        private Panel pnlEntete;
        private Label lblTitrePage;
        private Label lblUtilisateur;
        private ZonePages pnlPages;
        private System.Windows.Forms.Timer tmrPreparation;
    }
}
