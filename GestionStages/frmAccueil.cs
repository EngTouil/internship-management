using System.Data;                // pour DataTable
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmAccueil : Form, IPage
    {
        public frmAccueil(string utilisateur)
        {
            InitializeComponent();
            lblBonjour.Text = "Hello " + utilisateur;   // le nom de la personne connectée
        }

        private void frmAccueil_Load(object sender, EventArgs e)   // quand la page s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                AfficherChiffres();                                      // on remplit les 8 cartes
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private void AfficherChiffres()                                  // lit tous les nombres avec un seul SELECT
        {
            // NOT EXISTS : un étudiant est « sans stage » s'il n'a aucun stage en cours ou prévu
            string sql = @"SELECT (SELECT COUNT(*) FROM ETUDIANT)    AS etudiants,
                                  (SELECT COUNT(*) FROM ETUDIANT et
                                   WHERE NOT EXISTS (SELECT * FROM EFFECTUER f
                                                     JOIN STAGE s ON s.idStage = f.idStage
                                                     WHERE f.idEtudiant = et.idEtudiant
                                                       AND s.statut <> N'Terminé')) AS sansStage,
                                  (SELECT COUNT(*) FROM STAGE WHERE statut = N'En cours') AS enCours,
                                  (SELECT COUNT(*) FROM STAGE WHERE statut = N'Prévu')    AS prevus,
                                  (SELECT COUNT(*) FROM STAGE)       AS stages,
                                  (SELECT COUNT(*) FROM ENTREPRISE)  AS entreprises,
                                  (SELECT COUNT(*) FROM OFFRE_STAGE) AS offres,
                                  (SELECT COUNT(*) FROM ENCADRANT)   AS encadrants,
                                  (SELECT AVG((noteSoutenance + noteRapport) / 2) FROM EVALUATION) AS moyenne";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT
            DataRow r = dt.Rows[0];                                      // la seule ligne

            crtEtudiants.Afficher(Convert.ToDecimal(r["etudiants"]));       // chaque carte affiche son nombre
            crtSansStage.Afficher(Convert.ToDecimal(r["sansStage"]));
            crtEnCours.Afficher(Convert.ToDecimal(r["enCours"]));
            crtPrevus.Afficher(Convert.ToDecimal(r["prevus"]));
            crtEntreprises.Afficher(Convert.ToDecimal(r["entreprises"]));
            crtOffres.Afficher(Convert.ToDecimal(r["offres"]));
            crtEncadrants.Afficher(Convert.ToDecimal(r["encadrants"]));
            if (r["moyenne"] == DBNull.Value)                               // aucune évaluation
                crtMoyenne.AfficherVide();                                  // -> un tiret
            else                                                            // sinon
                crtMoyenne.Afficher(Convert.ToDecimal(r["moyenne"]), "0.00");   // la moyenne avec 2 chiffres après la virgule

            string etape = "";                                              // ce qu'il faut faire ensuite ("" = tout est rempli)
            if (Convert.ToInt32(r["entreprises"]) == 0)                     // aucune entreprise
                etape = "Step 1: add a company.";
            else if (Convert.ToInt32(r["offres"]) == 0)                     // aucune offre
                etape = "Step 2: add an internship offer.";
            else if (Convert.ToInt32(r["etudiants"]) == 0)                  // aucun étudiant
                etape = "Step 3: add the students.";
            else if (Convert.ToInt32(r["encadrants"]) == 0)                 // aucun encadrant
                etape = "Step 4: add the supervisors.";
            else if (Convert.ToInt32(r["stages"]) == 0)                     // aucun stage
                etape = "Step 5: assign an internship to a student.";
            lblEtape.Text = etape;                                          // le message
            pnlEtape.Visible = etape != "";                                 // visible seulement s'il manque quelque chose
            pnlEspace2.Visible = etape != "";
        }
    }
}
