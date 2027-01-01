namespace GestionStages
{
    partial class frmEvaluations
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
            pnlFormulaire = new Carte();
            lblTitreFormulaire = new TitreCarte();
            tlpChamps = new PanneauChamps();
            lblStage = new Etiquette();
            cmbStage = new ListeDeroulante();
            lblDateEvaluation = new Etiquette();
            dtpDateEvaluation = new ChampDate();
            lblNoteSoutenance = new Etiquette();
            txtNoteSoutenance = new ChampTexte();
            lblNoteRapport = new Etiquette();
            txtNoteRapport = new ChampTexte();
            flpBoutons = new FlowLayoutPanel();
            btnAjouter = new BoutonRond();
            btnModifier = new BoutonRond();
            btnSupprimer = new BoutonRond();
            btnVider = new BoutonRond();
            pnlEspace = new Panel();
            pnlListe = new Carte();
            pnlOutils = new Panel();
            lblTitreListe = new TexteGauche();
            lblTotal = new TexteGauche();
            txtRecherche = new ChampRecherche();
            txtId = new TextBox();
            dgvEvaluations = new Grille();
            pnlContenu.SuspendLayout();
            pnlFormulaire.SuspendLayout();
            tlpChamps.SuspendLayout();
            flpBoutons.SuspendLayout();
            pnlEspace.SuspendLayout();
            pnlListe.SuspendLayout();
            pnlOutils.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEvaluations).BeginInit();
            SuspendLayout();
            //
            // pnlContenu
            //
            pnlContenu.Controls.Add(pnlListe);
            pnlContenu.Controls.Add(pnlEspace);
            pnlContenu.Controls.Add(pnlFormulaire);
            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.HauteurMini = 780;
            pnlContenu.Padding = new Padding(32, 8, 32, 28);
            pnlContenu.Name = "pnlContenu";
            //
            // pnlFormulaire
            //
            pnlFormulaire.Controls.Add(tlpChamps);
            pnlFormulaire.Controls.Add(flpBoutons);
            pnlFormulaire.Controls.Add(lblTitreFormulaire);
            pnlFormulaire.Dock = DockStyle.Top;
            pnlFormulaire.Height = 300;
            pnlFormulaire.Padding = new Padding(26, 22, 26, 24);
            pnlFormulaire.TabIndex = 0;
            pnlFormulaire.Name = "pnlFormulaire";
            //
            // lblTitreFormulaire
            //
            lblTitreFormulaire.Text = "Details";
            lblTitreFormulaire.Name = "lblTitreFormulaire";
            //
            // tlpChamps
            //
            tlpChamps.ColumnCount = 2;
            tlpChamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpChamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpChamps.Controls.Add(lblStage, 0, 0);
            tlpChamps.Controls.Add(cmbStage, 0, 1);
            tlpChamps.Controls.Add(lblDateEvaluation, 1, 0);
            tlpChamps.Controls.Add(dtpDateEvaluation, 1, 1);
            tlpChamps.Controls.Add(lblNoteSoutenance, 0, 2);
            tlpChamps.Controls.Add(txtNoteSoutenance, 0, 3);
            tlpChamps.Controls.Add(lblNoteRapport, 1, 2);
            tlpChamps.Controls.Add(txtNoteRapport, 1, 3);
            tlpChamps.Dock = DockStyle.Fill;
            tlpChamps.Margin = new Padding(0);
            tlpChamps.RowCount = 5;
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChamps.TabIndex = 0;
            tlpChamps.Name = "tlpChamps";
            //
            // lblStage
            //
            lblStage.Text = "Finished internship *";
            lblStage.Name = "lblStage";
            //
            // cmbStage
            //
            cmbStage.Dock = DockStyle.Fill;
            cmbStage.Margin = new Padding(0, 0, 24, 0);
            cmbStage.TabIndex = 1;
            cmbStage.Name = "cmbStage";
            //
            // lblDateEvaluation
            //
            lblDateEvaluation.Text = "Evaluation date";
            lblDateEvaluation.Name = "lblDateEvaluation";
            //
            // dtpDateEvaluation
            //
            dtpDateEvaluation.Dock = DockStyle.Fill;
            dtpDateEvaluation.Margin = new Padding(0, 0, 0, 0);
            dtpDateEvaluation.TabIndex = 2;
            dtpDateEvaluation.Name = "dtpDateEvaluation";
            //
            // lblNoteSoutenance
            //
            lblNoteSoutenance.Text = "Defence grade (/20) *";
            lblNoteSoutenance.Name = "lblNoteSoutenance";
            //
            // txtNoteSoutenance
            //
            txtNoteSoutenance.Dock = DockStyle.Fill;
            txtNoteSoutenance.Margin = new Padding(0, 0, 24, 0);
            txtNoteSoutenance.TabIndex = 3;
            txtNoteSoutenance.MaxLength = 5;
            txtNoteSoutenance.Name = "txtNoteSoutenance";
            //
            // lblNoteRapport
            //
            lblNoteRapport.Text = "Report grade (/20) *";
            lblNoteRapport.Name = "lblNoteRapport";
            //
            // txtNoteRapport
            //
            txtNoteRapport.Dock = DockStyle.Fill;
            txtNoteRapport.Margin = new Padding(0, 0, 0, 0);
            txtNoteRapport.TabIndex = 4;
            txtNoteRapport.MaxLength = 5;
            txtNoteRapport.Name = "txtNoteRapport";
            //
            // flpBoutons
            //
            flpBoutons.Controls.Add(btnAjouter);
            flpBoutons.Controls.Add(btnModifier);
            flpBoutons.Controls.Add(btnSupprimer);
            flpBoutons.Controls.Add(btnVider);
            flpBoutons.Dock = DockStyle.Bottom;
            flpBoutons.Height = 40;
            flpBoutons.Margin = new Padding(0);
            flpBoutons.WrapContents = false;
            flpBoutons.TabIndex = 1;
            flpBoutons.Name = "flpBoutons";
            //
            // btnAjouter
            //
            btnAjouter.BackColor = Color.FromArgb(109, 74, 232);
            btnAjouter.ForeColor = Color.FromArgb(255, 255, 255);
            btnAjouter.Margin = new Padding(0, 0, 10, 0);
            btnAjouter.Size = new Size(140, 38);
            btnAjouter.TabIndex = 5;
            btnAjouter.Text = "Add";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            btnAjouter.Name = "btnAjouter";
            //
            // btnModifier
            //
            btnModifier.BackColor = Color.FromArgb(109, 74, 232);
            btnModifier.ForeColor = Color.FromArgb(255, 255, 255);
            btnModifier.Margin = new Padding(0, 0, 10, 0);
            btnModifier.Size = new Size(140, 38);
            btnModifier.TabIndex = 6;
            btnModifier.Text = "Edit";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            btnModifier.Name = "btnModifier";
            //
            // btnSupprimer
            //
            btnSupprimer.BackColor = Color.FromArgb(233, 231, 241);
            btnSupprimer.ForeColor = Color.FromArgb(190, 30, 30);
            btnSupprimer.Margin = new Padding(0, 0, 10, 0);
            btnSupprimer.Size = new Size(140, 38);
            btnSupprimer.TabIndex = 7;
            btnSupprimer.Text = "Delete";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            btnSupprimer.Name = "btnSupprimer";
            //
            // btnVider
            //
            btnVider.BackColor = Color.FromArgb(233, 231, 241);
            btnVider.ForeColor = Color.FromArgb(39, 39, 42);
            btnVider.Margin = new Padding(0, 0, 10, 0);
            btnVider.Size = new Size(140, 38);
            btnVider.TabIndex = 8;
            btnVider.Text = "New";
            btnVider.UseVisualStyleBackColor = false;
            btnVider.Click += btnVider_Click;
            btnVider.Name = "btnVider";
            //
            // pnlEspace
            //
            pnlEspace.Dock = DockStyle.Top;
            pnlEspace.Height = 24;
            pnlEspace.Name = "pnlEspace";
            //
            // pnlListe
            //
            pnlListe.Controls.Add(dgvEvaluations);
            pnlListe.Controls.Add(pnlOutils);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Padding = new Padding(26, 22, 26, 24);
            pnlListe.TabIndex = 1;
            pnlListe.Name = "pnlListe";
            //
            // pnlOutils
            //
            pnlOutils.Controls.Add(txtRecherche);
            pnlOutils.Controls.Add(lblTotal);
            pnlOutils.Controls.Add(lblTitreListe);
            pnlOutils.Controls.Add(txtId);
            pnlOutils.Dock = DockStyle.Top;
            pnlOutils.Height = 50;
            pnlOutils.Padding = new Padding(0, 0, 0, 12);
            pnlOutils.TabIndex = 0;
            pnlOutils.Name = "pnlOutils";
            //
            // lblTitreListe
            //
            lblTitreListe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitreListe.ForeColor = Color.FromArgb(11, 11, 12);
            lblTitreListe.Text = "List of evaluations";
            lblTitreListe.Name = "lblTitreListe";
            //
            // lblTotal
            //
            lblTotal.ForeColor = Color.FromArgb(95, 95, 104);
            lblTotal.Padding = new Padding(14, 2, 0, 0);
            lblTotal.Text = "0";
            lblTotal.Name = "lblTotal";
            //
            // txtRecherche
            //
            txtRecherche.Dock = DockStyle.Right;
            txtRecherche.PlaceholderText = "Search...";
            txtRecherche.TabIndex = 0;
            txtRecherche.Width = 320;
            txtRecherche.RechercheDemandee += txtRecherche_RechercheDemandee;
            txtRecherche.Name = "txtRecherche";
            //
            // txtId
            //
            txtId.Location = new Point(0, 0);
            txtId.ReadOnly = true;
            txtId.Size = new Size(60, 25);
            txtId.TabStop = false;
            txtId.Visible = false;
            txtId.Name = "txtId";
            //
            // dgvEvaluations
            //
            dgvEvaluations.TabIndex = 1;
            dgvEvaluations.LigneChoisie += dgvEvaluations_LigneChoisie;
            dgvEvaluations.DataBindingComplete += dgvEvaluations_DataBindingComplete;
            dgvEvaluations.MontrerAuClic = pnlFormulaire;
            dgvEvaluations.Name = "dgvEvaluations";
            //
            // frmEvaluations
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1040, 700);
            Controls.Add(pnlContenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmEvaluations";
            Text = "Evaluations";
            Load += frmEvaluations_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEvaluations).EndInit();
            pnlContenu.ResumeLayout(false);
            pnlFormulaire.ResumeLayout(false);
            tlpChamps.ResumeLayout(false);
            flpBoutons.ResumeLayout(false);
            pnlEspace.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            pnlOutils.ResumeLayout(false);
            pnlContenu.PerformLayout();
            pnlFormulaire.PerformLayout();
            tlpChamps.PerformLayout();
            flpBoutons.PerformLayout();
            pnlEspace.PerformLayout();
            pnlListe.PerformLayout();
            pnlOutils.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PanneauDefilant pnlContenu;
        private Carte pnlFormulaire;
        private TitreCarte lblTitreFormulaire;
        private PanneauChamps tlpChamps;
        private Etiquette lblStage;
        private ListeDeroulante cmbStage;
        private Etiquette lblDateEvaluation;
        private ChampDate dtpDateEvaluation;
        private Etiquette lblNoteSoutenance;
        private ChampTexte txtNoteSoutenance;
        private Etiquette lblNoteRapport;
        private ChampTexte txtNoteRapport;
        private FlowLayoutPanel flpBoutons;
        private BoutonRond btnAjouter;
        private BoutonRond btnModifier;
        private BoutonRond btnSupprimer;
        private BoutonRond btnVider;
        private Panel pnlEspace;
        private Carte pnlListe;
        private Panel pnlOutils;
        private TexteGauche lblTitreListe;
        private TexteGauche lblTotal;
        private ChampRecherche txtRecherche;
        private TextBox txtId;
        private Grille dgvEvaluations;
    }
}
