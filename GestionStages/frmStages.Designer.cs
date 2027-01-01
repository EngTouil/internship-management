namespace GestionStages
{
    partial class frmStages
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
            lblOffre = new Etiquette();
            cmbOffre = new ListeDeroulante();
            lblEncadrant = new Etiquette();
            cmbEncadrant = new ListeDeroulante();
            lblSujet = new Etiquette();
            txtSujet = new ChampTexte();
            lblDateDebut = new Etiquette();
            dtpDateDebut = new ChampDate();
            lblDateFin = new Etiquette();
            dtpDateFin = new ChampDate();
            lblStatut = new Etiquette();
            txtStatut = new ChampTexte();
            lblEtudiants = new Etiquette();
            pnlEtudiants = new CadreListe();
            clbEtudiants = new ListeACocher();
            flpBoutons = new FlowLayoutPanel();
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
            dgvStages = new Grille();
            pnlContenu.SuspendLayout();
            pnlFormulaire.SuspendLayout();
            tlpChamps.SuspendLayout();
            pnlEtudiants.SuspendLayout();
            flpBoutons.SuspendLayout();
            pnlEspace.SuspendLayout();
            pnlListe.SuspendLayout();
            pnlOutils.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStages).BeginInit();
            SuspendLayout();
            //
            // pnlContenu
            //
            pnlContenu.Controls.Add(pnlListe);
            pnlContenu.Controls.Add(pnlEspace);
            pnlContenu.Controls.Add(pnlFormulaire);
            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.HauteurMini = 900;
            pnlContenu.Padding = new Padding(32, 8, 32, 28);
            pnlContenu.Name = "pnlContenu";
            //
            // pnlFormulaire
            //
            pnlFormulaire.Controls.Add(tlpChamps);
            pnlFormulaire.Controls.Add(flpBoutons);
            pnlFormulaire.Controls.Add(lblTitreFormulaire);
            pnlFormulaire.Dock = DockStyle.Top;
            pnlFormulaire.Height = 382;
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
            tlpChamps.ColumnCount = 3;
            tlpChamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpChamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpChamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpChamps.Controls.Add(lblOffre, 0, 0);
            tlpChamps.Controls.Add(cmbOffre, 0, 1);
            tlpChamps.Controls.Add(lblEncadrant, 1, 0);
            tlpChamps.Controls.Add(cmbEncadrant, 1, 1);
            tlpChamps.Controls.Add(lblSujet, 0, 2);
            tlpChamps.Controls.Add(txtSujet, 0, 3);
            tlpChamps.SetColumnSpan(lblSujet, 2);
            tlpChamps.SetColumnSpan(txtSujet, 2);
            tlpChamps.Controls.Add(lblDateDebut, 0, 4);
            tlpChamps.Controls.Add(dtpDateDebut, 0, 5);
            tlpChamps.Controls.Add(lblDateFin, 1, 4);
            tlpChamps.Controls.Add(dtpDateFin, 1, 5);
            tlpChamps.Controls.Add(lblStatut, 2, 4);
            tlpChamps.Controls.Add(txtStatut, 2, 5);
            tlpChamps.Controls.Add(lblEtudiants, 2, 0);
            tlpChamps.Controls.Add(pnlEtudiants, 2, 1);
            tlpChamps.SetRowSpan(pnlEtudiants, 3);
            tlpChamps.Dock = DockStyle.Fill;
            tlpChamps.Margin = new Padding(0);
            tlpChamps.RowCount = 7;
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChamps.TabIndex = 0;
            tlpChamps.Name = "tlpChamps";
            //
            // lblOffre
            //
            lblOffre.Text = "Offer *";
            lblOffre.Name = "lblOffre";
            //
            // cmbOffre
            //
            cmbOffre.Dock = DockStyle.Fill;
            cmbOffre.Margin = new Padding(0, 0, 24, 0);
            cmbOffre.TabIndex = 1;
            cmbOffre.Name = "cmbOffre";
            //
            // lblEncadrant
            //
            lblEncadrant.Text = "Supervisor *";
            lblEncadrant.Name = "lblEncadrant";
            //
            // cmbEncadrant
            //
            cmbEncadrant.Dock = DockStyle.Fill;
            cmbEncadrant.Margin = new Padding(0, 0, 24, 0);
            cmbEncadrant.TabIndex = 2;
            cmbEncadrant.Name = "cmbEncadrant";
            //
            // lblSujet
            //
            lblSujet.Text = "Topic *";
            lblSujet.Name = "lblSujet";
            //
            // txtSujet
            //
            txtSujet.Dock = DockStyle.Fill;
            txtSujet.Margin = new Padding(0, 0, 24, 0);
            txtSujet.TabIndex = 3;
            txtSujet.MaxLength = 200;
            txtSujet.Name = "txtSujet";
            //
            // lblDateDebut
            //
            lblDateDebut.Text = "Start date";
            lblDateDebut.Name = "lblDateDebut";
            //
            // dtpDateDebut
            //
            dtpDateDebut.Dock = DockStyle.Fill;
            dtpDateDebut.Margin = new Padding(0, 0, 24, 0);
            dtpDateDebut.TabIndex = 4;
            dtpDateDebut.ValueChanged += Dates_ValueChanged;
            dtpDateDebut.Name = "dtpDateDebut";
            //
            // lblDateFin
            //
            lblDateFin.Text = "End date";
            lblDateFin.Name = "lblDateFin";
            //
            // dtpDateFin
            //
            dtpDateFin.Dock = DockStyle.Fill;
            dtpDateFin.Margin = new Padding(0, 0, 24, 0);
            dtpDateFin.TabIndex = 5;
            dtpDateFin.ValueChanged += Dates_ValueChanged;
            dtpDateFin.Name = "dtpDateFin";
            //
            // lblStatut
            //
            lblStatut.Text = "Status (from the dates)";
            lblStatut.Name = "lblStatut";
            //
            // txtStatut
            //
            txtStatut.Dock = DockStyle.Fill;
            txtStatut.Margin = new Padding(0, 0, 0, 0);
            txtStatut.TabIndex = 6;
            txtStatut.ReadOnly = true;
            txtStatut.Name = "txtStatut";
            //
            // lblEtudiants
            //
            lblEtudiants.Text = "Students of the internship *";
            lblEtudiants.Name = "lblEtudiants";
            //
            // pnlEtudiants
            //
            pnlEtudiants.Controls.Add(clbEtudiants);
            pnlEtudiants.Dock = DockStyle.Fill;
            pnlEtudiants.Margin = new Padding(0);
            pnlEtudiants.Padding = new Padding(10, 6, 4, 6);
            pnlEtudiants.TabIndex = 7;
            pnlEtudiants.Name = "pnlEtudiants";
            //
            // clbEtudiants
            //
            clbEtudiants.Dock = DockStyle.Fill;
            clbEtudiants.TabIndex = 0;
            clbEtudiants.Name = "clbEtudiants";
            //
            // flpBoutons
            //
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
            // btnModifier
            //
            btnModifier.BackColor = Color.FromArgb(109, 74, 232);
            btnModifier.ForeColor = Color.FromArgb(255, 255, 255);
            btnModifier.Margin = new Padding(0, 0, 10, 0);
            btnModifier.Size = new Size(140, 38);
            btnModifier.TabIndex = 8;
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
            btnSupprimer.Size = new Size(160, 38);
            btnSupprimer.TabIndex = 9;
            btnSupprimer.Text = "Cancel internship";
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
            btnVider.TabIndex = 10;
            btnVider.Text = "Close";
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
            pnlListe.Controls.Add(dgvStages);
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
            lblTitreListe.Text = "List of internships";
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
            // dgvStages
            //
            dgvStages.TabIndex = 1;
            dgvStages.LigneChoisie += dgvStages_LigneChoisie;
            dgvStages.DataBindingComplete += dgvStages_DataBindingComplete;
            dgvStages.MontrerAuClic = pnlFormulaire;
            dgvStages.Name = "dgvStages";
            //
            // frmStages
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1040, 700);
            Controls.Add(pnlContenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmStages";
            Text = "Internship tracking";
            Load += frmStages_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStages).EndInit();
            pnlContenu.ResumeLayout(false);
            pnlFormulaire.ResumeLayout(false);
            tlpChamps.ResumeLayout(false);
            pnlEtudiants.ResumeLayout(false);
            flpBoutons.ResumeLayout(false);
            pnlEspace.ResumeLayout(false);
            pnlListe.ResumeLayout(false);
            pnlOutils.ResumeLayout(false);
            pnlContenu.PerformLayout();
            pnlFormulaire.PerformLayout();
            tlpChamps.PerformLayout();
            pnlEtudiants.PerformLayout();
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
        private Etiquette lblOffre;
        private ListeDeroulante cmbOffre;
        private Etiquette lblEncadrant;
        private ListeDeroulante cmbEncadrant;
        private Etiquette lblSujet;
        private ChampTexte txtSujet;
        private Etiquette lblDateDebut;
        private ChampDate dtpDateDebut;
        private Etiquette lblDateFin;
        private ChampDate dtpDateFin;
        private Etiquette lblStatut;
        private ChampTexte txtStatut;
        private Etiquette lblEtudiants;
        private CadreListe pnlEtudiants;
        private ListeACocher clbEtudiants;
        private FlowLayoutPanel flpBoutons;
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
        private Grille dgvStages;
    }
}
