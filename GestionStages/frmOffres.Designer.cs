namespace GestionStages
{
    partial class frmOffres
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
            lblEntreprise = new Etiquette();
            cmbEntreprise = new ListeDeroulante();
            lblTitre = new Etiquette();
            txtTitre = new ChampTexte();
            lblTypeStage = new Etiquette();
            cmbTypeStage = new ListeDeroulante();
            lblDureeMois = new Etiquette();
            txtDureeMois = new ChampTexte();
            lblNbPlaces = new Etiquette();
            txtNbPlaces = new ChampTexte();
            lblDescription = new Etiquette();
            txtDescription = new ChampTexte();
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
            dgvOffres = new Grille();
            pnlContenu.SuspendLayout();
            pnlFormulaire.SuspendLayout();
            tlpChamps.SuspendLayout();
            flpBoutons.SuspendLayout();
            pnlEspace.SuspendLayout();
            pnlListe.SuspendLayout();
            pnlOutils.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOffres).BeginInit();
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
            pnlFormulaire.Height = 410;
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
            tlpChamps.Controls.Add(lblEntreprise, 0, 0);
            tlpChamps.Controls.Add(cmbEntreprise, 0, 1);
            tlpChamps.Controls.Add(lblTitre, 1, 0);
            tlpChamps.Controls.Add(txtTitre, 1, 1);
            tlpChamps.SetColumnSpan(lblTitre, 2);
            tlpChamps.SetColumnSpan(txtTitre, 2);
            tlpChamps.Controls.Add(lblTypeStage, 0, 2);
            tlpChamps.Controls.Add(cmbTypeStage, 0, 3);
            tlpChamps.Controls.Add(lblDureeMois, 1, 2);
            tlpChamps.Controls.Add(txtDureeMois, 1, 3);
            tlpChamps.Controls.Add(lblNbPlaces, 2, 2);
            tlpChamps.Controls.Add(txtNbPlaces, 2, 3);
            tlpChamps.Controls.Add(lblDescription, 0, 4);
            tlpChamps.Controls.Add(txtDescription, 0, 5);
            tlpChamps.SetColumnSpan(lblDescription, 3);
            tlpChamps.SetColumnSpan(txtDescription, 3);
            tlpChamps.Dock = DockStyle.Fill;
            tlpChamps.Margin = new Padding(0);
            tlpChamps.RowCount = 7;
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpChamps.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChamps.TabIndex = 0;
            tlpChamps.Name = "tlpChamps";
            //
            // lblEntreprise
            //
            lblEntreprise.Text = "Company *";
            lblEntreprise.Name = "lblEntreprise";
            //
            // cmbEntreprise
            //
            cmbEntreprise.Dock = DockStyle.Fill;
            cmbEntreprise.Margin = new Padding(0, 0, 24, 0);
            cmbEntreprise.TabIndex = 1;
            cmbEntreprise.Name = "cmbEntreprise";
            //
            // lblTitre
            //
            lblTitre.Text = "Title *";
            lblTitre.Name = "lblTitre";
            //
            // txtTitre
            //
            txtTitre.Dock = DockStyle.Fill;
            txtTitre.Margin = new Padding(0, 0, 0, 0);
            txtTitre.TabIndex = 2;
            txtTitre.MaxLength = 100;
            txtTitre.Name = "txtTitre";
            //
            // lblTypeStage
            //
            lblTypeStage.Text = "Internship type";
            lblTypeStage.Name = "lblTypeStage";
            //
            // cmbTypeStage
            //
            cmbTypeStage.Dock = DockStyle.Fill;
            cmbTypeStage.Margin = new Padding(0, 0, 24, 0);
            cmbTypeStage.TabIndex = 3;
            cmbTypeStage.Name = "cmbTypeStage";
            //
            // lblDureeMois
            //
            lblDureeMois.Text = "Length (months)";
            lblDureeMois.Name = "lblDureeMois";
            //
            // txtDureeMois
            //
            txtDureeMois.Dock = DockStyle.Fill;
            txtDureeMois.Margin = new Padding(0, 0, 24, 0);
            txtDureeMois.TabIndex = 4;
            txtDureeMois.MaxLength = 3;
            txtDureeMois.Name = "txtDureeMois";
            //
            // lblNbPlaces
            //
            lblNbPlaces.Text = "Places (empty = no limit)";
            lblNbPlaces.Name = "lblNbPlaces";
            //
            // txtNbPlaces
            //
            txtNbPlaces.Dock = DockStyle.Fill;
            txtNbPlaces.Margin = new Padding(0, 0, 0, 0);
            txtNbPlaces.TabIndex = 5;
            txtNbPlaces.MaxLength = 3;
            txtNbPlaces.Name = "txtNbPlaces";
            //
            // lblDescription
            //
            lblDescription.Text = "Description";
            lblDescription.Name = "lblDescription";
            //
            // txtDescription
            //
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Margin = new Padding(0, 0, 0, 0);
            txtDescription.TabIndex = 6;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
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
            btnAjouter.TabIndex = 7;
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
            btnSupprimer.Size = new Size(140, 38);
            btnSupprimer.TabIndex = 9;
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
            btnVider.TabIndex = 10;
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
            pnlListe.Controls.Add(dgvOffres);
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
            lblTitreListe.Text = "List of offers";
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
            // dgvOffres
            //
            dgvOffres.TabIndex = 1;
            dgvOffres.LigneChoisie += dgvOffres_LigneChoisie;
            dgvOffres.DataBindingComplete += dgvOffres_DataBindingComplete;
            dgvOffres.MontrerAuClic = pnlFormulaire;
            dgvOffres.Name = "dgvOffres";
            //
            // frmOffres
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1040, 700);
            Controls.Add(pnlContenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmOffres";
            Text = "Internship offers";
            Load += frmOffres_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOffres).EndInit();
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
        private Etiquette lblEntreprise;
        private ListeDeroulante cmbEntreprise;
        private Etiquette lblTitre;
        private ChampTexte txtTitre;
        private Etiquette lblTypeStage;
        private ListeDeroulante cmbTypeStage;
        private Etiquette lblDureeMois;
        private ChampTexte txtDureeMois;
        private Etiquette lblNbPlaces;
        private ChampTexte txtNbPlaces;
        private Etiquette lblDescription;
        private ChampTexte txtDescription;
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
        private Grille dgvOffres;
    }
}
