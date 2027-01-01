using System.Data;                // pour DataTable
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmAffectation : Form, IPage
    {
        int idEtudiantChoisi = 0;   // l'étudiant choisi (0 = rien choisi)
        int idOffreChoisie = 0;     // l'offre choisie (0 = rien choisi)
        int dureeOffre = 0;         // durée de l'offre en mois (0 = pas indiquée)

        public frmAffectation()
        {
            InitializeComponent();
        }

        private void frmAffectation_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                ChargerEncadrants();                                     // on appelle ChargerEncadrants()
                ChargerEtudiantsSansStage();                             // on appelle ChargerEtudiantsSansStage()
                ChargerEntreprises();                                    // on appelle ChargerEntreprises()
                ChargerStagesActifs();                                   // on appelle ChargerStagesActifs()
                Annuler();                                               // on part de zéro : rien de choisi
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private void ChargerEtudiantsSansStage()                         // les étudiants qui n'ont AUCUN stage pas encore terminé
        {
            // NOT EXISTS : on garde l'étudiant s'il n'est dans aucun stage en cours ou prévu
            string sql = @"SELECT et.idEtudiant, et.nom + ' ' + et.prenom AS nomComplet, et.filiere, et.niveau
                           FROM ETUDIANT et
                           WHERE NOT EXISTS (SELECT * FROM EFFECTUER f
                                             JOIN STAGE s ON s.idStage = f.idStage
                                             WHERE f.idEtudiant = et.idEtudiant
                                               AND s.statut <> N'Terminé')
                           ORDER BY et.nom, et.prenom";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT
            dgvEtudiants.DataSource = dt;                                // la grille affiche le tableau

            dgvEtudiants.Columns["idEtudiant"].Visible = false;           // on cache la colonne idEtudiant
            dgvEtudiants.Columns["nomComplet"].HeaderText = "Student";   // titre de la colonne nomComplet
            dgvEtudiants.Columns["filiere"].HeaderText = "Field";       // titre de la colonne filiere
            dgvEtudiants.Columns["niveau"].HeaderText = "Level";         // titre de la colonne niveau

            if (dt.Rows.Count == 0)                                                         // si le SELECT n'a rien trouvé
                lblChoixEtudiant.Text = "1. Student without internship: none";                   // le titre dit qu'il n'y en a pas
            else                                                                            // sinon
                lblChoixEtudiant.Text = "1. Student without internship (" + dt.Rows.Count + ")";   // le titre avec le nombre d'étudiants
            dgvEtudiants.ClearSelection();                                                  // aucune ligne surlignée dans « etudiants »
        }

        private void dgvEtudiants_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
        {
            DataGridViewRow ligne = dgvEtudiants.Rows[e.RowIndex];                        // la ligne cliquée

            idEtudiantChoisi = Convert.ToInt32(ligne.Cells["idEtudiant"].Value);   // on garde l'id de l'étudiant
            txtEtudiantChoisi.Text = Convert.ToString(ligne.Cells["nomComplet"].Value);   // la case « etudiant choisi » reçoit la colonne nomComplet
        }

        private void ChargerEntreprises()                                // les entreprises qui ont au moins une offre avec des places
        {
            // EXISTS : une offre sans limite (NULL) ou avec des places libres
            string sql = @"SELECT e.idEntreprise, e.nom, e.ville
                           FROM ENTREPRISE e
                           WHERE EXISTS (SELECT * FROM OFFRE_STAGE o
                                         WHERE o.idEntreprise = e.idEntreprise
                                           AND (o.nbPlaces IS NULL
                                                OR o.nbPlaces > (SELECT COUNT(*) FROM EFFECTUER f
                                                                 JOIN STAGE s ON s.idStage = f.idStage
                                                                 WHERE s.idOffre = o.idOffre)))
                           ORDER BY e.nom";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT
            dgvEntreprises.DataSource = dt;                              // la grille affiche le tableau

            dgvEntreprises.Columns["idEntreprise"].Visible = false;    // on cache la colonne idEntreprise
            dgvEntreprises.Columns["nom"].HeaderText = "Company";   // titre de la colonne nom
            dgvEntreprises.Columns["ville"].HeaderText = "City";      // titre de la colonne ville

            if (dt.Rows.Count == 0)                                                         // si le SELECT n'a rien trouvé
                lblChoixEntreprise.Text = "2. Company: no offer with free places";   // le titre dit qu'il n'y en a pas
            else                                                                            // sinon
                lblChoixEntreprise.Text = "2. Company (" + dt.Rows.Count + ")";          // le titre avec le nombre d'entreprises
            dgvEntreprises.ClearSelection();                                                // aucune ligne surlignée dans « entreprises »
        }

        private void dgvEntreprises_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
        {
            DataGridViewRow ligne = dgvEntreprises.Rows[e.RowIndex];                        // la ligne cliquée

            int idEntreprise = Convert.ToInt32(ligne.Cells["idEntreprise"].Value);        // l'id de l'entreprise
            lblChoixOffre.Text = "3. Offers from " + Convert.ToString(ligne.Cells["nom"].Value);   // le titre de la 3e grille avec le nom de l'entreprise
            OublierOffre();                                                               // l'offre choisie avant ne compte plus

            try                                            // on essaie ; si une erreur arrive, on passe dans catch
            {
                ChargerOffresDe(idEntreprise);             // on affiche les offres de cette entreprise
            }
            catch (Exception ex)                           // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);   // message d'erreur avec le texte de l'erreur
            }
        }

        private void ChargerOffresDe(int idEntreprise)                               // les offres d'une entreprise qui ont encore des places
        {
            // placesLibres = places - déjà prises (CASE : NULL = sans limite)
            string sql = @"SELECT o.idOffre, o.titre, o.typeStage, o.dureeMois,
                                  CASE WHEN o.nbPlaces IS NULL THEN N'no limit'
                                       ELSE CAST(o.nbPlaces - (SELECT COUNT(*) FROM EFFECTUER f
                                                               JOIN STAGE s ON s.idStage = f.idStage
                                                               WHERE s.idOffre = o.idOffre) AS NVARCHAR(10))
                                  END AS placesLibres
                           FROM OFFRE_STAGE o
                           WHERE o.idEntreprise = @entreprise
                             AND (o.nbPlaces IS NULL
                                  OR o.nbPlaces > (SELECT COUNT(*) FROM EFFECTUER f
                                                   JOIN STAGE s ON s.idStage = f.idStage
                                                   WHERE s.idOffre = o.idOffre))
                           ORDER BY o.titre";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);               // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@entreprise", idEntreprise);   // @entreprise = la variable idEntreprise
            DataTable dt = new DataTable();                                          // un tableau vide en mémoire
            da.Fill(dt);                                                             // on remplit le tableau avec le résultat du SELECT
            dgvOffres.DataSource = dt;                                               // la grille affiche le tableau

            dgvOffres.Columns["idOffre"].Visible = false;                     // on cache la colonne idOffre
            dgvOffres.Columns["titre"].HeaderText = "Offer";                  // titre de la colonne titre
            dgvOffres.Columns["typeStage"].HeaderText = "Type";               // titre de la colonne typeStage
            dgvOffres.Columns["dureeMois"].HeaderText = "Months";               // titre de la colonne dureeMois
            dgvOffres.Columns["placesLibres"].HeaderText = "Free places";   // titre de la colonne placesLibres
            dgvOffres.ClearSelection();                                       // aucune ligne surlignée dans « offres »
        }

        private void dgvOffres_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
        {
            DataGridViewRow ligne = dgvOffres.Rows[e.RowIndex];                        // la ligne cliquée

            idOffreChoisie = Convert.ToInt32(ligne.Cells["idOffre"].Value);   // on garde l'id de l'offre
            txtOffreChoisie.Text = Convert.ToString(ligne.Cells["titre"].Value);     // la case « offre choisie » reçoit la colonne titre
            txtSujet.Text = Convert.ToString(ligne.Cells["titre"].Value);            // la case « sujet » reçoit la colonne titre

            if (ligne.Cells["dureeMois"].Value != DBNull.Value)                 // si la durée est connue
                dureeOffre = Convert.ToInt32(ligne.Cells["dureeMois"].Value);   // on la garde
            else                                                                // sinon
                dureeOffre = 0;                                                 // sinon : durée inconnue
            CalculerDateFin();                                                  // la date de fin se calcule toute seule
        }

        private void CalculerDateFin()                                                     // date de fin = date de début + durée de l'offre
        {
            if (dureeOffre > 0)                                                            // seulement si la durée est connue
                dtpDateFin.Value = dtpDateDebut.Value.AddMonths(dureeOffre).AddDays(-1);   // début + n mois - 1 jour
        }

        private void dtpDateDebut_ValueChanged(object sender, EventArgs e)   // la date de début change
        {
            CalculerDateFin();                                               // la date de fin suit
        }

        private void ChargerEncadrants()                                 // la liste des encadrants : « nom prénom (spécialité) »
        {
            // ISNULL : pas de parenthèses si la spécialité est vide
            string sql = @"SELECT idEncadrant, nom + ' ' + prenom + ISNULL(' (' + specialite + ')', '') AS libelle
                           FROM ENCADRANT
                           ORDER BY nom, prenom";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT

            cmbEncadrant.DataSource = dt;               // la liste « encadrant » se remplit avec le tableau
            cmbEncadrant.DisplayMember = "libelle";     // on voit la colonne libelle
            cmbEncadrant.ValueMember = "idEncadrant";   // on garde l'id (idEncadrant) sans l'afficher
        }

        private void ChargerStagesActifs()                               // la grille du bas : les stages en cours et prévus
        {
            // stage + étudiant + entreprise + offre + encadrant (JOIN), sauf Terminé
            string sql = @"SELECT et.nom + ' ' + et.prenom AS etudiant, e.nom AS entreprise, o.titre AS offre,
                                  s.sujet, en.nom + ' ' + en.prenom AS encadrant,
                                  s.dateDebut, s.dateFin, s.statut
                           FROM EFFECTUER f
                           JOIN ETUDIANT et   ON et.idEtudiant = f.idEtudiant
                           JOIN STAGE s       ON s.idStage = f.idStage
                           JOIN OFFRE_STAGE o ON o.idOffre = s.idOffre
                           JOIN ENTREPRISE e  ON e.idEntreprise = o.idEntreprise
                           JOIN ENCADRANT en  ON en.idEncadrant = s.idEncadrant
                           WHERE s.statut <> N'Terminé'
                           ORDER BY s.dateDebut, et.nom";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT
            dgvAffectations.DataSource = dt;                             // la grille affiche le tableau

            dgvAffectations.Columns["etudiant"].HeaderText = "Student";                   // titre de la colonne etudiant
            dgvAffectations.Columns["entreprise"].HeaderText = "Company";               // titre de la colonne entreprise
            dgvAffectations.Columns["offre"].HeaderText = "Offer";                         // titre de la colonne offre
            dgvAffectations.Columns["sujet"].HeaderText = "Topic";                         // titre de la colonne sujet
            dgvAffectations.Columns["encadrant"].HeaderText = "Supervisor";                 // titre de la colonne encadrant
            dgvAffectations.Columns["dateDebut"].HeaderText = "From";                        // titre de la colonne dateDebut
            dgvAffectations.Columns["dateFin"].HeaderText = "To";                          // titre de la colonne dateFin
            dgvAffectations.Columns["statut"].HeaderText = "Status";                       // titre de la colonne statut
            dgvAffectations.Columns["dateDebut"].DefaultCellStyle.Format = "dd/MM/yyyy";   // date affichée jour/mois/année
            dgvAffectations.Columns["dateFin"].DefaultCellStyle.Format = "dd/MM/yyyy";     // date affichée jour/mois/année
            dgvAffectations.ClearSelection();                                              // aucune ligne surlignée dans « affectations »

            lblAffectations.Text = "Current and planned internships (" + dt.Rows.Count + "):";   // le titre avec le nombre de stages
        }

        private void OublierOffre()      // efface l'offre choisie
        {
            idOffreChoisie = 0;          // plus d'offre choisie
            dureeOffre = 0;              // plus de durée
            txtOffreChoisie.Text = "";   // on vide la case « offre choisie »
            txtSujet.Text = "";          // on vide la case « sujet »
        }

        private void Annuler()                                     // efface tous les choix (rien n'est enregistré)
        {
            idEtudiantChoisi = 0;                                  // plus d'étudiant choisi
            txtEtudiantChoisi.Text = "";                           // on vide la case « etudiant choisi »
            OublierOffre();                                        // on oublie l'offre choisie
            cmbEncadrant.SelectedIndex = -1;                       // rien de choisi dans la liste « encadrant »
            dtpDateDebut.Value = DateTime.Today;                   // « date debut » = aujourd'hui
            dtpDateFin.Value = DateTime.Today;                     // « date fin » = aujourd'hui
            dgvEtudiants.ClearSelection();                         // aucune ligne surlignée dans « etudiants »
            dgvEntreprises.ClearSelection();                       // aucune ligne surlignée dans « entreprises »
            dgvOffres.DataSource = null;                           // la grille des offres est vide
            lblChoixOffre.Text = "3. Offer from this company";   // le titre de la 3e grille revient au départ
            pnlContenu.EnHaut();                                   // on revient en haut de la page
        }

        private void btnAnnuler_Click(object sender, EventArgs e)   // clic sur le bouton « annuler »
        {
            Annuler();                                              // on efface tous les choix
        }

        private bool EtudiantEstLibre()                                              // vrai si l'étudiant choisi n'a pas déjà un stage en cours ou prévu
        {
            // la liste à l'écran peut être ancienne : on redemande à la base juste avant d'enregistrer
            string sql = @"SELECT COUNT(*) FROM EFFECTUER f
                           JOIN STAGE s ON s.idStage = f.idStage
                           WHERE f.idEtudiant = @etudiant AND s.statut <> N'Terminé'";
            using (SqlConnection cn = new SqlConnection(Connexion.cs))               // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                            // la commande SQL, sur cette connexion
                cmd.Parameters.AddWithValue("@etudiant", idEtudiantChoisi);          // @etudiant = l'étudiant choisi
                cn.Open();                                                           // on ouvre la connexion
                return Convert.ToInt32(cmd.ExecuteScalar()) == 0;                    // 0 stage actif = il est libre
            }
        }

        private bool OffreADesPlaces()                                            // vrai s'il reste des places (on revérifie juste avant d'enregistrer)
        {
            // les places de l'offre + les étudiants déjà pris
            string sql = @"SELECT o.nbPlaces,
                                  (SELECT COUNT(*) FROM EFFECTUER f
                                   JOIN STAGE s ON s.idStage = f.idStage
                                   WHERE s.idOffre = o.idOffre) AS pris
                           FROM OFFRE_STAGE o
                           WHERE o.idOffre = @offre";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);            // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@offre", idOffreChoisie);   // @offre = la variable idOffreChoisie
            DataTable dt = new DataTable();                                       // un tableau vide en mémoire
            da.Fill(dt);                                                          // on remplit le tableau avec le résultat du SELECT

            if (dt.Rows[0]["nbPlaces"] == DBNull.Value)   // nbPlaces vide = pas de limite
                return true;                              // on répond oui (true)
            return Convert.ToInt32(dt.Rows[0]["nbPlaces"]) > Convert.ToInt32(dt.Rows[0]["pris"]);   // plus de places que d'étudiants déjà pris
        }

        private bool SaisieValide()                                                     // toutes les vérifications avant d'enregistrer (true = tout est bon)
        {
            if (idEtudiantChoisi == 0)                                                  // aucun étudiant choisi
            {
                Outils.Attention("1. Choose a student (list on the left).");       // message d'avertissement
                return false;                                                           // on répond non (false)
            }
            if (idOffreChoisie == 0)                                                    // aucune offre choisie
            {
                Outils.Attention("2. Choose a company, then 3. one of its offers.");   // message d'avertissement
                return false;                                                           // on répond non (false)
            }
            if (cmbEncadrant.SelectedIndex == -1)                                       // aucun encadrant choisi
            {
                Outils.Attention("4. Choose the supervisor of the internship.");                // message d'avertissement
                return false;                                                           // on répond non (false)
            }
            if (txtSujet.Text.Trim() == "")                                             // pas de sujet
            {
                Outils.Attention("4. Enter the topic of the internship.");                      // message d'avertissement
                return false;                                                           // on répond non (false)
            }
            if (dtpDateFin.Value.Date < dtpDateDebut.Value.Date)                        // si la fin est avant le début
            {
                Outils.Attention("The end date must be after the start date.");   // message d'avertissement
                return false;                                                           // on répond non (false)
            }
            if (!EtudiantEstLibre())                                                 // il a reçu un stage entre-temps
            {
                Outils.Attention("This student already has a current or planned internship.");
                return false;                                                        // on répond non (false)
            }
            if (!OffreADesPlaces())                                                     // l'offre est pleine
            {
                Outils.Attention("This offer has no free places left.");                     // message d'avertissement
                return false;                                                           // on répond non (false)
            }
            return true;                                                                // on répond oui (true)
        }

        private void btnAffecter_Click(object sender, EventArgs e)   // clic sur le bouton « affecter »
        {
            try                                                      // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;                         // si la saisie n'est pas bonne : on s'arrête

                string statut = Outils.StatutSelonDates(dtpDateDebut.Value, dtpDateFin.Value);   // le statut calculé avec les dates

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                 // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    cn.Open();                                                             // on ouvre la connexion
                    SqlTransaction tr = cn.BeginTransaction();                             // début de la transaction : tout réussit ou rien
                    try                                                                    // on essaie ; si une erreur arrive, on passe dans catch
                    {
                        SqlCommand cmd1 = new SqlCommand(                                  // 1) créer le stage
                            // OUTPUT INSERTED.idStage renvoie le nouvel id
                            @"INSERT INTO STAGE (sujet, dateDebut, dateFin, statut, idOffre, idEncadrant)
                              OUTPUT INSERTED.idStage
                              VALUES (@sujet, @debut, @fin, @statut, @offre, @encadrant)", cn, tr);
                        cmd1.Parameters.AddWithValue("@sujet", txtSujet.Text.Trim());      // @sujet = le texte de la case « sujet » (sans espaces autour)
                        cmd1.Parameters.AddWithValue("@debut", dtpDateDebut.Value.Date);   // @debut = la date choisie dans « date debut »
                        cmd1.Parameters.AddWithValue("@fin", dtpDateFin.Value.Date);       // @fin = la date choisie dans « date fin »
                        cmd1.Parameters.AddWithValue("@statut", statut);                   // @statut = la variable statut
                        cmd1.Parameters.AddWithValue("@offre", idOffreChoisie);            // @offre = la variable idOffreChoisie
                        cmd1.Parameters.AddWithValue("@encadrant", cmbEncadrant.SelectedValue);   // @encadrant = l'id choisi dans la liste « encadrant »
                        int idStage = Convert.ToInt32(cmd1.ExecuteScalar());               // on exécute et on lit l'id du nouveau stage

                        SqlCommand cmd2 = new SqlCommand(                              // 2) relier l'étudiant au stage
                            "INSERT INTO EFFECTUER (idEtudiant, idStage) VALUES (@etudiant, @stage)", cn, tr);   // dans la même transaction
                        cmd2.Parameters.AddWithValue("@etudiant", idEtudiantChoisi);   // @etudiant = la variable idEtudiantChoisi
                        cmd2.Parameters.AddWithValue("@stage", idStage);               // @stage = la variable idStage
                        cmd2.ExecuteNonQuery();                                        // on exécute l'INSERT

                        tr.Commit();     // tout a marché : on enregistre pour de vrai
                    }
                    catch                // une erreur : on la gère ici
                    {
                        tr.Rollback();   // une erreur : on annule tout ce qui a été fait
                        throw;           // on renvoie l'erreur au catch du dessus (message)
                    }
                }

                Outils.Info(txtEtudiantChoisi.Text + " now has the internship \"" + txtSujet.Text.Trim() +   // message de réussite
                                "\" (" + Outils.Anglais(statut) + ").");   // (suite du message, avec le statut)

                ChargerEtudiantsSansStage();               // on appelle ChargerEtudiantsSansStage()
                ChargerEntreprises();                      // on appelle ChargerEntreprises()
                ChargerStagesActifs();                     // on appelle ChargerStagesActifs()
                Annuler();                                 // on efface les choix pour la prochaine affectation
                Outils.PrevenirMenu();                     // le menu ouvre les étapes suivantes si besoin
            }
            catch (Exception ex)                           // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);   // message d'erreur avec le texte de l'erreur
            }
        }
    }
}
