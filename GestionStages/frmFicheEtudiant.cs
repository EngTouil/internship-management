using System.Data;                // pour DataTable
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmFicheEtudiant : Form, IPage
    {
        public frmFicheEtudiant()
        {
            InitializeComponent();
        }

        private void frmFicheEtudiant_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                ChargerEtudiants();                                      // on appelle ChargerEtudiants()
                ViderFiche();                                            // la fiche est vide au départ
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private void ChargerEtudiants()                                  // la liste des étudiants (en haut)
        {
            // id + nom complet de chaque étudiant
            string sql = @"SELECT idEtudiant, nom + ' ' + prenom AS nomComplet
                           FROM ETUDIANT
                           ORDER BY nom, prenom";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT

            cmbEtudiant.DataSource = dt;                // la liste « etudiant » se remplit avec le tableau
            cmbEtudiant.DisplayMember = "nomComplet";   // on voit la colonne nomComplet
            cmbEtudiant.ValueMember = "idEtudiant";     // on garde l'id (idEtudiant) sans l'afficher
            cmbEtudiant.SelectedIndex = -1;             // rien de choisi dans la liste « etudiant »
        }

        private string TexteDate(object valeur)                         // une date de la base -> texte jj/mm/aaaa (vide si NULL)
        {
            if (valeur == DBNull.Value)                                 // date vide (NULL) ?
                return "";                                              // -> texte vide
            return Convert.ToDateTime(valeur).ToString("dd/MM/yyyy");   // sinon la date en texte
        }

        private string TexteNote(object valeur)                  // une note de la base -> texte 15,50 (vide si NULL)
        {
            if (valeur == DBNull.Value)                          // note vide (NULL) ?
                return "";                                       // -> texte vide
            return Convert.ToDecimal(valeur).ToString("0.00");   // sinon la note avec 2 chiffres après la virgule
        }

        private void ViderStage()          // efface les cases du stage et de l'évaluation
        {
            txtSujet.Text = "";            // on vide la case « sujet »
            txtOffre.Text = "";            // on vide la case « offre »
            txtTypeStage.Text = "";        // on vide la case « type stage »
            txtEntreprise.Text = "";       // on vide la case « entreprise »
            txtEncadrant.Text = "";        // on vide la case « encadrant »
            txtDateDebut.Text = "";        // on vide la case « date debut »
            txtDateFin.Text = "";          // on vide la case « date fin »
            txtStatut.Text = "";           // on vide la case « statut »
            txtDateEvaluation.Text = "";   // on vide la case « date evaluation »
            txtNoteSoutenance.Text = "";   // on vide la case « note soutenance »
            txtNoteRapport.Text = "";      // on vide la case « note rapport »
            txtMoyenne.Text = "";          // on vide la case « moyenne »
        }

        private void ViderFiche()                                         // efface toute la fiche
        {
            txtNom.Text = "";                                             // on vide la case « nom »
            txtPrenom.Text = "";                                          // on vide la case « prenom »
            txtEmail.Text = "";                                           // on vide la case « email »
            txtTelephone.Text = "";                                       // on vide la case « telephone »
            txtFiliere.Text = "";                                         // on vide la case « filiere »
            txtNiveau.Text = "";                                          // on vide la case « niveau »
            ViderStage();                                                 // les cases du stage aussi
            dgvStagesEtudiant.DataSource = null;                          // la grille est vide
            lblStagesEtudiant.Text = "All the student's internships:";   // le titre de la grille revient au départ
        }

        private void cmbEtudiant_SelectionChangeCommitted(object sender, EventArgs e)   // on vient de choisir un étudiant dans la liste
        {
            AfficherFiche();                                                            // on appelle AfficherFiche()
        }

        private void AfficherFiche()                                   // affiche tout sur l'étudiant choisi
        {
            if (cmbEtudiant.SelectedIndex == -1)                       // aucun étudiant choisi
            {
                Outils.Attention("Choose a student first.");   // message d'avertissement
                return;                                                // on s'arrête ici
            }

            try                                                                // on essaie ; si une erreur arrive, on passe dans catch
            {
                int idEtudiant = Convert.ToInt32(cmbEtudiant.SelectedValue);   // l'id de l'étudiant choisi
                ViderFiche();                                                  // on efface l'ancienne fiche
                AfficherInfos(idEtudiant);                                     // 1) ses informations
                AfficherStages(idEtudiant);                                    // 2) ses stages
            }
            catch (Exception ex)                                               // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                       // message d'erreur avec le texte de l'erreur
            }
        }

        private void AfficherInfos(int idEtudiant)                          // les informations personnelles (table ETUDIANT)
        {
            string sql = "SELECT * FROM ETUDIANT WHERE idEtudiant = @id";   // toutes les colonnes de cet étudiant
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);      // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@id", idEtudiant);    // @id = la variable idEtudiant
            DataTable dt = new DataTable();                                 // un tableau vide en mémoire
            da.Fill(dt);                                                    // on remplit le tableau avec le résultat du SELECT

            DataRow r = dt.Rows[0];                          // la seule ligne trouvée
            txtNom.Text       = Convert.ToString(r["nom"]);         // la case Nom
            txtPrenom.Text    = Convert.ToString(r["prenom"]);      // la case Prénom
            txtEmail.Text     = Convert.ToString(r["email"]);       // la case Email
            txtTelephone.Text = Convert.ToString(r["telephone"]);   // la case Téléphone
            txtFiliere.Text   = Convert.ToString(r["filiere"]);     // la case Filière
            txtNiveau.Text    = Convert.ToString(r["niveau"]);      // la case Niveau
        }

        private void AfficherStages(int idEtudiant)                        // tous les stages de l'étudiant, le plus récent en premier
        {
            // LEFT JOIN EVALUATION : on garde aussi les stages pas encore évalués
            string sql = @"SELECT s.idStage, s.sujet, o.titre AS offre, o.typeStage,
                                  e.nom AS entreprise, en.nom + ' ' + en.prenom AS encadrant,
                                  s.dateDebut, s.dateFin, s.statut,
                                  ev.dateEvaluation, ev.noteSoutenance, ev.noteRapport,
                                  (ev.noteSoutenance + ev.noteRapport) / 2 AS moyenne
                           FROM EFFECTUER f
                           JOIN STAGE s          ON s.idStage = f.idStage
                           JOIN OFFRE_STAGE o    ON o.idOffre = s.idOffre
                           JOIN ENTREPRISE e     ON e.idEntreprise = o.idEntreprise
                           JOIN ENCADRANT en     ON en.idEncadrant = s.idEncadrant
                           LEFT JOIN EVALUATION ev ON ev.idStage = s.idStage
                           WHERE f.idEtudiant = @id
                           ORDER BY s.dateDebut DESC";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);     // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@id", idEtudiant);   // @id = la variable idEtudiant
            DataTable dt = new DataTable();                                // un tableau vide en mémoire
            da.Fill(dt);                                                   // on remplit le tableau avec le résultat du SELECT
            dgvStagesEtudiant.DataSource = dt;                             // la grille affiche le tableau

            dgvStagesEtudiant.Columns["idStage"].Visible = false;          // on cache la colonne idStage
            dgvStagesEtudiant.Columns["offre"].Visible = false;            // on cache la colonne offre
            dgvStagesEtudiant.Columns["typeStage"].Visible = false;        // on cache la colonne typeStage
            dgvStagesEtudiant.Columns["dateEvaluation"].Visible = false;   // on cache la colonne dateEvaluation
            dgvStagesEtudiant.Columns["noteSoutenance"].Visible = false;   // on cache la colonne noteSoutenance
            dgvStagesEtudiant.Columns["noteRapport"].Visible = false;      // on cache la colonne noteRapport

            dgvStagesEtudiant.Columns["sujet"].HeaderText = "Topic";                         // titre de la colonne sujet
            dgvStagesEtudiant.Columns["entreprise"].HeaderText = "Company";               // titre de la colonne entreprise
            dgvStagesEtudiant.Columns["encadrant"].HeaderText = "Supervisor";                 // titre de la colonne encadrant
            dgvStagesEtudiant.Columns["dateDebut"].HeaderText = "Start";                     // titre de la colonne dateDebut
            dgvStagesEtudiant.Columns["dateFin"].HeaderText = "End";                         // titre de la colonne dateFin
            dgvStagesEtudiant.Columns["statut"].HeaderText = "Status";                       // titre de la colonne statut
            dgvStagesEtudiant.Columns["moyenne"].HeaderText = "Average";                     // titre de la colonne moyenne
            dgvStagesEtudiant.Columns["dateDebut"].DefaultCellStyle.Format = "dd/MM/yyyy";   // date affichée jour/mois/année
            dgvStagesEtudiant.Columns["dateFin"].DefaultCellStyle.Format = "dd/MM/yyyy";     // date affichée jour/mois/année
            dgvStagesEtudiant.Columns["moyenne"].DefaultCellStyle.Format = "0.00";           // 2 chiffres après la virgule

            if (dt.Rows.Count == 0)                                                // si le SELECT n'a rien trouvé
            {
                lblStagesEtudiant.Text = "This student has no internship yet.";   // le titre le dit
                return;                                                            // on s'arrête ici
            }

            lblStagesEtudiant.Text = "All the student's internships (" + dt.Rows.Count + "):";   // le titre avec le nombre de stages
            AfficherDetailStage(0);   // le stage le plus récent (1re ligne) est affiché
        }

        private void dgvStagesEtudiant_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
        {
            AfficherDetailStage(e.RowIndex);                                                   // on affiche le détail du stage cliqué
        }

        private void AfficherDetailStage(int numeroLigne)                      // remplit les cartes Stage et Évaluation avec une ligne de la grille
        {
            DataGridViewRow ligne = dgvStagesEtudiant.Rows[numeroLigne];       // la ligne demandée
            txtSujet.Text      = Convert.ToString(ligne.Cells["sujet"].Value);        // la case « sujet » reçoit la colonne sujet
            txtOffre.Text      = Convert.ToString(ligne.Cells["offre"].Value);        // la case « offre » reçoit la colonne offre
            txtTypeStage.Text  = Outils.Anglais(Convert.ToString(ligne.Cells["typeStage"].Value));    // la case « type stage » reçoit la colonne typeStage
            txtEntreprise.Text = Convert.ToString(ligne.Cells["entreprise"].Value);   // la case « entreprise » reçoit la colonne entreprise
            txtEncadrant.Text  = Convert.ToString(ligne.Cells["encadrant"].Value);    // la case « encadrant » reçoit la colonne encadrant
            txtDateDebut.Text  = TexteDate(ligne.Cells["dateDebut"].Value);    // la date de début en texte
            txtDateFin.Text    = TexteDate(ligne.Cells["dateFin"].Value);      // la date de fin en texte
            txtStatut.Text     = Outils.Anglais(Convert.ToString(ligne.Cells["statut"].Value));       // la case « statut » reçoit la colonne statut

            if (ligne.Cells["noteSoutenance"].Value == DBNull.Value)                       // pas de note = pas encore évalué
            {
                txtDateEvaluation.Text = "Not evaluated yet";                              // on l'écrit
                txtNoteSoutenance.Text = "";                                               // on vide la case « note soutenance »
                txtNoteRapport.Text = "";                                                  // on vide la case « note rapport »
                txtMoyenne.Text = "";                                                      // on vide la case « moyenne »
            }
            else                                                                           // sinon
            {
                txtDateEvaluation.Text = TexteDate(ligne.Cells["dateEvaluation"].Value);   // la date de l'évaluation
                txtNoteSoutenance.Text = TexteNote(ligne.Cells["noteSoutenance"].Value);   // la note de soutenance
                txtNoteRapport.Text    = TexteNote(ligne.Cells["noteRapport"].Value);      // la note du rapport
                txtMoyenne.Text        = TexteNote(ligne.Cells["moyenne"].Value);          // la moyenne
            }
        }
    }
}
