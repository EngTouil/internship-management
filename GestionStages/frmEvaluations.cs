using System.Data;                // pour DataTable
using System.Globalization;       // pour CultureInfo (lire une note comme 15.5)
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmEvaluations : Form, IPage
    {
        private bool enModification = false;   // false = ligne en lecture seule, true = on a cliqué sur Modifier

        public frmEvaluations()
        {
            InitializeComponent();
        }

        private void frmEvaluations_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                txtRecherche.Effacer();                                  // on repart sans recherche
                ChargerStages();                                         // on appelle ChargerStages()
                ChargerEvaluations();                                    // on appelle ChargerEvaluations()
                Vider();                                                 // on vide les champs
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private void ChargerStages()                                     // la liste des stages TERMINÉS : « sujet (entreprise) »
        {
            // seulement les stages Terminé ; libelle = sujet (entreprise)
            string sql = @"SELECT s.idStage, s.sujet + ' (' + e.nom + ')' AS libelle
                           FROM STAGE s
                           JOIN OFFRE_STAGE o ON o.idOffre = s.idOffre
                           JOIN ENTREPRISE e  ON e.idEntreprise = o.idEntreprise
                           WHERE s.statut = N'Terminé'
                           ORDER BY s.sujet";
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT

            cmbStage.DataSource = dt;             // la liste « stage » se remplit avec le tableau
            cmbStage.DisplayMember = "libelle";   // on voit la colonne libelle
            cmbStage.ValueMember = "idStage";     // on garde l'id (idStage) sans l'afficher
        }

        private void ChargerEvaluations(string recherche = "")   // remplit la grille (recherche vide = toutes les lignes)
        {
            // les évaluations + stage, entreprise, étudiants (STRING_AGG) et moyenne
            string sql = @"SELECT ev.idEvaluation, s.sujet AS stage, e.nom AS entreprise,
                                  (SELECT STRING_AGG(et.nom + ' ' + et.prenom, ', ')
                                   FROM EFFECTUER f
                                   JOIN ETUDIANT et ON et.idEtudiant = f.idEtudiant
                                   WHERE f.idStage = s.idStage) AS etudiants,
                                  ev.dateEvaluation, ev.noteSoutenance, ev.noteRapport,
                                  (ev.noteSoutenance + ev.noteRapport) / 2 AS moyenne,
                                  ev.idStage
                           FROM EVALUATION ev
                           JOIN STAGE s       ON s.idStage = ev.idStage
                           JOIN OFFRE_STAGE o ON o.idOffre = s.idOffre
                           JOIN ENTREPRISE e  ON e.idEntreprise = o.idEntreprise
                           WHERE s.sujet LIKE @mot
                              OR e.nom LIKE @mot
                           ORDER BY ev.idEvaluation";

            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);                 // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@mot", Outils.MotRecherche(recherche));   // @mot = %recherche% (voir Outils.cs)
            DataTable dt = new DataTable();                                            // un tableau vide en mémoire
            da.Fill(dt);                                                               // on remplit le tableau avec le résultat du SELECT
            dgvEvaluations.DataSource = dt;                                            // la grille affiche le tableau

            dgvEvaluations.Columns["idStage"].Visible = false;   // on cache la colonne idStage

            dgvEvaluations.Columns["idEvaluation"].Visible = false;               // on cache la colonne idEvaluation
            dgvEvaluations.Columns["stage"].HeaderText = "Internship";                 // titre de la colonne stage
            dgvEvaluations.Columns["entreprise"].HeaderText = "Company";       // titre de la colonne entreprise
            dgvEvaluations.Columns["etudiants"].HeaderText = "Students";         // titre de la colonne etudiants
            dgvEvaluations.Columns["dateEvaluation"].HeaderText = "Date";         // titre de la colonne dateEvaluation
            dgvEvaluations.Columns["noteSoutenance"].HeaderText = "Defence";   // titre de la colonne noteSoutenance
            dgvEvaluations.Columns["noteRapport"].HeaderText = "Report";         // titre de la colonne noteRapport
            dgvEvaluations.Columns["moyenne"].HeaderText = "Average";             // titre de la colonne moyenne

            dgvEvaluations.Columns["dateEvaluation"].DefaultCellStyle.Format = "dd/MM/yyyy";   // date affichée jour/mois/année
            dgvEvaluations.Columns["moyenne"].DefaultCellStyle.Format = "0.00";                // 2 chiffres après la virgule

            lblTotal.Text = "Number of evaluations: " + dt.Rows.Count;   // le compteur au-dessus de la grille
        }

        private void Actualiser()     // après un enregistrement : tout réafficher
        {
            txtRecherche.Effacer();   // on efface la recherche (sans relancer une recherche)
            ChargerEvaluations();     // on appelle ChargerEvaluations()
            Vider();                  // on vide les champs
            Outils.PrevenirMenu();    // le menu ouvre les étapes suivantes si besoin
        }

        private void dgvEvaluations_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)   // la grille vient d'être remplie ou triée
        {
            Outils.Surligner(dgvEvaluations, "idEvaluation", txtId.Text);   // on surligne la ligne qui est dans le formulaire (aucune si rien n'est choisi)
        }

        private void dgvEvaluations_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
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

        private void AfficherLigne(int index)                                          // remplit les champs avec une ligne de la grille (lecture seule)
        {
            enModification = false;                                                    // on n'est pas (ou plus) en train de modifier
            DataGridViewRow ligne = dgvEvaluations.Rows[index];                        // la ligne n° index de la grille
            txtId.Text             = Convert.ToString(ligne.Cells["idEvaluation"].Value);     // la case « id » reçoit la colonne idEvaluation
            cmbStage.SelectedValue = ligne.Cells["idStage"].Value;                     // la liste « stage » choisit l'id idStage de la ligne
            txtNoteSoutenance.Text = Convert.ToString(ligne.Cells["noteSoutenance"].Value);   // la case « note soutenance » reçoit la colonne noteSoutenance
            txtNoteRapport.Text    = Convert.ToString(ligne.Cells["noteRapport"].Value);      // la case « note rapport » reçoit la colonne noteRapport

            if (ligne.Cells["dateEvaluation"].Value != DBNull.Value)   // si la date n'est pas vide (NULL)
                dtpDateEvaluation.Value = Convert.ToDateTime(ligne.Cells["dateEvaluation"].Value);   // on la met dans le calendrier
            else                                                       // sinon
                dtpDateEvaluation.Value = DateTime.Today;              // « date evaluation » = aujourd'hui

            EtatBoutons();   // on met à jour les boutons (actifs ou non)
        }

        private void EtatBoutons()                                 // active / désactive les boutons et les champs selon la situation
        {
            bool selection = txtId.Text != "";                     // selection = true si une ligne est choisie (l'id caché est rempli)
            btnAjouter.Enabled   = !selection;                     // Ajouter marche seulement si rien n'est choisi
            btnModifier.Enabled  = selection;                      // Modifier marche seulement si une ligne est choisie
            btnSupprimer.Enabled = selection && !enModification;   // Supprimer : ligne choisie et pas pendant une modification

            bool modifiable = !selection || enModification;   // on peut taper : nouvelle saisie, ou après un clic sur Modifier
            Outils.Verrouiller(tlpChamps, modifiable);        // ouvre ou ferme les champs (voir Outils.cs)

            if (enModification)                                      // si on est en train de modifier
            {
                btnModifier.Text = "Save";                    // le bouton Modifier devient Enregistrer
                btnVider.Text = "Cancel";                           // le bouton Nouveau devient Annuler
                lblTitreFormulaire.Text = "Editing";   // le titre de la carte change
            }
            else                                                     // sinon
            {
                btnModifier.Text = "Edit";                       // le bouton reprend son nom Modifier
                btnVider.Text = "New";                           // le bouton reprend son nom Nouveau
                if (selection)                                       // si une ligne est choisie
                    lblTitreFormulaire.Text = "View only  (click \"Edit\" to change)";   // le titre explique que la ligne est en lecture seule
                else                                                 // sinon
                    lblTitreFormulaire.Text = "New entry";     // le titre de la carte : nouvelle saisie
            }

            dgvEvaluations.Enabled = !enModification;   // pendant une modification, on ne peut pas changer de ligne
            txtRecherche.Enabled = !enModification;     // pas de recherche pendant une modification
            Outils.ModificationEnCours = enModification;   // le menu demandera confirmation avant de quitter la page
        }

        private void Vider()                            // vide les champs pour une nouvelle saisie (ne supprime rien)
        {
            txtId.Text = "";                            // plus aucune ligne choisie (l'id caché est vide)
            cmbStage.SelectedIndex = -1;                // rien de choisi dans la liste « stage »
            dtpDateEvaluation.Value = DateTime.Today;   // « date evaluation » = aujourd'hui
            txtNoteSoutenance.Text = "";                // on vide la case « note soutenance »
            txtNoteRapport.Text = "";                   // on vide la case « note rapport »
            dgvEvaluations.ClearSelection();            // aucune ligne surlignée dans « evaluations »
            enModification = false;                     // on n'est pas (ou plus) en train de modifier
            EtatBoutons();                              // on met à jour les boutons (actifs ou non)
        }

        private void btnVider_Click(object sender, EventArgs e)       // clic sur le bouton « vider »
        {
            if (enModification)                                       // si on est en train de modifier
            {
                int index = Outils.TrouverLigne(dgvEvaluations, "idEvaluation", txtId.Text);   // la ligne qu'on modifiait, retrouvée avec son id (même après un tri)
                if (index != -1)                                  // si elle est toujours dans la grille
                    AfficherLigne(index);                         // on remet ses valeurs : rien n'est enregistré
                else                                              // sinon
                    Vider();                                      // on vide les champs
                return;                                               // on s'arrête ici
            }

            Vider();            // on vide les champs
            cmbStage.Focus();   // le curseur va dans « stage »
        }

        private decimal LireNote(string texte)   // lit une note, avec une virgule OU un point (15,5 ou 15.5)
        {
            return Convert.ToDecimal(texte.Trim().Replace(",", "."), CultureInfo.InvariantCulture);   // virgule -> point, puis conversion où le point est le séparateur
        }

        private bool NoteValide(string texte)     // vrai si c'est un nombre entre 0 et 20
        {
            if (texte.Trim() == "")               // si le texte est vide
                return false;                     // on répond non (false)
            try                                   // on essaie ; si une erreur arrive, on passe dans catch
            {
                decimal note = LireNote(texte);   // on lit la note (erreur si ce n'est pas un nombre)
                return note >= 0 && note <= 20;   // entre 0 et 20
            }
            catch                                 // une erreur : on la gère ici
            {
                return false;                     // on répond non (false)
            }
        }

        private int IdEvaluationActuelle()        // l'id de l'évaluation choisie (0 si aucune)
        {
            if (txtId.Text == "")                 // si aucune ligne n'est choisie
                return 0;                         // aucune ligne choisie
            return Convert.ToInt32(txtId.Text);   // l'id caché
        }

        private bool StageDejaEvalue()                                           // vrai si ce stage a déjà une AUTRE évaluation (un stage = 0 ou 1 évaluation)
        {
            // compte les AUTRES lignes qui ont déjà cette valeur (on ne se compte pas soi-même)
            string sql = @"SELECT COUNT(*) FROM EVALUATION
                           WHERE idStage = @stage AND idEvaluation <> @id";
            using (SqlConnection cn = new SqlConnection(Connexion.cs))           // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                        // la commande SQL, sur cette connexion
                cmd.Parameters.AddWithValue("@stage", cmbStage.SelectedValue);   // @stage = l'id choisi dans la liste « stage »
                cmd.Parameters.AddWithValue("@id", IdEvaluationActuelle());      // @id = l'évaluation choisie (pour ne pas se compter soi-même)
                cn.Open();                                                       // on ouvre la connexion
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;                 // ExecuteScalar lit le COUNT : plus de 0 = existe déjà
            }
        }

        private DataRow InfosDuStage()                                                    // le statut et la date de fin du stage choisi
        {
            string sql = "SELECT statut, dateFin FROM STAGE WHERE idStage = @stage";      // on lit le statut et la fin de ce stage
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);                    // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@stage", cmbStage.SelectedValue);   // @stage = l'id choisi dans la liste « stage »
            DataTable dt = new DataTable();                                               // un tableau vide en mémoire
            da.Fill(dt);                                                                  // on remplit le tableau avec le résultat du SELECT
            return dt.Rows[0];                                                            // la première (et seule) ligne
        }

        private bool SaisieValide()                                                        // toutes les vérifications avant d'enregistrer (true = tout est bon)
        {
            if (cmbStage.SelectedIndex == -1)                                              // aucun stage choisi
            {
                Outils.Attention("Choose an internship.");                                  // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            if (!NoteValide(txtNoteSoutenance.Text) || !NoteValide(txtNoteRapport.Text))   // une note n'est pas entre 0 et 20
            {
                Outils.Attention("Both grades are required and must be between 0 and 20 (example: 15.5).");   // message d'avertissement
                return false;                                                              // on répond non (false)
            }

            DataRow stage = InfosDuStage();                                                   // les infos du stage choisi
            if (Convert.ToString(stage["statut"]) != "Terminé")                                      // le stage n'est pas terminé
            {
                Outils.Attention("Only a finished internship can be evaluated (its end date must have passed).");   // message d'avertissement
                return false;                                                                 // on répond non (false)
            }
            if (stage["dateFin"] != DBNull.Value &&                                           // la fin du stage est connue ET...
                dtpDateEvaluation.Value.Date < Convert.ToDateTime(stage["dateFin"]).Date)     // ... l'évaluation est avant la fin du stage
            {
                Outils.Attention("The evaluation date must be after the end of the internship (" +   // message d'avertissement
                                Convert.ToDateTime(stage["dateFin"]).ToString("dd/MM/yyyy") + ").");   // (suite : la date de fin du stage)
                return false;                                                                 // on répond non (false)
            }
            if (dtpDateEvaluation.Value.Date > DateTime.Today)                                // une évaluation ne peut pas être dans le futur
            {
                Outils.Attention("The evaluation date cannot be after today.");  // message d'avertissement
                return false;                                                                 // on répond non (false)
            }
            if (StageDejaEvalue())                                                            // ce stage a déjà une évaluation
            {
                Outils.Attention("This internship already has an evaluation.\nClick it in the list to edit it.");   // message d'avertissement
                return false;                                                                 // on répond non (false)
            }
            return true;                                                                      // on répond oui (true)
        }

        private void btnAjouter_Click(object sender, EventArgs e)   // clic sur le bouton « ajouter »
        {
            // ajoute une nouvelle ligne dans EVALUATION (les @ seront remplis plus bas)
            string sql = @"INSERT INTO EVALUATION (dateEvaluation, noteSoutenance, noteRapport, idStage)
                           VALUES (@date, @soutenance, @rapport, @stage)";
            try                                                     // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;                        // si la saisie n'est pas bonne : on s'arrête

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                    // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                                 // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@date", dtpDateEvaluation.Value.Date);       // @date = la date choisie dans « date evaluation »
                    cmd.Parameters.AddWithValue("@soutenance", LireNote(txtNoteSoutenance.Text));   // @soutenance = la note tapée dans « note soutenance »
                    cmd.Parameters.AddWithValue("@rapport", LireNote(txtNoteRapport.Text));   // @rapport = la note tapée dans « note rapport »
                    cmd.Parameters.AddWithValue("@stage", cmbStage.SelectedValue);            // @stage = l'id choisi dans la liste « stage »
                    cn.Open();                                                                // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                                    // on exécute la commande dans la base
                }
                Outils.Info("Evaluation added.");                                           // message d'information
                Actualiser();                                                                 // on recharge la grille et on vide les champs
            }
            catch (Exception ex)                                                              // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                                      // message d'erreur avec le texte de l'erreur
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)   // clic sur le bouton « modifier »
        {
            if (!enModification)                                     // si on n'est pas encore en train de modifier
            {
                enModification = true;                               // on passe en mode modification
                EtatBoutons();                                       // on met à jour les boutons (actifs ou non)
                txtNoteSoutenance.Focus();                           // le curseur va dans « note soutenance »
                return;                                              // on s'arrête ici
            }

            // modifie la ligne choisie dans EVALUATION (WHERE id = @id)
            string sql = @"UPDATE EVALUATION
                           SET dateEvaluation = @date, noteSoutenance = @soutenance,
                               noteRapport = @rapport, idStage = @stage
                           WHERE idEvaluation = @id";
            try                                // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;   // si la saisie n'est pas bonne : on s'arrête

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                    // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                                 // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@date", dtpDateEvaluation.Value.Date);       // @date = la date choisie dans « date evaluation »
                    cmd.Parameters.AddWithValue("@soutenance", LireNote(txtNoteSoutenance.Text));   // @soutenance = la note tapée dans « note soutenance »
                    cmd.Parameters.AddWithValue("@rapport", LireNote(txtNoteRapport.Text));   // @rapport = la note tapée dans « note rapport »
                    cmd.Parameters.AddWithValue("@stage", cmbStage.SelectedValue);            // @stage = l'id choisi dans la liste « stage »
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));          // @id = l'id de la ligne choisie
                    cn.Open();                                                                // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                                    // on exécute la commande dans la base
                }
                Outils.Info("Evaluation updated.");                                          // message d'information
                Actualiser();                                                                 // on recharge la grille et on vide les champs
            }
            catch (Exception ex)                                                              // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                                      // message d'erreur avec le texte de l'erreur
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)               // clic sur le bouton « supprimer »
        {
            if (!Outils.Confirmer("Do you really want to delete the evaluation of the internship \"" +   // on demande Oui / Non avant de supprimer
                                               cmbStage.Text + "\"?")) return;   // (suite de la question) si on répond Non : on s'arrête

            string sql = "DELETE FROM EVALUATION WHERE idEvaluation = @id";            // supprime la ligne choisie dans EVALUATION
            try                                                                        // on essaie ; si une erreur arrive, on passe dans catch
            {
                using (SqlConnection cn = new SqlConnection(Connexion.cs))             // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                          // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));   // @id = l'id de la ligne choisie
                    cn.Open();                                                         // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                             // on exécute la commande dans la base
                }
                Outils.Info("Evaluation deleted.");                                  // message d'information
                Actualiser();                                                          // on recharge la grille et on vide les champs
            }
            catch (Exception ex)                                                       // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                               // message d'erreur avec le texte de l'erreur
            }
        }

        private void txtRecherche_RechercheDemandee(object? sender, EventArgs e)   // on a fini de taper dans la case Rechercher
        {
            try                                                        // on essaie ; si une erreur arrive, on passe dans catch
            {
                ChargerEvaluations(txtRecherche.Text.Trim());          // on recharge la grille avec seulement les lignes qui contiennent le texte cherché
                Vider();                                               // on vide les champs
            }
            catch (Exception ex)                                       // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);               // message d'erreur avec le texte de l'erreur
            }
        }
    }
}
