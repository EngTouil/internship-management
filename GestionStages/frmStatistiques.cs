using System.Data;                // pour DataTable
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmStatistiques : Form, IPage
    {
        public frmStatistiques()
        {
            InitializeComponent();
        }

        private void frmStatistiques_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                AfficherChiffresCles();                                  // on appelle AfficherChiffresCles()
                AfficherParFiliere();                                    // on appelle AfficherParFiliere()
                AfficherParStatut();                                     // on appelle AfficherParStatut()
                AfficherParEntreprise();                                 // on appelle AfficherParEntreprise()
                AfficherParEncadrant();                                  // on appelle AfficherParEncadrant()
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private DataTable Lire(string sql)                               // exécute un SELECT et renvoie le résultat (DataTable)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT
            return dt;                                                   // le tableau rempli
        }

        private object LireValeur(string sql)                            // exécute un SELECT qui renvoie UNE seule valeur (COUNT, AVG...)
        {
            using (SqlConnection cn = new SqlConnection(Connexion.cs))   // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                // la commande SQL, sur cette connexion
                cn.Open();                                               // on ouvre la connexion
                return cmd.ExecuteScalar();                              // la valeur
            }
        }

        private void AfficherChiffresCles()                                                   // les 4 chiffres en haut
        {
            int nbEtudiants = Convert.ToInt32(LireValeur("SELECT COUNT(*) FROM ETUDIANT"));   // nombre d'étudiants

            int sansStage = Convert.ToInt32(LireValeur(   // nombre d'étudiants sans stage en cours...
                // ... NOT EXISTS : aucun stage pas encore terminé
                @"SELECT COUNT(*) FROM ETUDIANT et
                  WHERE NOT EXISTS (SELECT * FROM EFFECTUER f JOIN STAGE s ON s.idStage = f.idStage
                                    WHERE f.idEtudiant = et.idEtudiant AND s.statut <> N'Terminé')"));

            int enCours = Convert.ToInt32(LireValeur("SELECT COUNT(*) FROM STAGE WHERE statut = N'En cours'"));   // nombre de stages en cours

            object moyenne = LireValeur("SELECT AVG((noteSoutenance + noteRapport) / 2) FROM EVALUATION");   // AVG = la moyenne (NULL s'il n'y a aucune évaluation)

            crtNbEtudiants.Afficher(nbEtudiants);                 // 1er chiffre
            crtSansStage.Afficher(sansStage);                     // 2e chiffre
            crtEnCours.Afficher(enCours);                         // 3e chiffre
            if (moyenne == DBNull.Value)                          // aucune évaluation
                crtMoyenne.AfficherVide();                        // -> un tiret
            else                                                  // sinon
                crtMoyenne.Afficher(Convert.ToDecimal(moyenne), "0.00");   // la moyenne avec 2 chiffres après la virgule
        }

        private void AfficherParFiliere()                                             // tableau 1 : étudiants par filière
        {
            // GROUP BY filiere + COUNT : un total par filière
            string sql = @"SELECT ISNULL(filiere, N'(not given)') AS filiere,
                                  COUNT(*) AS nbEtudiants
                           FROM ETUDIANT
                           GROUP BY filiere
                           ORDER BY nbEtudiants DESC";
            dgvParFiliere.DataSource = Lire(sql);                                     // la grille affiche le résultat
            dgvParFiliere.Columns["filiere"].HeaderText = "Field";                  // titre de la colonne filiere
            dgvParFiliere.Columns["nbEtudiants"].HeaderText = "Number of students";   // titre de la colonne nbEtudiants
        }

        private void AfficherParStatut()                                        // tableau 2 : stages par statut
        {
            // GROUP BY statut + COUNT
            string sql = @"SELECT statut, COUNT(*) AS nbStages
                           FROM STAGE
                           GROUP BY statut
                           ORDER BY statut";
            dgvParStatut.DataSource = Lire(sql);                                // la grille affiche le résultat
            dgvParStatut.Columns["statut"].HeaderText = "Status";               // titre de la colonne statut
            dgvParStatut.Columns["nbStages"].HeaderText = "Number of internships";   // titre de la colonne nbStages
        }

        private void AfficherParEntreprise()                                      // tableau 3 : offres et places par entreprise
        {
            // LEFT JOIN + GROUP BY : COUNT des offres et SUM des places
            // COUNT(nbPlaces) ne compte pas les NULL : s'il est plus petit que COUNT(idOffre), une offre est sans limite
            string sql = @"SELECT e.nom AS entreprise,
                                  COUNT(o.idOffre) AS nbOffres,
                                  CASE WHEN COUNT(o.idOffre) > COUNT(o.nbPlaces) THEN N'No limit'
                                       ELSE CAST(ISNULL(SUM(o.nbPlaces), 0) AS NVARCHAR(20))
                                  END AS places
                           FROM ENTREPRISE e
                           LEFT JOIN OFFRE_STAGE o ON o.idEntreprise = e.idEntreprise
                           GROUP BY e.idEntreprise, e.nom
                           ORDER BY nbOffres DESC, e.nom";
            dgvParEntreprise.DataSource = Lire(sql);                              // la grille affiche le résultat
            dgvParEntreprise.Columns["entreprise"].HeaderText = "Company";     // titre de la colonne entreprise
            dgvParEntreprise.Columns["nbOffres"].HeaderText = "Offers";           // titre de la colonne nbOffres
            dgvParEntreprise.Columns["places"].HeaderText = "Places offered";   // titre de la colonne places
        }

        private void AfficherParEncadrant()                                            // tableau 4 : stages et moyenne par encadrant
        {
            // LEFT JOIN + GROUP BY : COUNT des stages et AVG des notes
            // on groupe par idEncadrant : deux encadrants avec le même nom restent séparés
            string sql = @"SELECT en.nom + ' ' + en.prenom AS encadrant,
                                  COUNT(s.idStage) AS nbStages,
                                  AVG((ev.noteSoutenance + ev.noteRapport) / 2) AS moyenne
                           FROM ENCADRANT en
                           LEFT JOIN STAGE s       ON s.idEncadrant = en.idEncadrant
                           LEFT JOIN EVALUATION ev ON ev.idStage = s.idStage
                           GROUP BY en.idEncadrant, en.nom, en.prenom
                           ORDER BY nbStages DESC, en.nom";
            dgvParEncadrant.DataSource = Lire(sql);                                    // la grille affiche le résultat
            dgvParEncadrant.Columns["encadrant"].HeaderText = "Supervisor";             // titre de la colonne encadrant
            dgvParEncadrant.Columns["nbStages"].HeaderText = "Internships supervised";        // titre de la colonne nbStages
            dgvParEncadrant.Columns["moyenne"].HeaderText = "Average grade";   // titre de la colonne moyenne
            dgvParEncadrant.Columns["moyenne"].DefaultCellStyle.Format = "0.00";       // 2 chiffres après la virgule
        }
    }
}
