using System.Data;                // pour DataRow
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmMenu : Form          // la fenêtre principale : la barre à gauche, la page ouverte à droite
    {
        private string utilisateur;              // le nom de la personne connectée
        private bool dejaMontree = false;        // vrai après la première apparition de la fenêtre
        private BoutonMenu? boutonActif;         // le bouton de la page ouverte (null au départ)

        // les pages déjà ouvertes, rangées par bouton : chaque page est créée UNE seule fois, puis elle recharge seulement ses données
        private Dictionary<BoutonMenu, Form> pages = new Dictionary<BoutonMenu, Form>();

        public frmMenu(string utilisateur)
        {
            InitializeComponent();
            this.utilisateur = utilisateur;      // on garde le nom reçu de la fenêtre de connexion
        }

        protected override void OnHandleCreated(EventArgs e)   // la fenêtre vient d'être créée
        {
            base.OnHandleCreated(e);
            Sombre.BarreTitre(this);                           // la barre de titre est noire (voir Sombre.cs)
            Sombre.Defilement(pnlNavigation);                  // et la barre de défilement du menu aussi
            if (!dejaMontree) Apparition.Cacher(this);         // invisible pendant son premier dessin (voir Apparition.cs)
        }

        protected override void OnShown(EventArgs e)           // la fenêtre est ouverte
        {
            dejaMontree = true;
            Apparition.Montrer(this);                          // elle apparaît d'un seul coup
            base.OnShown(e);
            tmrPreparation.Start();                            // ensuite, on prépare les autres pages en arrière-plan
        }

        private void frmMenu_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Outils.MenuAActualiser = ActualiserMenu;            // les pages pourront appeler ActualiserMenu après un changement
            lblUtilisateur.Text = utilisateur + "   ·   " + DateTime.Today.ToString("dddd d MMMM yyyy");   // en haut à droite : nom et date
            ActualiserMenu();                                   // on compte les données et on ouvre les étapes
            OuvrirPage(btnAccueil, "Home");   // la première page
        }

        private void ActualiserMenu()          // ouvre chaque étape quand ce dont elle a besoin existe
        {
            try                                // on essaie ; si une erreur arrive, on passe dans catch
            {
                // une seule commande SQL pour les 6 nombres
                string sql = @"SELECT (SELECT COUNT(*) FROM ENTREPRISE)  AS entreprises,
                                      (SELECT COUNT(*) FROM OFFRE_STAGE) AS offres,
                                      (SELECT COUNT(*) FROM ETUDIANT)    AS etudiants,
                                      (SELECT COUNT(*) FROM ENCADRANT)   AS encadrants,
                                      (SELECT COUNT(*) FROM STAGE)       AS stages,
                                      (SELECT COUNT(*) FROM EVALUATION)  AS evaluations";
                SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
                DataTable dt = new DataTable();                              // un tableau vide en mémoire
                da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT
                DataRow r = dt.Rows[0];                                      // la seule ligne

                int nbEntreprises = Convert.ToInt32(r["entreprises"]);       // nombre d'entreprises
                int nbOffres      = Convert.ToInt32(r["offres"]);            // nombre d'offres
                int nbEtudiants   = Convert.ToInt32(r["etudiants"]);         // nombre d'étudiants
                int nbEncadrants  = Convert.ToInt32(r["encadrants"]);        // nombre d'encadrants
                int nbStages      = Convert.ToInt32(r["stages"]);            // nombre de stages
                int nbEvaluations = Convert.ToInt32(r["evaluations"]);       // nombre d'évaluations

                btnEntreprises.Enabled   = true;                                  // 1 : toujours ouvert
                btnOffres.Enabled        = nbEntreprises > 0 || nbOffres > 0;     // 2 : il faut une entreprise (ou déjà des offres)
                btnEtudiants.Enabled     = nbOffres > 0 || nbEtudiants > 0;       // 3 : il faut une offre (ou déjà des étudiants)
                btnEncadrants.Enabled    = nbEtudiants > 0 || nbEncadrants > 0;   // 4 : il faut un étudiant (ou déjà des encadrants)
                btnAffectation.Enabled   = nbOffres > 0 && nbEtudiants > 0 && nbEncadrants > 0;   // 5 : il faut une offre, un étudiant ET un encadrant
                btnStages.Enabled        = nbStages > 0;                          // 6 : il faut un stage
                btnEvaluations.Enabled   = nbStages > 0 || nbEvaluations > 0;     // 7 : il faut un stage
                btnFicheEtudiant.Enabled = nbEtudiants > 0;                       // 8 : il faut un étudiant
                btnStatistiques.Enabled  = nbEtudiants > 0;                       // 9 : il faut des étudiants
            }
            catch (Exception ex)                                                  // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);            // SQL Server ne répond pas : message d'erreur
            }
        }

        private void OuvrirPage(BoutonMenu bouton, string titre)                  // affiche la page de ce bouton, à droite de la barre
        {
            if (!PeutQuitterLaPage()) return;                                     // une modification n'est pas enregistrée et on veut rester

            try                                                                   // on essaie ; si une erreur arrive, on passe dans catch
            {
                Outils.MettreAJourStatuts();                                      // les statuts des stages suivent la date du jour
            }
            catch (Exception ex)                                                  // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);            // message d'erreur
                return;                                                           // on s'arrête ici
            }

            Outils.ModificationEnCours = false;                                   // la nouvelle page commence sans modification
            if (boutonActif != null) boutonActif.Actif = false;                   // l'ancien bouton redevient normal
            boutonActif = bouton;                                                 // on retient le nouveau
            boutonActif.Actif = true;                                             // il s'éclaire
            pnlRepere.Top = bouton.Top + (bouton.Height - pnlRepere.Height) / 2;  // le trait violet se place à côté de lui
            lblTitrePage.Text = titre;                                            // le titre en haut

            if (!pages.ContainsKey(bouton))                                       // cette page n'est pas encore prête
                pages[bouton] = CreerPage(bouton);                                // on la crée et on la garde
            pnlPages.Montrer(pages[bouton]);                                      // elle remplace l'ancienne (voir ZonePages.cs)
        }

        private void tmrPreparation_Tick(object sender, EventArgs e)              // prépare une page à la fois, sans la montrer : le premier clic sera rapide
        {
            if (Outils.ModificationEnCours) return;                               // on ne dérange pas une modification
            BoutonMenu[] boutons = { btnEtudiants, btnStages, btnEntreprises, btnOffres, btnEncadrants, btnAffectation, btnEvaluations, btnFicheEtudiant, btnStatistiques };
            foreach (BoutonMenu b in boutons)                                     // on cherche la première page pas encore prête
            {
                if (pages.ContainsKey(b)) continue;                               // celle-ci est prête : on passe à la suivante
                pages[b] = CreerPage(b);                                          // on la crée
                pnlPages.Preparer(pages[b]);                                      // on la remplit, cachée (voir ZonePages.cs)
                return;                                                           // la suivante au prochain tour
            }
            tmrPreparation.Stop();                                                // tout est prêt : on arrête le Timer
        }

        private Form CreerPage(BoutonMenu bouton)                                 // crée la page qui correspond au bouton
        {
            if (bouton == btnEntreprises) return new frmEntreprises();
            if (bouton == btnOffres) return new frmOffres();
            if (bouton == btnEtudiants) return new frmEtudiants();
            if (bouton == btnEncadrants) return new frmEncadrants();
            if (bouton == btnAffectation) return new frmAffectation();
            if (bouton == btnStages) return new frmStages();
            if (bouton == btnEvaluations) return new frmEvaluations();
            if (bouton == btnFicheEtudiant) return new frmFicheEtudiant();
            if (bouton == btnStatistiques) return new frmStatistiques();
            return new frmAccueil(utilisateur);                                   // sinon : l'accueil
        }

        private bool PeutQuitterLaPage()                                          // vrai si rien n'est en train d'être modifié, ou si on accepte de perdre la modification
        {
            if (!Outils.ModificationEnCours) return true;                         // rien à perdre
            return Outils.Confirmer("A change has not been saved.\nDo you want to leave the page anyway?");   // on demande Oui / Non
        }

        private void btnAccueil_Click(object sender, EventArgs e)   // clic sur « Accueil »
        {
            OuvrirPage(btnAccueil, "Home");
        }

        private void btnEntreprises_Click(object sender, EventArgs e)   // clic sur « Entreprises »
        {
            OuvrirPage(btnEntreprises, "Companies");
        }

        private void btnOffres_Click(object sender, EventArgs e)   // clic sur « Offres de stage »
        {
            OuvrirPage(btnOffres, "Internship offers");
        }

        private void btnEtudiants_Click(object sender, EventArgs e)   // clic sur « Étudiants »
        {
            OuvrirPage(btnEtudiants, "Students");
        }

        private void btnEncadrants_Click(object sender, EventArgs e)   // clic sur « Encadrants »
        {
            OuvrirPage(btnEncadrants, "Supervisors");
        }

        private void btnAffectation_Click(object sender, EventArgs e)   // clic sur « Affectation »
        {
            OuvrirPage(btnAffectation, "Assign an internship to a student");
        }

        private void btnStages_Click(object sender, EventArgs e)   // clic sur « Suivi des stages »
        {
            OuvrirPage(btnStages, "Internship tracking");
        }

        private void btnEvaluations_Click(object sender, EventArgs e)   // clic sur « Évaluations »
        {
            OuvrirPage(btnEvaluations, "Evaluations");
        }

        private void btnFicheEtudiant_Click(object sender, EventArgs e)   // clic sur « Fiche étudiant »
        {
            OuvrirPage(btnFicheEtudiant, "Student record");
        }

        private void btnStatistiques_Click(object sender, EventArgs e)   // clic sur « Statistiques »
        {
            OuvrirPage(btnStatistiques, "Statistics");
        }

        private void btnQuitter_Click(object sender, EventArgs e)   // clic sur « Quitter »
        {
            Close();                                                // on ferme : frmMenu_FormClosing demande confirmation
        }

        private void frmMenu_FormClosing(object sender, FormClosingEventArgs e)   // la fenêtre va se fermer (Quitter ou croix)
        {
            if (e.CloseReason != CloseReason.UserClosing) return;   // Windows s'éteint : on ne bloque pas
            bool quitter;                                           // la réponse
            if (Outils.ModificationEnCours)                         // une modification n'est pas enregistrée
                quitter = PeutQuitterLaPage();                      // on prévient qu'elle sera perdue
            else                                                    // sinon
                quitter = Outils.Confirmer("Do you want to exit the application?");   // simple confirmation
            if (!quitter) e.Cancel = true;                          // Non : la fenêtre reste ouverte
        }
    }
}
