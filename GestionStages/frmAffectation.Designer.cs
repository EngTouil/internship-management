namespace GestionStages
{
    partial class frmAffectation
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
            tlpChoix = new PanneauChamps();
            pnlChoixEtudiant = new Carte();
            lblChoixEtudiant = new TitreCarte();
            dgvEtudiants = new Grille();
            pnlChoixEntreprise = new Carte();
            lblChoixEntreprise = new TitreCarte();
            dgvEntreprises = new Grille();
            pnlEspace1 = new Panel();
            pnlChoixOffre = new Carte();
            lblChoixOffre = new TitreCarte();
            dgvOffres = new Grille();
            pnlEspace2 = new Panel();
            pnlStage = new Carte();
            lblTitreStage = new TitreCarte();
            tlpStage = new PanneauChamps();
            lblEtudiantChoisi = new Etiquette();
            txtEtudiantChoisi = new ChampTexte();
            lblOffreChoisie = new Etiquette();
            txtOffreChoisie = new ChampTexte();
            lblEncadrant = new Etiquette();
            cmbEncadrant = new ListeDeroulante();
            lblSujet = new Etiquette();
            txtSujet = new ChampTexte();
            lblDateDebut = new Etiquette();
            dtpDateDebut = new ChampDate();
            lblDateFin = new Etiquette();
            dtpDateFin = new ChampDate();
            flpBoutons = new FlowLayoutPanel();
            btnAffecter = new BoutonRond();
            btnAnnuler = new BoutonRond();
            pnlEspace3 = new Panel();
            pnlListe = new Carte();
            lblAffectations = new TitreCarte();
            dgvAffectations = new Grille();
            pnlContenu.SuspendLayout();
            tlpChoix.SuspendLayout();
            pnlChoixEtudiant.SuspendLayout();
            pnlChoixEntreprise.SuspendLayout();
            pnlEspace1.SuspendLayout();
            pnlChoixOffre.SuspendLayout();
            pnlEspace2.SuspendLayout();
            pnlStage.SuspendLayout();
            tlpStage.SuspendLayout();
            flpBoutons.SuspendLayout();
            pnlEspace3.SuspendLayout();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtudiants).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEntreprises).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOffres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAffectations).BeginInit();
            SuspendLayout();
            //
            // pnlContenu
            //
            pnlContenu.Controls.Add(pnlListe);
            pnlContenu.Controls.Add(pnlEspace3);
            pnlContenu.Controls.Add(pnlStage);
            pnlContenu.Controls.Add(pnlEspace2);
            pnlContenu.Controls.Add(pnlChoixOffre);
            pnlContenu.Controls.Add(pnlEspace1);
            pnlContenu.Controls.Add(tlpChoix);
            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.HauteurMini = 1440;
            pnlContenu.Padding = new Padding(32, 8, 32, 28);
            pnlContenu.Name = "pnlContenu";
            //
            // tlpChoix
            //
            tlpChoix.ColumnCount = 2;
            tlpChoix.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpChoix.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpChoix.Controls.Add(pnlChoixEtudiant, 0, 0);
            tlpChoix.Controls.Add(pnlChoixEntreprise, 1, 0);
            tlpChoix.Dock = DockStyle.Top;
            tlpChoix.Height = 340;
            tlpChoix.Margin = new Padding(0);
            tlpChoix.RowCount = 1;
            tlpChoix.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChoix.TabIndex = 0;
            tlpChoix.Name = "tlpChoix";
            //
            // pnlChoixEtudiant
            //
            pnlChoixEtudiant.Controls.Add(dgvEtudiants);
            pnlChoixEtudiant.Controls.Add(lblChoixEtudiant);
            pnlChoixEtudiant.Dock = DockStyle.Fill;
            pnlChoixEtudiant.Margin = new Padding(0, 0, 24, 0);
            pnlChoixEtudiant.Padding = new Padding(26, 22, 26, 24);
            pnlChoixEtudiant.Name = "pnlChoixEtudiant";
            //
            // lblChoixEtudiant
            //
            lblChoixEtudiant.Text = "1. Student without internship";
            lblChoixEtudiant.Name = "lblChoixEtudiant";
            //
            // dgvEtudiants
            //
            dgvEtudiants.LigneChoisie += dgvEtudiants_LigneChoisie;
            dgvEtudiants.Name = "dgvEtudiants";
            //
            // pnlChoixEntreprise
            //
            pnlChoixEntreprise.Controls.Add(dgvEntreprises);
            pnlChoixEntreprise.Controls.Add(lblChoixEntreprise);
            pnlChoixEntreprise.Dock = DockStyle.Fill;
            pnlChoixEntreprise.Margin = new Padding(0, 0, 0, 0);
            pnlChoixEntreprise.Padding = new Padding(26, 22, 26, 24);
            pnlChoixEntreprise.Name = "pnlChoixEntreprise";
            //
            // lblChoixEntreprise
            //
            lblChoixEntreprise.Text = "2. Company";
            lblChoixEntreprise.Name = "lblChoixEntreprise";
            //
            // dgvEntreprises
            //
            dgvEntreprises.LigneChoisie += dgvEntreprises_LigneChoisie;
            dgvEntreprises.MontrerAuClic = pnlChoixOffre;
            dgvEntreprises.Name = "dgvEntreprises";
            //
            // pnlEspace1
            //
            pnlEspace1.Dock = DockStyle.Top;
            pnlEspace1.Height = 24;
            pnlEspace1.Name = "pnlEspace1";
            //
            // pnlChoixOffre
            //
            pnlChoixOffre.Controls.Add(dgvOffres);
            pnlChoixOffre.Controls.Add(lblChoixOffre);
            pnlChoixOffre.Dock = DockStyle.Top;
            pnlChoixOffre.Height = 246;
            pnlChoixOffre.TabIndex = 1;
            pnlChoixOffre.Padding = new Padding(26, 22, 26, 24);
            pnlChoixOffre.Name = "pnlChoixOffre";
            //
            // lblChoixOffre
            //
            lblChoixOffre.Text = "3. Offer from this company";
            lblChoixOffre.Name = "lblChoixOffre";
            //
            // dgvOffres
            //
            dgvOffres.LigneChoisie += dgvOffres_LigneChoisie;
            dgvOffres.MontrerAuClic = pnlStage;
            dgvOffres.TexteVide = "Choose a company first.";
            dgvOffres.Name = "dgvOffres";
            //
            // pnlEspace2
            //
            pnlEspace2.Dock = DockStyle.Top;
            pnlEspace2.Height = 24;
            pnlEspace2.Name = "pnlEspace2";
            //
            // pnlStage
            //
            pnlStage.Controls.Add(tlpStage);
            pnlStage.Controls.Add(flpBoutons);
            pnlStage.Controls.Add(lblTitreStage);
            pnlStage.Dock = DockStyle.Top;
            pnlStage.Height = 300;
            pnlStage.Padding = new Padding(26, 22, 26, 24);
            pnlStage.TabIndex = 2;
            pnlStage.Name = "pnlStage";
            //
            // lblTitreStage
            //
            lblTitreStage.Text = "4. The internship";
            lblTitreStage.Name = "lblTitreStage";
            //
            // tlpStage
            //
            tlpStage.ColumnCount = 3;
            tlpStage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStage.Controls.Add(lblEtudiantChoisi, 0, 0);
            tlpStage.Controls.Add(txtEtudiantChoisi, 0, 1);
            tlpStage.Controls.Add(lblOffreChoisie, 1, 0);
            tlpStage.Controls.Add(txtOffreChoisie, 1, 1);
            tlpStage.Controls.Add(lblEncadrant, 2, 0);
            tlpStage.Controls.Add(cmbEncadrant, 2, 1);
            tlpStage.Controls.Add(lblSujet, 0, 2);
            tlpStage.Controls.Add(txtSujet, 0, 3);
            tlpStage.Controls.Add(lblDateDebut, 1, 2);
            tlpStage.Controls.Add(dtpDateDebut, 1, 3);
            tlpStage.Controls.Add(lblDateFin, 2, 2);
            tlpStage.Controls.Add(dtpDateFin, 2, 3);
            tlpStage.Dock = DockStyle.Fill;
            tlpStage.Margin = new Padding(0);
            tlpStage.RowCount = 5;
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStage.TabIndex = 0;
            tlpStage.Name = "tlpStage";
            //
            // lblEtudiantChoisi
            //
            lblEtudiantChoisi.Text = "Student";
            lblEtudiantChoisi.Name = "lblEtudiantChoisi";
            //
            // txtEtudiantChoisi
            //
            txtEtudiantChoisi.Dock = DockStyle.Fill;
            txtEtudiantChoisi.Margin = new Padding(0, 0, 24, 0);
            txtEtudiantChoisi.TabIndex = 1;
            txtEtudiantChoisi.ReadOnly = true;
            txtEtudiantChoisi.Name = "txtEtudiantChoisi";
            //
            // lblOffreChoisie
            //
            lblOffreChoisie.Text = "Offer";
            lblOffreChoisie.Name = "lblOffreChoisie";
            //
            // txtOffreChoisie
            //
            txtOffreChoisie.Dock = DockStyle.Fill;
            txtOffreChoisie.Margin = new Padding(0, 0, 24, 0);
            txtOffreChoisie.TabIndex = 2;
            txtOffreChoisie.ReadOnly = true;
            txtOffreChoisie.Name = "txtOffreChoisie";
            //
            // lblEncadrant
            //
            lblEncadrant.Text = "Supervisor *";
            lblEncadrant.Name = "lblEncadrant";
            //
            // cmbEncadrant
            //
            cmbEncadrant.Dock = DockStyle.Fill;
            cmbEncadrant.Margin = new Padding(0, 0, 0, 0);
            cmbEncadrant.TabIndex = 3;
            cmbEncadrant.Name = "cmbEncadrant";
            //
            // lblSujet
            //
            lblSujet.Text = "Internship topic *";
            lblSujet.Name = "lblSujet";
            //
            // txtSujet
            //
            txtSujet.Dock = DockStyle.Fill;
            txtSujet.Margin = new Padding(0, 0, 24, 0);
            txtSujet.TabIndex = 4;
            txtSujet.MaxLength = 200;
            txtSujet.Name = "txtSujet";
            //
            // lblDateDebut
            //
            lblDateDebut.Text = "From";
            lblDateDebut.Name = "lblDateDebut";
            //
            // dtpDateDebut
            //
            dtpDateDebut.Dock = DockStyle.Fill;
            dtpDateDebut.Margin = new Padding(0, 0, 24, 0);
            dtpDateDebut.TabIndex = 5;
            dtpDateDebut.ValueChanged += dtpDateDebut_ValueChanged;
            dtpDateDebut.Name = "dtpDateDebut";
            //
            // lblDateFin
            //
            lblDateFin.Text = "To";
            lblDateFin.Name = "lblDateFin";
            //
            // dtpDateFin
            //
            dtpDateFin.Dock = DockStyle.Fill;
            dtpDateFin.Margin = new Padding(0, 0, 0, 0);
            dtpDateFin.TabIndex = 6;
            dtpDateFin.Name = "dtpDateFin";
            //
            // flpBoutons
            //
            flpBoutons.Controls.Add(btnAffecter);
            flpBoutons.Controls.Add(btnAnnuler);
            flpBoutons.Dock = DockStyle.Bottom;
            flpBoutons.Height = 40;
            flpBoutons.Margin = new Padding(0);
            flpBoutons.WrapContents = false;
            flpBoutons.TabIndex = 1;
            flpBoutons.Name = "flpBoutons";
            //
            // btnAffecter
            //
            btnAffecter.BackColor = Color.FromArgb(109, 74, 232);
            btnAffecter.ForeColor = Color.FromArgb(255, 255, 255);
            btnAffecter.Margin = new Padding(0, 0, 10, 0);
            btnAffecter.Size = new Size(160, 38);
            btnAffecter.TabIndex = 7;
            btnAffecter.Text = "Assign";
            btnAffecter.UseVisualStyleBackColor = false;
            btnAffecter.Click += btnAffecter_Click;
            btnAffecter.Name = "btnAffecter";
            //
            // btnAnnuler
            //
            btnAnnuler.BackColor = Color.FromArgb(233, 231, 241);
            btnAnnuler.ForeColor = Color.FromArgb(39, 39, 42);
            btnAnnuler.Margin = new Padding(0, 0, 10, 0);
            btnAnnuler.Size = new Size(140, 38);
            btnAnnuler.TabIndex = 8;
            btnAnnuler.Text = "Cancel";
            btnAnnuler.UseVisualStyleBackColor = false;
            btnAnnuler.Click += btnAnnuler_Click;
            btnAnnuler.Name = "btnAnnuler";
            //
            // pnlEspace3
            //
            pnlEspace3.Dock = DockStyle.Top;
            pnlEspace3.Height = 24;
            pnlEspace3.Name = "pnlEspace3";
            //
            // pnlListe
            //
            pnlListe.Controls.Add(dgvAffectations);
            pnlListe.Controls.Add(lblAffectations);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Padding = new Padding(26, 22, 26, 24);
            pnlListe.TabIndex = 3;
            pnlListe.Name = "pnlListe";
            //
            // lblAffectations
            //
            lblAffectations.Text = "Current and planned internships";
            lblAffectations.Name = "lblAffectations";
            //
            // dgvAffectations
            //
            dgvAffectations.Name = "dgvAffectations";
            //
            // frmAffectation
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1040, 700);
            Controls.Add(pnlContenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmAffectation";
            Text = "Assignment";
            Load += frmAffectation_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEtudiants).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEntreprises).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOffres).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAffectations).EndInit();
            pnlContenu.ResumeLayout(false);
            tlpChoix.ResumeLayout(false);
            pnlChoixEtudiant.ResumeLayout(false);
            pnlChoixEntreprise.ResumeLayout(false);
            pnlEspace1.ResumeLayout(false);
            pnlChoixOffre.ResumeLayout(false);
            pnlEspace2.ResumeLayout(false);
            pnlStage.ResumeLayout(false);
            tlpStage.ResumeLayout(false);
            flpBoutons.ResumeLayout(false);
            pnlEspace3.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            pnlContenu.PerformLayout();
            tlpChoix.PerformLayout();
            pnlChoixEtudiant.PerformLayout();
            pnlChoixEntreprise.PerformLayout();
            pnlEspace1.PerformLayout();
            pnlChoixOffre.PerformLayout();
            pnlEspace2.PerformLayout();
            pnlStage.PerformLayout();
            tlpStage.PerformLayout();
            flpBoutons.PerformLayout();
            pnlEspace3.PerformLayout();
            pnlListe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PanneauDefilant pnlContenu;
        private PanneauChamps tlpChoix;
        private Carte pnlChoixEtudiant;
        private TitreCarte lblChoixEtudiant;
        private Grille dgvEtudiants;
        private Carte pnlChoixEntreprise;
        private TitreCarte lblChoixEntreprise;
        private Grille dgvEntreprises;
        private Panel pnlEspace1;
        private Carte pnlChoixOffre;
        private TitreCarte lblChoixOffre;
        private Grille dgvOffres;
        private Panel pnlEspace2;
        private Carte pnlStage;
        private TitreCarte lblTitreStage;
        private PanneauChamps tlpStage;
        private Etiquette lblEtudiantChoisi;
        private ChampTexte txtEtudiantChoisi;
        private Etiquette lblOffreChoisie;
        private ChampTexte txtOffreChoisie;
        private Etiquette lblEncadrant;
        private ListeDeroulante cmbEncadrant;
        private Etiquette lblSujet;
        private ChampTexte txtSujet;
        private Etiquette lblDateDebut;
        private ChampDate dtpDateDebut;
        private Etiquette lblDateFin;
        private ChampDate dtpDateFin;
        private FlowLayoutPanel flpBoutons;
        private BoutonRond btnAffecter;
        private BoutonRond btnAnnuler;
        private Panel pnlEspace3;
        private Carte pnlListe;
        private TitreCarte lblAffectations;
        private Grille dgvAffectations;
    }
}
