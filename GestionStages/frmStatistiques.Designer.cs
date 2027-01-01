namespace GestionStages
{
    partial class frmStatistiques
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
            pnlContenu = new PanneauDefilant();
            tlpChiffres = new PanneauChamps();
            crtNbEtudiants = new CarteChiffre();
            crtSansStage = new CarteChiffre();
            crtEnCours = new CarteChiffre();
            crtMoyenne = new CarteChiffre();
            pnlEspace = new Panel();
            tlpTableaux = new PanneauChamps();
            pnlParFiliere = new Carte();
            lblParFiliere = new TitreCarte();
            dgvParFiliere = new Grille();
            pnlParStatut = new Carte();
            lblParStatut = new TitreCarte();
            dgvParStatut = new Grille();
            pnlParEntreprise = new Carte();
            lblParEntreprise = new TitreCarte();
            dgvParEntreprise = new Grille();
            pnlParEncadrant = new Carte();
            lblParEncadrant = new TitreCarte();
            dgvParEncadrant = new Grille();
            pnlContenu.SuspendLayout();
            tlpChiffres.SuspendLayout();
            pnlEspace.SuspendLayout();
            tlpTableaux.SuspendLayout();
            pnlParFiliere.SuspendLayout();
            pnlParStatut.SuspendLayout();
            pnlParEntreprise.SuspendLayout();
            pnlParEncadrant.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParFiliere).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvParStatut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvParEntreprise).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvParEncadrant).BeginInit();
            SuspendLayout();
            //
            // pnlContenu
            //
            pnlContenu.HauteurMini = 850;
            pnlContenu.Controls.Add(tlpTableaux);
            pnlContenu.Controls.Add(pnlEspace);
            pnlContenu.Controls.Add(tlpChiffres);
            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.Padding = new Padding(32, 8, 32, 28);
            pnlContenu.Name = "pnlContenu";
            //
            // tlpChiffres
            //
            tlpChiffres.ColumnCount = 4;
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.Controls.Add(crtNbEtudiants, 0, 0);
            tlpChiffres.Controls.Add(crtSansStage, 1, 0);
            tlpChiffres.Controls.Add(crtEnCours, 2, 0);
            tlpChiffres.Controls.Add(crtMoyenne, 3, 0);
            tlpChiffres.Dock = DockStyle.Top;
            tlpChiffres.Height = 126;
            tlpChiffres.Margin = new Padding(0);
            tlpChiffres.RowCount = 1;
            tlpChiffres.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChiffres.Name = "tlpChiffres";
            //
            // crtNbEtudiants
            //
            crtNbEtudiants.Accent = Color.FromArgb(109, 74, 232);
            crtNbEtudiants.Dock = DockStyle.Fill;
            crtNbEtudiants.Margin = new Padding(0, 0, 15, 0);
            crtNbEtudiants.Titre = "Students";
            crtNbEtudiants.Name = "crtNbEtudiants";
            //
            // crtSansStage
            //
            crtSansStage.Accent = Color.FromArgb(109, 74, 232);
            crtSansStage.Dock = DockStyle.Fill;
            crtSansStage.Margin = new Padding(5, 0, 10, 0);
            crtSansStage.Titre = "Without internship";
            crtSansStage.Name = "crtSansStage";
            //
            // crtEnCours
            //
            crtEnCours.Accent = Color.FromArgb(21, 128, 61);
            crtEnCours.Dock = DockStyle.Fill;
            crtEnCours.Margin = new Padding(10, 0, 5, 0);
            crtEnCours.Titre = "In progress";
            crtEnCours.Name = "crtEnCours";
            //
            // crtMoyenne
            //
            crtMoyenne.Accent = Color.FromArgb(109, 74, 232);
            crtMoyenne.Dock = DockStyle.Fill;
            crtMoyenne.Margin = new Padding(15, 0, 0, 0);
            crtMoyenne.Titre = "Overall average / 20";
            crtMoyenne.Name = "crtMoyenne";
            //
            // pnlEspace
            //
            pnlEspace.Dock = DockStyle.Top;
            pnlEspace.Height = 24;
            pnlEspace.Name = "pnlEspace";
            //
            // tlpTableaux
            //
            tlpTableaux.ColumnCount = 2;
            tlpTableaux.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTableaux.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTableaux.Controls.Add(pnlParFiliere, 0, 0);
            tlpTableaux.Controls.Add(pnlParStatut, 1, 0);
            tlpTableaux.Controls.Add(pnlParEntreprise, 0, 1);
            tlpTableaux.Controls.Add(pnlParEncadrant, 1, 1);
            tlpTableaux.Dock = DockStyle.Fill;
            tlpTableaux.Margin = new Padding(0);
            tlpTableaux.RowCount = 2;
            tlpTableaux.RowStyles.Add(new RowStyle(SizeType.Absolute, 264F));
            tlpTableaux.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTableaux.Name = "tlpTableaux";
            //
            // pnlParFiliere
            //
            pnlParFiliere.Controls.Add(dgvParFiliere);
            pnlParFiliere.Controls.Add(lblParFiliere);
            pnlParFiliere.Dock = DockStyle.Fill;
            pnlParFiliere.Margin = new Padding(0, 0, 24, 24);
            pnlParFiliere.Padding = new Padding(26, 22, 26, 24);
            pnlParFiliere.Name = "pnlParFiliere";
            //
            // lblParFiliere
            //
            lblParFiliere.Text = "Students by field";
            lblParFiliere.Name = "lblParFiliere";
            //
            // dgvParFiliere
            //
            dgvParFiliere.Name = "dgvParFiliere";
            //
            // pnlParStatut
            //
            pnlParStatut.Controls.Add(dgvParStatut);
            pnlParStatut.Controls.Add(lblParStatut);
            pnlParStatut.Dock = DockStyle.Fill;
            pnlParStatut.Margin = new Padding(0, 0, 0, 24);
            pnlParStatut.Padding = new Padding(26, 22, 26, 24);
            pnlParStatut.Name = "pnlParStatut";
            //
            // lblParStatut
            //
            lblParStatut.Text = "Internships by status";
            lblParStatut.Name = "lblParStatut";
            //
            // dgvParStatut
            //
            dgvParStatut.Name = "dgvParStatut";
            //
            // pnlParEntreprise
            //
            pnlParEntreprise.Controls.Add(dgvParEntreprise);
            pnlParEntreprise.Controls.Add(lblParEntreprise);
            pnlParEntreprise.Dock = DockStyle.Fill;
            pnlParEntreprise.Margin = new Padding(0, 0, 24, 0);
            pnlParEntreprise.Padding = new Padding(26, 22, 26, 24);
            pnlParEntreprise.Name = "pnlParEntreprise";
            //
            // lblParEntreprise
            //
            lblParEntreprise.Text = "Offers and places by company";
            lblParEntreprise.Name = "lblParEntreprise";
            //
            // dgvParEntreprise
            //
            dgvParEntreprise.Name = "dgvParEntreprise";
            //
            // pnlParEncadrant
            //
            pnlParEncadrant.Controls.Add(dgvParEncadrant);
            pnlParEncadrant.Controls.Add(lblParEncadrant);
            pnlParEncadrant.Dock = DockStyle.Fill;
            pnlParEncadrant.Margin = new Padding(0);
            pnlParEncadrant.Padding = new Padding(26, 22, 26, 24);
            pnlParEncadrant.Name = "pnlParEncadrant";
            //
            // lblParEncadrant
            //
            lblParEncadrant.Text = "Internships and average by supervisor";
            lblParEncadrant.Name = "lblParEncadrant";
            //
            // dgvParEncadrant
            //
            dgvParEncadrant.Name = "dgvParEncadrant";
            //
            // frmStatistiques
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1040, 700);
            Controls.Add(pnlContenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmStatistiques";
            Text = "Statistics";
            Load += frmStatistiques_Load;
            ((System.ComponentModel.ISupportInitialize)dgvParFiliere).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvParStatut).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvParEntreprise).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvParEncadrant).EndInit();
            pnlContenu.ResumeLayout(false);
            tlpChiffres.ResumeLayout(false);
            pnlEspace.ResumeLayout(false);
            tlpTableaux.ResumeLayout(false);
            pnlParFiliere.ResumeLayout(false);
            pnlParStatut.ResumeLayout(false);
            pnlParEntreprise.ResumeLayout(false);
            pnlParEncadrant.ResumeLayout(false);
            pnlContenu.PerformLayout();
            tlpChiffres.PerformLayout();
            pnlEspace.PerformLayout();
            tlpTableaux.PerformLayout();
            pnlParFiliere.PerformLayout();
            pnlParStatut.PerformLayout();
            pnlParEntreprise.PerformLayout();
            pnlParEncadrant.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PanneauDefilant pnlContenu;
        private PanneauChamps tlpChiffres;
        private CarteChiffre crtNbEtudiants;
        private CarteChiffre crtSansStage;
        private CarteChiffre crtEnCours;
        private CarteChiffre crtMoyenne;
        private Panel pnlEspace;
        private PanneauChamps tlpTableaux;
        private Carte pnlParFiliere;
        private TitreCarte lblParFiliere;
        private Grille dgvParFiliere;
        private Carte pnlParStatut;
        private TitreCarte lblParStatut;
        private Grille dgvParStatut;
        private Carte pnlParEntreprise;
        private TitreCarte lblParEntreprise;
        private Grille dgvParEntreprise;
        private Carte pnlParEncadrant;
        private TitreCarte lblParEncadrant;
        private Grille dgvParEncadrant;
    }
}
