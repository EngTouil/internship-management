using System.Data;                // pour DataTable
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmStages : Form, IPage
    {
        private bool enModification = false;   // false = ligne en lecture seule, true = on a cliqué sur Modifier

        public frmStages()
        {
            InitializeComponent();
        }

        private void frmStages_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                txtRecherche.Effacer();                                  // on repart sans recherche
                ChargerOffres();                                         // on appelle ChargerOffres()
                ChargerEncadrants();                                     // on appelle ChargerEncadrants()
                ChargerStages();                                         // on appelle ChargerStages()
                Vider();                                                 // on vide les champs
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private void Dates_ValueChanged(object? sender, EventArgs e)                          // une des deux dates change : le statut affiché suit
        {
            txtStatut.Text = Outils.Anglais(Outils.StatutSelonDates(dtpDateDebut.Value, dtpDateFin.Value));   // le statut calculé avec les dates
        }

        private void ChargerOffres()                                     // la liste des offres : « titre (entreprise) »
        {
            // id + libellé titre (entreprise), avec un JOIN
            string sql = @"SELECT o.idOffre, o.titre + ' (' + e.nom + ')' AS libelle
                           FROM OFFRE_STAGE o
                           JOIN ENTREPRISE e ON e.idEntreprise = o.idEntreprise
                           ORDER BY o.titre";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT

            cmbOffre.DataSource = dt;             // la liste « offre » se remplit avec le tableau
            cmbOffre.DisplayMember = "libelle";   // on voit la colonne libelle
            cmbOffre.ValueMember = "idOffre";     // on garde l'id (idOffre) sans l'afficher
        }

        private void ChargerEncadrants()                                 // la liste des encadrants : « nom prénom »
        {
            // id + nom complet de chaque encadrant
            string sql = @"SELECT idEncadrant, nom + ' ' + prenom AS nomComplet
                           FROM ENCADRANT
                           ORDER BY nom, prenom";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT

            cmbEncadrant.DataSource = dt;                // la liste « encadrant » se remplit avec le tableau
            cmbEncadrant.DisplayMember = "nomComplet";   // on voit la colonne nomComplet
            cmbEncadrant.ValueMember = "idEncadrant";    // on garde l'id (idEncadrant) sans l'afficher
        }

        private void ChargerEtudiantsPour(int idStage)                     // les étudiants qu'on peut cocher : ceux de ce stage OU sans stage en cours
        {
            // un étudiant ne peut pas être dans 2 stages en même temps
            string sql = @"SELECT et.idEtudiant, et.nom + ' ' + et.prenom AS nomComplet
                           FROM ETUDIANT et
                           WHERE EXISTS (SELECT * FROM EFFECTUER f
                                         WHERE f.idEtudiant = et.idEtudiant AND f.idStage = @stage)
                              OR NOT EXISTS (SELECT * FROM EFFECTUER f
                                             JOIN STAGE s ON s.idStage = f.idStage
                                             WHERE f.idEtudiant = et.idEtudiant AND s.statut <> N'Terminé')
                           ORDER BY et.nom, et.prenom";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);     // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@stage", idStage);   // @stage = la variable idStage
            DataTable dt = new DataTable();                                // un tableau vide en mémoire
            da.Fill(dt);                                                   // on remplit le tableau avec le résultat du SELECT

            clbEtudiants.DataSource = dt;                // la liste à cocher se remplit avec le tableau
            clbEtudiants.DisplayMember = "nomComplet";   // on voit le nom complet
            clbEtudiants.ValueMember = "idEtudiant";     // on garde l'id sans l'afficher
        }

        private int IdEtudiantALaLigne(int i)                         // l'id de l'étudiant à la ligne i de la liste
        {
            DataRowView ligne = (DataRowView)clbEtudiants.Items[i];   // chaque ligne de la liste est une ligne du DataTable
            return Convert.ToInt32(ligne["idEtudiant"]);              // on lit sa colonne idEtudiant
        }

        private void CocherEtudiantsDuStage(int idStage)                           // coche les étudiants qui font ce stage (table EFFECTUER)
        {
            string sql = "SELECT idEtudiant FROM EFFECTUER WHERE idStage = @id";   // les étudiants de ce stage
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);             // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@id", idStage);              // @id = la variable idStage
            DataTable dt = new DataTable();                                        // un tableau vide en mémoire
            da.Fill(dt);                                                           // on remplit le tableau avec le résultat du SELECT

            for (int i = 0; i < clbEtudiants.Items.Count; i++)   // on passe chaque étudiant de la liste
                clbEtudiants.SetItemChecked(i, false);           // d'abord on décoche tout

            foreach (DataRow r in dt.Rows)                           // pour chaque étudiant du stage
            {
                int idEtudiant = Convert.ToInt32(r["idEtudiant"]);   // son id
                for (int i = 0; i < clbEtudiants.Items.Count; i++)   // on passe chaque étudiant de la liste
                {
                    if (IdEtudiantALaLigne(i) == idEtudiant)         // c'est cet étudiant ?
                        clbEtudiants.SetItemChecked(i, true);        // on le coche
                }
            }
            if (clbEtudiants.CheckedIndices.Count > 0)
                clbEtudiants.TopIndex = clbEtudiants.CheckedIndices[0];   // la liste s'ouvre sur le premier étudiant coché
        }

        private void ChargerStages(string recherche = "")   // remplit la grille (recherche vide = toutes les lignes)
        {
            // les stages + entreprise, offre, encadrant et étudiants (STRING_AGG = les noms dans une case)
            string sql = @"SELECT s.idStage, s.sujet, e.nom AS entreprise, o.titre AS offre,
                                  en.nom + ' ' + en.prenom AS encadrant,
                                  (SELECT STRING_AGG(et.nom + ' ' + et.prenom, ', ')
                                   FROM EFFECTUER f JOIN ETUDIANT et ON et.idEtudiant = f.idEtudiant
                                   WHERE f.idStage = s.idStage) AS etudiants,
                                  s.dateDebut, s.dateFin, s.statut,
                                  s.idOffre, s.idEncadrant
                           FROM STAGE s
                           JOIN OFFRE_STAGE o ON o.idOffre = s.idOffre
                           JOIN ENTREPRISE e  ON e.idEntreprise = o.idEntreprise
                           JOIN ENCADRANT en  ON en.idEncadrant = s.idEncadrant
                           WHERE s.sujet LIKE @mot
                              OR o.titre LIKE @mot
                              OR e.nom LIKE @mot
                              OR en.nom LIKE @mot
                              OR CASE s.statut WHEN N'Prévu' THEN 'Planned' WHEN N'En cours' THEN 'In progress' ELSE 'Finished' END LIKE @mot
                           ORDER BY s.dateDebut DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);                 // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@mot", Outils.MotRecherche(recherche));   // @mot = %recherche% (voir Outils.cs)
            DataTable dt = new DataTable();                                            // un tableau vide en mémoire
            da.Fill(dt);                                                               // on remplit le tableau avec le résultat du SELECT
            dgvStages.DataSource = dt;                                                 // la grille affiche le tableau

            dgvStages.Columns["idOffre"].Visible = false;       // on cache la colonne idOffre
            dgvStages.Columns["idEncadrant"].Visible = false;   // on cache la colonne idEncadrant

            dgvStages.Columns["idStage"].Visible = false;                            // on cache la colonne idStage
            dgvStages.Columns["sujet"].HeaderText = "Topic";                         // titre de la colonne sujet
            dgvStages.Columns["entreprise"].HeaderText = "Company";               // titre de la colonne entreprise
            dgvStages.Columns["offre"].HeaderText = "Offer";                         // titre de la colonne offre
            dgvStages.Columns["encadrant"].HeaderText = "Supervisor";                 // titre de la colonne encadrant
            dgvStages.Columns["etudiants"].HeaderText = "Students";                 // titre de la colonne etudiants
            dgvStages.Columns["dateDebut"].HeaderText = "Start";                     // titre de la colonne dateDebut
            dgvStages.Columns["dateFin"].HeaderText = "End";                         // titre de la colonne dateFin
            dgvStages.Columns["statut"].HeaderText = "Status";                       // titre de la colonne statut
            dgvStages.Columns["dateDebut"].DefaultCellStyle.Format = "dd/MM/yyyy";   // date affichée jour/mois/année
            dgvStages.Columns["dateFin"].DefaultCellStyle.Format = "dd/MM/yyyy";     // date affichée jour/mois/année

            lblTotal.Text = "Number of internships: " + dt.Rows.Count;   // le compteur au-dessus de la grille
        }

        private void Actualiser()     // après un enregistrement : tout réafficher
        {
            txtRecherche.Effacer();   // on efface la recherche (sans relancer une recherche)
            ChargerStages();          // on appelle ChargerStages()
            Vider();                  // on vide les champs
            Outils.PrevenirMenu();    // le menu ouvre les étapes suivantes si besoin
        }

        private void dgvStages_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)   // la grille vient d'être remplie ou triée
        {
            Outils.Surligner(dgvStages, "idStage", txtId.Text);   // on surligne la ligne qui est dans le formulaire (aucune si rien n'est choisi)
        }

        private void dgvStages_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
        {
            try                                            // on essaie ; si une erreur arrive, on passe dans catch
            {
                AfficherLigne(e.RowIndex);                 // on affiche la ligne choisie dans les champs
            }
            catch (Exception ex)                           // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);   // message d'erreur avec le texte de l'erreur
            }
        }

        private void AfficherLigne(int index)                          // remplit les champs avec une ligne de la grille (lecture seule)
        {
            enModification = false;                                    // on n'est pas (ou plus) en train de modifier
            DataGridViewRow ligne = dgvStages.Rows[index];             // la ligne n° index de la grille
            txtId.Text    = Convert.ToString(ligne.Cells["idStage"].Value);   // la case « id » reçoit la colonne idStage
            txtSujet.Text = Convert.ToString(ligne.Cells["sujet"].Value);     // la case « sujet » reçoit la colonne sujet

            cmbOffre.SelectedValue     = ligne.Cells["idOffre"].Value;       // la liste « offre » choisit l'id idOffre de la ligne
            cmbEncadrant.SelectedValue = ligne.Cells["idEncadrant"].Value;   // la liste « encadrant » choisit l'id idEncadrant de la ligne

            if (ligne.Cells["dateDebut"].Value != DBNull.Value)                            // si la date de début n'est pas vide (NULL)
                dtpDateDebut.Value = Convert.ToDateTime(ligne.Cells["dateDebut"].Value);   // on la met dans le calendrier
            else                                                                           // sinon
                dtpDateDebut.Value = DateTime.Today;                                       // « date debut » = aujourd'hui

            if (ligne.Cells["dateFin"].Value != DBNull.Value)                          // si la date de fin n'est pas vide
                dtpDateFin.Value = Convert.ToDateTime(ligne.Cells["dateFin"].Value);   // on la met dans le calendrier
            else                                                                       // sinon
                dtpDateFin.Value = DateTime.Today;                                     // « date fin » = aujourd'hui

            Dates_ValueChanged(null, EventArgs.Empty);   // on affiche le statut (même si les dates n'ont pas changé)

            int idStage = Convert.ToInt32(txtId.Text);   // l'id du stage choisi
            ChargerEtudiantsPour(idStage);               // la liste des étudiants qu'on peut cocher
            CocherEtudiantsDuStage(idStage);             // on coche ceux du stage
            EtatBoutons();                               // on met à jour les boutons (actifs ou non)
        }

        private void EtatBoutons()                                 // active / désactive les boutons et les champs selon la situation
        {
            bool selection = txtId.Text != "";                     // selection = true si une ligne est choisie (l'id caché est rempli)
            btnModifier.Enabled  = selection;                      // Modifier marche seulement si une ligne est choisie
            btnSupprimer.Enabled = selection && !enModification;   // Supprimer : ligne choisie et pas pendant une modification
            btnVider.Enabled = selection;                          // rien à fermer si aucun stage n'est choisi

            Outils.Verrouiller(tlpChamps, enModification);   // les champs s'ouvrent seulement après un clic sur Modifier
            txtStatut.ReadOnly = true;                       // le statut reste bloqué : il est calculé avec les dates

            if (enModification)                                                      // si on est en train de modifier
            {
                btnModifier.Text = "Save";                                    // le bouton Modifier devient Enregistrer
                btnVider.Text = "Cancel";                                           // ce bouton annule la modification
                lblTitreFormulaire.Text = "Editing";                   // le titre de la carte change
            }
            else                                                                     // sinon
            {
                btnModifier.Text = "Edit";                                       // le bouton reprend son nom Modifier
                btnVider.Text = "Close";                                   // ce bouton vide le formulaire (un stage se crée dans Affectation)
                if (selection)                                                       // si une ligne est choisie
                    lblTitreFormulaire.Text = "View only  (click \"Edit\" to change)";   // le titre explique que la ligne est en lecture seule
                else                                                                 // sinon
                    lblTitreFormulaire.Text = "Choose an internship from the list";   // le titre de la carte quand rien n'est choisi
            }

            dgvStages.Enabled = !enModification;      // pendant une modification, on ne peut pas changer de ligne
            txtRecherche.Enabled = !enModification;   // pas de recherche pendant une modification
            Outils.ModificationEnCours = enModification;   // le menu demandera confirmation avant de quitter la page
        }

        private void Vider()                       // vide les champs pour une nouvelle saisie (ne supprime rien)
        {
            txtId.Text = "";                       // plus aucune ligne choisie (l'id caché est vide)
            txtSujet.Text = "";                    // on vide la case « sujet »
            cmbOffre.SelectedIndex = -1;           // rien de choisi dans la liste « offre »
            cmbEncadrant.SelectedIndex = -1;       // rien de choisi dans la liste « encadrant »
            dtpDateDebut.Value = DateTime.Today;   // « date debut » = aujourd'hui
            dtpDateFin.Value = DateTime.Today;     // « date fin » = aujourd'hui
            txtStatut.Text = "";                   // on vide la case « statut »
            clbEtudiants.DataSource = null;        // la liste se remplira quand on choisira un stage
            dgvStages.ClearSelection();            // aucune ligne surlignée dans « stages »
            enModification = false;                // on n'est pas (ou plus) en train de modifier
            EtatBoutons();                         // on met à jour les boutons (actifs ou non)
        }

        private void btnVider_Click(object sender, EventArgs e)   // clic sur le bouton « vider »
        {
            if (enModification)                                   // si on est en train de modifier
            {
                int index = Outils.TrouverLigne(dgvStages, "idStage", txtId.Text);   // la ligne qu'on modifiait, retrouvée avec son id (même après un tri)
                if (index != -1)                                  // si elle est toujours dans la grille
                    dgvStages_LigneChoisie(this, new DataGridViewCellEventArgs(0, index));   // on remet ses valeurs : rien n'est enregistré
                else                                              // sinon
                    Vider();                                      // on vide les champs
                return;                                           // on s'arrête ici
            }

            Vider();   // on vide les champs
        }

        private int PlacesRestantes()                                                       // places libres de l'offre = nbPlaces - étudiants des AUTRES stages (-1 = pas de limite)
        {
            // les places de l'offre + les étudiants déjà pris ailleurs
            string sql = @"SELECT o.nbPlaces,
                                  (SELECT COUNT(*) FROM EFFECTUER f
                                   JOIN STAGE s ON s.idStage = f.idStage
                                   WHERE s.idOffre = o.idOffre AND s.idStage <> @id) AS pris
                           FROM OFFRE_STAGE o
                           WHERE o.idOffre = @offre";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);                      // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@offre", cmbOffre.SelectedValue);     // @offre = l'id choisi dans la liste « offre »
            da.SelectCommand.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));   // @id = l'id de la ligne choisie
            DataTable dt = new DataTable();                                                 // un tableau vide en mémoire
            da.Fill(dt);                                                                    // on remplit le tableau avec le résultat du SELECT

            if (dt.Rows[0]["nbPlaces"] == DBNull.Value)   // nbPlaces vide = pas de limite
                return -1;                                // -1 veut dire : pas de limite
            return Convert.ToInt32(dt.Rows[0]["nbPlaces"]) - Convert.ToInt32(dt.Rows[0]["pris"]);   // places - déjà pris = places restantes
        }

        private object DateEvaluationDuStage()                                     // la date de l'évaluation du stage (null = pas encore évalué)
        {
            string sql = "SELECT dateEvaluation FROM EVALUATION WHERE idStage = @id";   // un stage a 0 ou 1 évaluation
            using (SqlConnection cn = new SqlConnection(Connexion.cs))             // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                          // la commande SQL, sur cette connexion
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));   // @id = l'id de la ligne choisie
                cn.Open();                                                         // on ouvre la connexion
                return cmd.ExecuteScalar();                                        // la date, ou null si aucune ligne n'est trouvée
            }
        }

        private string EtudiantDejaOccupe()                                        // le nom d'un étudiant coché qui a déjà un AUTRE stage pas terminé ("" si aucun)
        {
            // les autres stages (idStage <> @stage) pas terminés de cet étudiant
            string sql = @"SELECT COUNT(*) FROM EFFECTUER f
                           JOIN STAGE s ON s.idStage = f.idStage
                           WHERE f.idEtudiant = @etudiant AND s.idStage <> @stage AND s.statut <> N'Terminé'";
            using (SqlConnection cn = new SqlConnection(Connexion.cs))             // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                cn.Open();                                                         // on ouvre la connexion
                for (int i = 0; i < clbEtudiants.Items.Count; i++)                 // on passe chaque étudiant de la liste
                {
                    if (!clbEtudiants.GetItemChecked(i)) continue;                 // pas coché : on passe au suivant
                    SqlCommand cmd = new SqlCommand(sql, cn);                      // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@etudiant", IdEtudiantALaLigne(i));   // @etudiant = l'étudiant coché
                    cmd.Parameters.AddWithValue("@stage", Convert.ToInt32(txtId.Text));   // @stage = ce stage (pour ne pas le compter)
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)                  // il a déjà un autre stage
                        return clbEtudiants.GetItemText(clbEtudiants.Items[i]) ?? "";   // on renvoie son nom
                }
            }
            return "";                                                             // tout le monde est libre
        }

        private bool SaisieValide()                                                        // toutes les vérifications avant d'enregistrer (true = tout est bon)
        {
            if (cmbOffre.SelectedIndex == -1 || cmbEncadrant.SelectedIndex == -1 || txtSujet.Text.Trim() == "")   // offre, encadrant ou sujet manquant
            {
                Outils.Attention("The offer, the supervisor and the topic are required.");   // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            if (dtpDateFin.Value.Date < dtpDateDebut.Value.Date)                           // si la fin est avant le début
            {
                Outils.Attention("The end date must be after the start date.");      // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            if (clbEtudiants.CheckedItems.Count == 0)                                      // aucun étudiant coché (un stage a 1 à n étudiants)
            {
                Outils.Attention("An internship must have at least one student.\n" +           // message d'avertissement
                                "To cancel this internship, use \"Cancel internship\".");             // (suite du message)
                return false;                                                              // on répond non (false)
            }
            int places = PlacesRestantes();                                                // les places libres de l'offre
            if (places != -1 && clbEtudiants.CheckedItems.Count > places)                  // une limite existe ET trop d'étudiants cochés
            {
                Outils.Attention("Too many students: this offer only has " + places + " place(s) for this internship.");   // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            string statut = Outils.StatutSelonDates(dtpDateDebut.Value, dtpDateFin.Value);   // le statut que le stage va avoir
            string occupe = "";                                                            // le nom d'un étudiant déjà pris ailleurs
            if (statut != "Terminé") occupe = EtudiantDejaOccupe();                        // un stage terminé ne bloque personne
            if (occupe != "")                                                              // un étudiant ne peut pas avoir 2 stages en même temps
            {
                Outils.Attention(occupe + " already has another current or planned internship.\nA student can only have one internship at a time.");   // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            object dateEvaluation = DateEvaluationDuStage();                               // la date de son évaluation (si elle existe)
            if (dateEvaluation is DateTime evalueLe)                                       // le stage est déjà évalué
            {
                if (statut != "Terminé" || dtpDateFin.Value.Date > evalueLe.Date)          // il doit rester terminé, et finir avant son évaluation
                {
                    Outils.Attention("This internship was evaluated on " + evalueLe.ToString("dd/MM/yyyy") + ":\nits end date cannot be after that date.");   // message d'avertissement
                    return false;                                                          // on répond non (false)
                }
            }
            return true;                                                                   // on répond oui (true)
        }

        private void btnModifier_Click(object sender, EventArgs e)   // clic sur le bouton « modifier »
        {
            if (!enModification)                                     // si on n'est pas encore en train de modifier
            {
                enModification = true;                               // on passe en mode modification
                EtatBoutons();                                       // on met à jour les boutons (actifs ou non)
                txtSujet.Focus();                                    // le curseur va dans « sujet »
                return;                                              // on s'arrête ici
            }

            // modifie la ligne choisie dans STAGE (WHERE id = @id)
            string sql = @"UPDATE STAGE
                           SET sujet = @sujet, dateDebut = @debut, dateFin = @fin, statut = @statut,
                               idOffre = @offre, idEncadrant = @encadrant
                           WHERE idStage = @id";
            try                                              // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;                 // si la saisie n'est pas bonne : on s'arrête
                int idStage = Convert.ToInt32(txtId.Text);   // l'id du stage choisi

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    cn.Open();                                                            // on ouvre la connexion
                    SqlTransaction tr = cn.BeginTransaction();                            // début de la transaction : tout réussit ou rien
                    try                                                                   // on essaie ; si une erreur arrive, on passe dans catch
                    {
                        SqlCommand cmd = new SqlCommand(sql, cn, tr);                     // la commande UPDATE, dans la transaction
                        cmd.Parameters.AddWithValue("@sujet", txtSujet.Text.Trim());      // @sujet = le texte de la case « sujet » (sans espaces autour)
                        cmd.Parameters.AddWithValue("@debut", dtpDateDebut.Value.Date);   // @debut = la date choisie dans « date debut »
                        cmd.Parameters.AddWithValue("@fin", dtpDateFin.Value.Date);       // @fin = la date choisie dans « date fin »
                        cmd.Parameters.AddWithValue("@statut", Outils.StatutSelonDates(dtpDateDebut.Value, dtpDateFin.Value));   // @statut = calculé avec les dates
                        cmd.Parameters.AddWithValue("@offre", cmbOffre.SelectedValue);    // @offre = l'id choisi dans la liste « offre »
                        cmd.Parameters.AddWithValue("@encadrant", cmbEncadrant.SelectedValue);   // @encadrant = l'id choisi dans la liste « encadrant »
                        cmd.Parameters.AddWithValue("@id", idStage);                      // @id = la variable idStage
                        cmd.ExecuteNonQuery();                                            // on exécute la commande dans la base

                        SqlCommand del = new SqlCommand("DELETE FROM EFFECTUER WHERE idStage = @id", cn, tr);   // les étudiants : on efface l'ancienne liste...
                        del.Parameters.AddWithValue("@id", idStage);   // @id = ce stage
                        del.ExecuteNonQuery();                         // on exécute le DELETE

                        for (int i = 0; i < clbEtudiants.Items.Count; i++)        // on passe chaque étudiant de la liste
                        {
                            if (clbEtudiants.GetItemChecked(i))                   // si cet étudiant est coché
                            {
                                SqlCommand ins = new SqlCommand(                  // ... puis on écrit la nouvelle liste
                                    "INSERT INTO EFFECTUER (idEtudiant, idStage) VALUES (@etudiant, @stage)", cn, tr);   // relie l'étudiant au stage, dans la transaction
                                ins.Parameters.AddWithValue("@etudiant", IdEtudiantALaLigne(i));   // @etudiant = l'étudiant coché
                                ins.Parameters.AddWithValue("@stage", idStage);   // @stage = ce stage
                                ins.ExecuteNonQuery();                            // on exécute l'INSERT
                            }
                        }

                        tr.Commit();                       // tout a marché : on enregistre pour de vrai
                    }
                    catch                                  // une erreur : on la gère ici
                    {
                        tr.Rollback();                     // une erreur : on annule tout ce qui a été fait
                        throw;                             // on renvoie l'erreur au catch du dessus (message)
                    }
                }
                Outils.Info("Internship updated.");             // message d'information
                Actualiser();                              // on recharge la grille et on vide les champs
            }
            catch (Exception ex)                           // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);   // message d'erreur avec le texte de l'erreur
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)   // clic sur le bouton « supprimer »
        {
            if (!Outils.Confirmer("Do you really want to cancel the internship \"" + txtSujet.Text +   // on demande Oui / Non avant de supprimer
                                               "\"?\nIts students will be without an internship again.")) return;   // (suite de la question) si Non : on s'arrête

            try                                                              // on essaie ; si une erreur arrive, on passe dans catch
            {
                int idStage = Convert.ToInt32(txtId.Text);                   // l'id du stage choisi
                using (SqlConnection cn = new SqlConnection(Connexion.cs))   // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    cn.Open();                                               // on ouvre la connexion
                    SqlTransaction tr = cn.BeginTransaction();               // début de la transaction : tout réussit ou rien
                    try                                                      // on essaie ; si une erreur arrive, on passe dans catch
                    {
                        SqlCommand del1 = new SqlCommand("DELETE FROM EFFECTUER WHERE idStage = @id", cn, tr);   // 1) on enlève les étudiants du stage
                        del1.Parameters.AddWithValue("@id", idStage);        // @id = ce stage
                        del1.ExecuteNonQuery();                              // on exécute

                        SqlCommand del2 = new SqlCommand("DELETE FROM STAGE WHERE idStage = @id", cn, tr);   // 2) on supprime le stage lui-même
                        del2.Parameters.AddWithValue("@id", idStage);   // @id = ce stage
                        del2.ExecuteNonQuery();                         // on exécute

                        tr.Commit();                          // tout a marché : on enregistre pour de vrai
                    }
                    catch                                     // une erreur : on la gère ici
                    {
                        tr.Rollback();                        // une erreur : on annule tout ce qui a été fait
                        throw;                                // on renvoie l'erreur au catch du dessus (message)
                    }
                }
                Outils.Info("Internship cancelled.");                 // message d'information
                Actualiser();                                 // on recharge la grille et on vide les champs
            }
            catch (SqlException ex) when (ex.Number == 547)   // erreur 547 = la clé étrangère refuse (ligne encore utilisée ailleurs)
            {
                Outils.Attention("Not possible: this internship has an evaluation.\nDelete its evaluation first.");   // message d'avertissement
            }
            catch (Exception ex)                              // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);      // message d'erreur avec le texte de l'erreur
            }
        }

        private void txtRecherche_RechercheDemandee(object? sender, EventArgs e)   // on a fini de taper dans la case Rechercher
        {
            try                                                        // on essaie ; si une erreur arrive, on passe dans catch
            {
                ChargerStages(txtRecherche.Text.Trim());               // on recharge la grille avec seulement les lignes qui contiennent le texte cherché
                Vider();                                               // on vide les champs
            }
            catch (Exception ex)                                       // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);               // message d'erreur avec le texte de l'erreur
            }
        }
    }
}
