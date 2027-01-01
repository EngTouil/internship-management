namespace GestionStages
{
    partial class frmAccueil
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
            pnlBienvenue = new Carte();
            lblBonjour = new Label();
            lblPhrase = new Label();
            pnlEspace = new Panel();
            pnlEtape = new Carte();
            lblEtape = new Label();
            pnlEspace2 = new Panel();
            tlpChiffres = new PanneauChamps();
            crtEtudiants = new CarteChiffre();
            crtSansStage = new CarteChiffre();
            crtEnCours = new CarteChiffre();
            crtPrevus = new CarteChiffre();
            crtEntreprises = new CarteChiffre();
            crtOffres = new CarteChiffre();
            crtEncadrants = new CarteChiffre();
            crtMoyenne = new CarteChiffre();
            pnlContenu.SuspendLayout();
            pnlBienvenue.SuspendLayout();
            pnlEspace.SuspendLayout();
            pnlEtape.SuspendLayout();
            pnlEspace2.SuspendLayout();
            tlpChiffres.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenu
            //
            pnlContenu.HauteurMini = 575;
            pnlContenu.Controls.Add(tlpChiffres);
            pnlContenu.Controls.Add(pnlEspace2);
            pnlContenu.Controls.Add(pnlEtape);
            pnlContenu.Controls.Add(pnlEspace);
            pnlContenu.Controls.Add(pnlBienvenue);
            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.Padding = new Padding(32, 8, 32, 28);
            pnlContenu.Name = "pnlContenu";
            //
            // pnlBienvenue
            //
            pnlBienvenue.Controls.Add(lblPhrase);
            pnlBienvenue.Controls.Add(lblBonjour);
            pnlBienvenue.BackColor = Color.FromArgb(23, 19, 43);
            pnlBienvenue.Dock = DockStyle.Top;
            pnlBienvenue.Height = 130;
            pnlBienvenue.Padding = new Padding(28, 28, 28, 20);
            pnlBienvenue.Name = "pnlBienvenue";
            //
            // lblBonjour
            //
            lblBonjour.BackColor = Color.FromArgb(23, 19, 43);
            lblBonjour.Dock = DockStyle.Top;
            lblBonjour.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBonjour.ForeColor = Color.FromArgb(255, 255, 255);
            lblBonjour.Height = 44;
            lblBonjour.Text = "Hello";
            lblBonjour.Name = "lblBonjour";
            //
            // lblPhrase
            //
            lblPhrase.BackColor = Color.FromArgb(23, 19, 43);
            lblPhrase.Dock = DockStyle.Top;
            lblPhrase.Font = new Font("Segoe UI", 11F);
            lblPhrase.ForeColor = Color.FromArgb(207, 200, 238);
            lblPhrase.Height = 30;
            lblPhrase.Text = "Here is where the internships stand today.";
            lblPhrase.Name = "lblPhrase";
            //
            // pnlEspace
            //
            pnlEspace.Dock = DockStyle.Top;
            pnlEspace.Height = 16;
            pnlEspace.Name = "pnlEspace";
            //
            // pnlEtape
            //
            pnlEtape.Controls.Add(lblEtape);
            pnlEtape.Dock = DockStyle.Top;
            pnlEtape.Height = 52;
            pnlEtape.Padding = new Padding(20, 4, 20, 4);
            pnlEtape.Visible = false;
            pnlEtape.Name = "pnlEtape";
            //
            // lblEtape
            //
            lblEtape.Dock = DockStyle.Fill;
            lblEtape.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblEtape.ForeColor = Color.FromArgb(85, 51, 204);
            lblEtape.Text = "";
            lblEtape.TextAlign = ContentAlignment.MiddleLeft;
            lblEtape.Name = "lblEtape";
            //
            // pnlEspace2
            //
            pnlEspace2.Dock = DockStyle.Top;
            pnlEspace2.Height = 16;
            pnlEspace2.Visible = false;
            pnlEspace2.Name = "pnlEspace2";
            //
            // tlpChiffres
            //
            tlpChiffres.ColumnCount = 4;
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpChiffres.Controls.Add(crtEtudiants, 0, 0);
            tlpChiffres.Controls.Add(crtSansStage, 1, 0);
            tlpChiffres.Controls.Add(crtEnCours, 2, 0);
            tlpChiffres.Controls.Add(crtPrevus, 3, 0);
            tlpChiffres.Controls.Add(crtEntreprises, 0, 1);
            tlpChiffres.Controls.Add(crtOffres, 1, 1);
            tlpChiffres.Controls.Add(crtEncadrants, 2, 1);
            tlpChiffres.Controls.Add(crtMoyenne, 3, 1);
            tlpChiffres.Dock = DockStyle.Top;
            tlpChiffres.Height = 340;
            tlpChiffres.Margin = new Padding(0);
            tlpChiffres.RowCount = 2;
            tlpChiffres.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpChiffres.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpChiffres.Name = "tlpChiffres";
            //
            // crtEtudiants
            //
            crtEtudiants.Accent = Color.FromArgb(109, 74, 232);
            crtEtudiants.Dock = DockStyle.Fill;
            crtEtudiants.Margin = new Padding(0, 0, 15, 10);
            crtEtudiants.Titre = "Students";
            crtEtudiants.Name = "crtEtudiants";
            //
            // crtSansStage
            //
            crtSansStage.Accent = Color.FromArgb(109, 74, 232);
            crtSansStage.Dock = DockStyle.Fill;
            crtSansStage.Margin = new Padding(5, 0, 10, 10);
            crtSansStage.Titre = "Without internship";
            crtSansStage.Name = "crtSansStage";
            //
            // crtEnCours
            //
            crtEnCours.Accent = Color.FromArgb(21, 128, 61);
            crtEnCours.Dock = DockStyle.Fill;
            crtEnCours.Margin = new Padding(10, 0, 5, 10);
            crtEnCours.Titre = "In progress";
            crtEnCours.Name = "crtEnCours";
            //
            // crtPrevus
            //
            crtPrevus.Accent = Color.FromArgb(109, 74, 232);
            crtPrevus.Dock = DockStyle.Fill;
            crtPrevus.Margin = new Padding(15, 0, 0, 10);
            crtPrevus.Titre = "Planned internships";
            crtPrevus.Name = "crtPrevus";
            //
            // crtEntreprises
            //
            crtEntreprises.Accent = Color.FromArgb(109, 74, 232);
            crtEntreprises.Dock = DockStyle.Fill;
            crtEntreprises.Margin = new Padding(0, 10, 15, 0);
            crtEntreprises.Titre = "Companies";
            crtEntreprises.Name = "crtEntreprises";
            //
            // crtOffres
            //
            crtOffres.Accent = Color.FromArgb(109, 74, 232);
            crtOffres.Dock = DockStyle.Fill;
            crtOffres.Margin = new Padding(5, 10, 10, 0);
            crtOffres.Titre = "Internship offers";
            crtOffres.Name = "crtOffres";
            //
            // crtEncadrants
            //
            crtEncadrants.Accent = Color.FromArgb(109, 74, 232);
            crtEncadrants.Dock = DockStyle.Fill;
            crtEncadrants.Margin = new Padding(10, 10, 5, 0);
            crtEncadrants.Titre = "Supervisors";
            crtEncadrants.Name = "crtEncadrants";
            //
            // crtMoyenne
            //
            crtMoyenne.Accent = Color.FromArgb(109, 74, 232);
            crtMoyenne.Dock = DockStyle.Fill;
            crtMoyenne.Margin = new Padding(15, 10, 0, 0);
            crtMoyenne.Titre = "Overall average / 20";
            crtMoyenne.Name = "crtMoyenne";
            //
            // frmAccueil
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 242, 247);
            ClientSize = new Size(1040, 700);
            Controls.Add(pnlContenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmAccueil";
            Text = "Home";
            Load += frmAccueil_Load;
            pnlContenu.ResumeLayout(false);
            pnlBienvenue.ResumeLayout(false);
            pnlEspace.ResumeLayout(false);
            pnlEtape.ResumeLayout(false);
            pnlEspace2.ResumeLayout(false);
            tlpChiffres.ResumeLayout(false);
            pnlContenu.PerformLayout();
            pnlBienvenue.PerformLayout();
            pnlEspace.PerformLayout();
            pnlEtape.PerformLayout();
            pnlEspace2.PerformLayout();
            tlpChiffres.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PanneauDefilant pnlContenu;
        private Carte pnlBienvenue;
        private Label lblBonjour;
        private Label lblPhrase;
        private Panel pnlEspace;
        private Carte pnlEtape;
        private Label lblEtape;
        private Panel pnlEspace2;
        private PanneauChamps tlpChiffres;
        private CarteChiffre crtEtudiants;
        private CarteChiffre crtSansStage;
        private CarteChiffre crtEnCours;
        private CarteChiffre crtPrevus;
        private CarteChiffre crtEntreprises;
        private CarteChiffre crtOffres;
        private CarteChiffre crtEncadrants;
        private CarteChiffre crtMoyenne;
    }
}
