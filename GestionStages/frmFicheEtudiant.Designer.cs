namespace GestionStages
{
    partial class frmFicheEtudiant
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
            pnlEtudiant = new Carte();
            lblTitreEtudiant = new TitreCarte();
            tlpEtudiant = new PanneauChamps();
            lblEtudiant = new Etiquette();
            cmbEtudiant = new ListeDeroulante();
            lblNom = new Etiquette();
            txtNom = new ChampTexte();
            lblPrenom = new Etiquette();
            txtPrenom = new ChampTexte();
            lblEmail = new Etiquette();
            txtEmail = new ChampTexte();
            lblTelephone = new Etiquette();
            txtTelephone = new ChampTexte();
            lblFiliere = new Etiquette();
            txtFiliere = new ChampTexte();
            lblNiveau = new Etiquette();
            txtNiveau = new ChampTexte();
            pnlEspace1 = new Panel();
            pnlStage = new Carte();
            lblTitreStage = new TitreCarte();
            tlpStage = new PanneauChamps();
            lblSujet = new Etiquette();
            txtSujet = new ChampTexte();
            lblOffre = new Etiquette();
            txtOffre = new ChampTexte();
            lblTypeStage = new Etiquette();
            txtTypeStage = new ChampTexte();
            lblStatut = new Etiquette();
            txtStatut = new ChampTexte();
            lblEntreprise = new Etiquette();
            txtEntreprise = new ChampTexte();
            lblEncadrant = new Etiquette();
            txtEncadrant = new ChampTexte();
            lblDateDebut = new Etiquette();
            txtDateDebut = new ChampTexte();
            lblDateFin = new Etiquette();
            txtDateFin = new ChampTexte();
            pnlEspace2 = new Panel();
            pnlEvaluation = new Carte();
            lblTitreEvaluation = new TitreCarte();
            tlpEvaluation = new PanneauChamps();
            lblDateEvaluation = new Etiquette();
            txtDateEvaluation = new ChampTexte();
            lblMoyenne = new Etiquette();
            txtMoyenne = new ChampTexte();
            lblNoteSoutenance = new Etiquette();
            txtNoteSoutenance = new ChampTexte();
            lblNoteRapport = new Etiquette();
            txtNoteRapport = new ChampTexte();
            pnlEspace3 = new Panel();
            pnlListe = new Carte();
            lblStagesEtudiant = new TitreCarte();
            dgvStagesEtudiant = new Grille();
            pnlContenu.SuspendLayout();
            pnlEtudiant.SuspendLayout();
            tlpEtudiant.SuspendLayout();
            pnlEspace1.SuspendLayout();
            pnlStage.SuspendLayout();
            tlpStage.SuspendLayout();
            pnlEspace2.SuspendLayout();
            pnlEvaluation.SuspendLayout();
            tlpEvaluation.SuspendLayout();
            pnlEspace3.SuspendLayout();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStagesEtudiant).BeginInit();
            SuspendLayout();
            //
            // pnlContenu
            //
            pnlContenu.Controls.Add(pnlListe);
            pnlContenu.Controls.Add(pnlEspace3);
            pnlContenu.Controls.Add(pnlEvaluation);
            pnlContenu.Controls.Add(pnlEspace2);
            pnlContenu.Controls.Add(pnlStage);
            pnlContenu.Controls.Add(pnlEspace1);
            pnlContenu.Controls.Add(pnlEtudiant);
            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.HauteurMini = 1270;
            pnlContenu.Padding = new Padding(32, 8, 32, 28);
            pnlContenu.Name = "pnlContenu";
            //
            // pnlEtudiant
            //
            pnlEtudiant.Controls.Add(tlpEtudiant);
            pnlEtudiant.Controls.Add(lblTitreEtudiant);
            pnlEtudiant.Dock = DockStyle.Top;
            pnlEtudiant.Height = 326;
            pnlEtudiant.Padding = new Padding(26, 22, 26, 24);
            pnlEtudiant.TabIndex = 0;
            pnlEtudiant.Name = "pnlEtudiant";
            //
            // lblTitreEtudiant
            //
            lblTitreEtudiant.Text = "Student";
            lblTitreEtudiant.Name = "lblTitreEtudiant";
            //
            // tlpEtudiant
            //
            tlpEtudiant.ColumnCount = 3;
            tlpEtudiant.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpEtudiant.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpEtudiant.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpEtudiant.Controls.Add(lblEtudiant, 0, 0);
            tlpEtudiant.Controls.Add(cmbEtudiant, 0, 1);
            tlpEtudiant.Controls.Add(lblNom, 0, 2);
            tlpEtudiant.Controls.Add(txtNom, 0, 3);
            tlpEtudiant.Controls.Add(lblPrenom, 1, 2);
            tlpEtudiant.Controls.Add(txtPrenom, 1, 3);
            tlpEtudiant.Controls.Add(lblNiveau, 2, 2);
            tlpEtudiant.Controls.Add(txtNiveau, 2, 3);
            tlpEtudiant.Controls.Add(lblEmail, 0, 4);
            tlpEtudiant.Controls.Add(txtEmail, 0, 5);
            tlpEtudiant.Controls.Add(lblTelephone, 1, 4);
            tlpEtudiant.Controls.Add(txtTelephone, 1, 5);
            tlpEtudiant.Controls.Add(lblFiliere, 2, 4);
            tlpEtudiant.Controls.Add(txtFiliere, 2, 5);
            tlpEtudiant.Dock = DockStyle.Fill;
            tlpEtudiant.Margin = new Padding(0);
            tlpEtudiant.RowCount = 7;
            tlpEtudiant.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpEtudiant.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpEtudiant.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpEtudiant.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpEtudiant.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpEtudiant.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpEtudiant.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEtudiant.Name = "tlpEtudiant";
            //
            // lblEtudiant
            //
            lblEtudiant.Text = "Choose the student";
            lblEtudiant.Name = "lblEtudiant";
            //
            // cmbEtudiant
            //
            cmbEtudiant.Dock = DockStyle.Fill;
            cmbEtudiant.Margin = new Padding(0, 0, 24, 0);
            cmbEtudiant.TabIndex = 1;
            cmbEtudiant.SelectionChangeCommitted += cmbEtudiant_SelectionChangeCommitted;
            cmbEtudiant.Name = "cmbEtudiant";
            //
            // lblNom
            //
            lblNom.Text = "Last name";
            lblNom.Name = "lblNom";
            //
            // txtNom
            //
            txtNom.Dock = DockStyle.Fill;
            txtNom.Margin = new Padding(0, 0, 24, 0);
            txtNom.TabIndex = 2;
            txtNom.ReadOnly = true;
            txtNom.Name = "txtNom";
            //
            // lblPrenom
            //
            lblPrenom.Text = "First name";
            lblPrenom.Name = "lblPrenom";
            //
            // txtPrenom
            //
            txtPrenom.Dock = DockStyle.Fill;
            txtPrenom.Margin = new Padding(0, 0, 24, 0);
            txtPrenom.TabIndex = 3;
            txtPrenom.ReadOnly = true;
            txtPrenom.Name = "txtPrenom";
            //
            // lblEmail
            //
            lblEmail.Text = "Email";
            lblEmail.Name = "lblEmail";
            //
            // txtEmail
            //
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Margin = new Padding(0, 0, 24, 0);
            txtEmail.TabIndex = 4;
            txtEmail.ReadOnly = true;
            txtEmail.Name = "txtEmail";
            //
            // lblTelephone
            //
            lblTelephone.Text = "Phone";
            lblTelephone.Name = "lblTelephone";
            //
            // txtTelephone
            //
            txtTelephone.Dock = DockStyle.Fill;
            txtTelephone.Margin = new Padding(0, 0, 24, 0);
            txtTelephone.TabIndex = 5;
            txtTelephone.ReadOnly = true;
            txtTelephone.Name = "txtTelephone";
            //
            // lblFiliere
            //
            lblFiliere.Text = "Field";
            lblFiliere.Name = "lblFiliere";
            //
            // txtFiliere
            //
            txtFiliere.Dock = DockStyle.Fill;
            txtFiliere.Margin = new Padding(0, 0, 0, 0);
            txtFiliere.TabIndex = 6;
            txtFiliere.ReadOnly = true;
            txtFiliere.Name = "txtFiliere";
            //
            // lblNiveau
            //
            lblNiveau.Text = "Level";
            lblNiveau.Name = "lblNiveau";
            //
            // txtNiveau
            //
            txtNiveau.Dock = DockStyle.Fill;
            txtNiveau.Margin = new Padding(0, 0, 0, 0);
            txtNiveau.TabIndex = 7;
            txtNiveau.ReadOnly = true;
            txtNiveau.Name = "txtNiveau";
            //
            // pnlEspace1
            //
            pnlEspace1.Dock = DockStyle.Top;
            pnlEspace1.Height = 24;
            pnlEspace1.Name = "pnlEspace1";
            //
            // pnlStage
            //
            pnlStage.Controls.Add(tlpStage);
            pnlStage.Controls.Add(lblTitreStage);
            pnlStage.Dock = DockStyle.Top;
            pnlStage.Height = 326;
            pnlStage.Padding = new Padding(26, 22, 26, 24);
            pnlStage.Name = "pnlStage";
            //
            // lblTitreStage
            //
            lblTitreStage.Text = "Internship";
            lblTitreStage.Name = "lblTitreStage";
            //
            // tlpStage
            //
            tlpStage.ColumnCount = 3;
            tlpStage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStage.Controls.Add(lblSujet, 0, 0);
            tlpStage.Controls.Add(txtSujet, 0, 1);
            tlpStage.SetColumnSpan(lblSujet, 2);
            tlpStage.SetColumnSpan(txtSujet, 2);
            tlpStage.Controls.Add(lblStatut, 2, 0);
            tlpStage.Controls.Add(txtStatut, 2, 1);
            tlpStage.Controls.Add(lblEntreprise, 0, 2);
            tlpStage.Controls.Add(txtEntreprise, 0, 3);
            tlpStage.Controls.Add(lblOffre, 1, 2);
            tlpStage.Controls.Add(txtOffre, 1, 3);
            tlpStage.Controls.Add(lblTypeStage, 2, 2);
            tlpStage.Controls.Add(txtTypeStage, 2, 3);
            tlpStage.Controls.Add(lblEncadrant, 0, 4);
            tlpStage.Controls.Add(txtEncadrant, 0, 5);
            tlpStage.Controls.Add(lblDateDebut, 1, 4);
            tlpStage.Controls.Add(txtDateDebut, 1, 5);
            tlpStage.Controls.Add(lblDateFin, 2, 4);
            tlpStage.Controls.Add(txtDateFin, 2, 5);
            tlpStage.Dock = DockStyle.Fill;
            tlpStage.Margin = new Padding(0);
            tlpStage.RowCount = 7;
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpStage.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStage.Name = "tlpStage";
            //
            // lblSujet
            //
            lblSujet.Text = "Topic";
            lblSujet.Name = "lblSujet";
            //
            // txtSujet
            //
            txtSujet.Dock = DockStyle.Fill;
            txtSujet.Margin = new Padding(0, 0, 24, 0);
            txtSujet.TabIndex = 8;
            txtSujet.ReadOnly = true;
            txtSujet.Name = "txtSujet";
            //
            // lblOffre
            //
            lblOffre.Text = "Offer";
            lblOffre.Name = "lblOffre";
            //
            // txtOffre
            //
            txtOffre.Dock = DockStyle.Fill;
            txtOffre.Margin = new Padding(0, 0, 24, 0);
            txtOffre.TabIndex = 9;
            txtOffre.ReadOnly = true;
            txtOffre.Name = "txtOffre";
            //
            // lblTypeStage
            //
            lblTypeStage.Text = "Internship type";
            lblTypeStage.Name = "lblTypeStage";
            //
            // txtTypeStage
            //
            txtTypeStage.Dock = DockStyle.Fill;
            txtTypeStage.Margin = new Padding(0, 0, 0, 0);
            txtTypeStage.TabIndex = 10;
            txtTypeStage.ReadOnly = true;
            txtTypeStage.Name = "txtTypeStage";
            //
            // lblStatut
            //
            lblStatut.Text = "Status";
            lblStatut.Name = "lblStatut";
            //
            // txtStatut
            //
            txtStatut.Dock = DockStyle.Fill;
            txtStatut.Margin = new Padding(0, 0, 0, 0);
            txtStatut.TabIndex = 11;
            txtStatut.ReadOnly = true;
            txtStatut.Name = "txtStatut";
            //
            // lblEntreprise
            //
            lblEntreprise.Text = "Company";
            lblEntreprise.Name = "lblEntreprise";
            //
            // txtEntreprise
            //
            txtEntreprise.Dock = DockStyle.Fill;
            txtEntreprise.Margin = new Padding(0, 0, 24, 0);
            txtEntreprise.TabIndex = 12;
            txtEntreprise.ReadOnly = true;
            txtEntreprise.Name = "txtEntreprise";
            //
            // lblEncadrant
            //
            lblEncadrant.Text = "Supervisor";
            lblEncadrant.Name = "lblEncadrant";
            //
            // txtEncadrant
            //
            txtEncadrant.Dock = DockStyle.Fill;
            txtEncadrant.Margin = new Padding(0, 0, 24, 0);
            txtEncadrant.TabIndex = 13;
            txtEncadrant.ReadOnly = true;
            txtEncadrant.Name = "txtEncadrant";
            //
            // lblDateDebut
            //
            lblDateDebut.Text = "Start";
            lblDateDebut.Name = "lblDateDebut";
            //
            // txtDateDebut
            //
            txtDateDebut.Dock = DockStyle.Fill;
            txtDateDebut.Margin = new Padding(0, 0, 24, 0);
            txtDateDebut.TabIndex = 14;
            txtDateDebut.ReadOnly = true;
            txtDateDebut.Name = "txtDateDebut";
            //
            // lblDateFin
            //
            lblDateFin.Text = "End";
            lblDateFin.Name = "lblDateFin";
            //
            // txtDateFin
            //
            txtDateFin.Dock = DockStyle.Fill;
            txtDateFin.Margin = new Padding(0, 0, 0, 0);
            txtDateFin.TabIndex = 15;
            txtDateFin.ReadOnly = true;
            txtDateFin.Name = "txtDateFin";
            //
            // pnlEspace2
            //
            pnlEspace2.Dock = DockStyle.Top;
            pnlEspace2.Height = 24;
            pnlEspace2.Name = "pnlEspace2";
            //
            // pnlEvaluation
            //
            pnlEvaluation.Controls.Add(tlpEvaluation);
            pnlEvaluation.Controls.Add(lblTitreEvaluation);
            pnlEvaluation.Dock = DockStyle.Top;
            pnlEvaluation.Height = 162;
            pnlEvaluation.Padding = new Padding(26, 22, 26, 24);
            pnlEvaluation.Name = "pnlEvaluation";
            //
            // lblTitreEvaluation
            //
            lblTitreEvaluation.Text = "Evaluation";
            lblTitreEvaluation.Name = "lblTitreEvaluation";
            //
            // tlpEvaluation
            //
            tlpEvaluation.ColumnCount = 4;
            tlpEvaluation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpEvaluation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpEvaluation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpEvaluation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpEvaluation.Controls.Add(lblDateEvaluation, 0, 0);
            tlpEvaluation.Controls.Add(txtDateEvaluation, 0, 1);
            tlpEvaluation.Controls.Add(lblNoteSoutenance, 1, 0);
            tlpEvaluation.Controls.Add(txtNoteSoutenance, 1, 1);
            tlpEvaluation.Controls.Add(lblNoteRapport, 2, 0);
            tlpEvaluation.Controls.Add(txtNoteRapport, 2, 1);
            tlpEvaluation.Controls.Add(lblMoyenne, 3, 0);
            tlpEvaluation.Controls.Add(txtMoyenne, 3, 1);
            tlpEvaluation.Dock = DockStyle.Fill;
            tlpEvaluation.Margin = new Padding(0);
            tlpEvaluation.RowCount = 3;
            tlpEvaluation.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpEvaluation.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpEvaluation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEvaluation.Name = "tlpEvaluation";
            //
            // lblDateEvaluation
            //
            lblDateEvaluation.Text = "Date";
            lblDateEvaluation.Name = "lblDateEvaluation";
            //
            // txtDateEvaluation
            //
            txtDateEvaluation.Dock = DockStyle.Fill;
            txtDateEvaluation.Margin = new Padding(0, 0, 24, 0);
            txtDateEvaluation.TabIndex = 16;
            txtDateEvaluation.ReadOnly = true;
            txtDateEvaluation.Name = "txtDateEvaluation";
            //
            // lblMoyenne
            //
            lblMoyenne.Text = "Average";
            lblMoyenne.Name = "lblMoyenne";
            //
            // txtMoyenne
            //
            txtMoyenne.Dock = DockStyle.Fill;
            txtMoyenne.Margin = new Padding(0, 0, 0, 0);
            txtMoyenne.TabIndex = 17;
            txtMoyenne.ReadOnly = true;
            txtMoyenne.Name = "txtMoyenne";
            //
            // lblNoteSoutenance
            //
            lblNoteSoutenance.Text = "Defence grade";
            lblNoteSoutenance.Name = "lblNoteSoutenance";
            //
            // txtNoteSoutenance
            //
            txtNoteSoutenance.Dock = DockStyle.Fill;
            txtNoteSoutenance.Margin = new Padding(0, 0, 24, 0);
            txtNoteSoutenance.TabIndex = 18;
            txtNoteSoutenance.ReadOnly = true;
            txtNoteSoutenance.Name = "txtNoteSoutenance";
            //
            // lblNoteRapport
            //
            lblNoteRapport.Text = "Report grade";
            lblNoteRapport.Name = "lblNoteRapport";
            //
            // txtNoteRapport
            //
            txtNoteRapport.Dock = DockStyle.Fill;
            txtNoteRapport.Margin = new Padding(0, 0, 24, 0);
            txtNoteRapport.TabIndex = 19;
            txtNoteRapport.ReadOnly = true;
            txtNoteRapport.Name = "txtNoteRapport";
            //
            // pnlEspace3
            //
            pnlEspace3.Dock = DockStyle.Top;
            pnlEspace3.Height = 24;
            pnlEspace3.Name = "pnlEspace3";
            //
            // pnlListe
            //
            pnlListe.Controls.Add(dgvStagesEtudiant);
            pnlListe.Controls.Add(lblStagesEtudiant);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Padding = new Padding(26, 22, 26, 24);
            pnlListe.TabIndex = 2;
            pnlListe.Name = "pnlListe";
            //
            // lblStagesEtudiant
            //
            lblStagesEtudiant.Text = "All the student's internships";
            lblStagesEtudiant.Name = "lblStagesEtudiant";
            //
            // dgvStagesEtudiant
            //
            dgvStagesEtudiant.LigneChoisie += dgvStagesEtudiant_LigneChoisie;
            dgvStagesEtudiant.MontrerAuClic = pnlStage;
            dgvStagesEtudiant.Name = "dgvStagesEtudiant";
            //
            // frmFicheEtudiant
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1040, 700);
            Controls.Add(pnlContenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmFicheEtudiant";
            Text = "Student record";
            Load += frmFicheEtudiant_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStagesEtudiant).EndInit();
            pnlContenu.ResumeLayout(false);
            pnlEtudiant.ResumeLayout(false);
            tlpEtudiant.ResumeLayout(false);
            pnlEspace1.ResumeLayout(false);
            pnlStage.ResumeLayout(false);
            tlpStage.ResumeLayout(false);
            pnlEspace2.ResumeLayout(false);
            pnlEvaluation.ResumeLayout(false);
            tlpEvaluation.ResumeLayout(false);
            pnlEspace3.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            pnlContenu.PerformLayout();
            pnlEtudiant.PerformLayout();
            tlpEtudiant.PerformLayout();
            pnlEspace1.PerformLayout();
            pnlStage.PerformLayout();
            tlpStage.PerformLayout();
            pnlEspace2.PerformLayout();
            pnlEvaluation.PerformLayout();
            tlpEvaluation.PerformLayout();
            pnlEspace3.PerformLayout();
            pnlListe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PanneauDefilant pnlContenu;
        private Carte pnlEtudiant;
        private TitreCarte lblTitreEtudiant;
        private PanneauChamps tlpEtudiant;
        private Etiquette lblEtudiant;
        private ListeDeroulante cmbEtudiant;
        private Etiquette lblNom;
        private ChampTexte txtNom;
        private Etiquette lblPrenom;
        private ChampTexte txtPrenom;
        private Etiquette lblEmail;
        private ChampTexte txtEmail;
        private Etiquette lblTelephone;
        private ChampTexte txtTelephone;
        private Etiquette lblFiliere;
        private ChampTexte txtFiliere;
        private Etiquette lblNiveau;
        private ChampTexte txtNiveau;
        private Panel pnlEspace1;
        private Carte pnlStage;
        private TitreCarte lblTitreStage;
        private PanneauChamps tlpStage;
        private Etiquette lblSujet;
        private ChampTexte txtSujet;
        private Etiquette lblOffre;
        private ChampTexte txtOffre;
        private Etiquette lblTypeStage;
        private ChampTexte txtTypeStage;
        private Etiquette lblStatut;
        private ChampTexte txtStatut;
        private Etiquette lblEntreprise;
        private ChampTexte txtEntreprise;
        private Etiquette lblEncadrant;
        private ChampTexte txtEncadrant;
        private Etiquette lblDateDebut;
        private ChampTexte txtDateDebut;
        private Etiquette lblDateFin;
        private ChampTexte txtDateFin;
        private Panel pnlEspace2;
        private Carte pnlEvaluation;
        private TitreCarte lblTitreEvaluation;
        private PanneauChamps tlpEvaluation;
        private Etiquette lblDateEvaluation;
        private ChampTexte txtDateEvaluation;
        private Etiquette lblMoyenne;
        private ChampTexte txtMoyenne;
        private Etiquette lblNoteSoutenance;
        private ChampTexte txtNoteSoutenance;
        private Etiquette lblNoteRapport;
        private ChampTexte txtNoteRapport;
        private Panel pnlEspace3;
        private Carte pnlListe;
        private TitreCarte lblStagesEtudiant;
        private Grille dgvStagesEtudiant;
    }
}
