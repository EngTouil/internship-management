using System.Data;                // pour DataTable
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmEtudiants : Form, IPage
    {
        private bool enModification = false;   // false = ligne en lecture seule, true = on a cliqué sur Modifier

        public frmEtudiants()
        {
            InitializeComponent();
        }

        private void frmEtudiants_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                txtRecherche.Effacer();                                  // on repart sans recherche
                Charger();                                               // on remplit la grille
                Vider();                                                 // on vide les champs
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private void Charger(string recherche = "")   // remplit la grille (recherche vide = toutes les lignes)
        {
            // les étudiants + stageActuel (sujet du stage pas terminé, ou Sans stage) ; LIKE @mot = la recherche
            string sql = @"SELECT idEtudiant, nom, prenom, email, telephone, filiere, niveau,
                                  ISNULL((SELECT TOP 1 s.sujet FROM EFFECTUER f
                                          JOIN STAGE s ON s.idStage = f.idStage
                                          WHERE f.idEtudiant = ETUDIANT.idEtudiant
                                            AND s.statut <> N'Terminé'), N'No internship') AS stageActuel
                           FROM ETUDIANT
                           WHERE nom LIKE @mot
                              OR prenom LIKE @mot
                              OR email LIKE @mot
                              OR filiere LIKE @mot
                           ORDER BY idEtudiant";

            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);                 // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@mot", Outils.MotRecherche(recherche));   // @mot = %recherche% (voir Outils.cs)

            DataTable dt = new DataTable();   // un tableau vide en mémoire
            da.Fill(dt);                      // on remplit le tableau avec le résultat du SELECT
            dgvEtudiants.DataSource = dt;     // la grille affiche le tableau

            dgvEtudiants.Columns["idEtudiant"].Visible = false;                // on cache la colonne idEtudiant
            dgvEtudiants.Columns["nom"].HeaderText = "Last name";                    // titre de la colonne nom
            dgvEtudiants.Columns["prenom"].HeaderText = "First name";              // titre de la colonne prenom
            dgvEtudiants.Columns["email"].HeaderText = "Email";                // titre de la colonne email
            dgvEtudiants.Columns["telephone"].HeaderText = "Phone";        // titre de la colonne telephone
            dgvEtudiants.Columns["filiere"].HeaderText = "Field";            // titre de la colonne filiere
            dgvEtudiants.Columns["niveau"].HeaderText = "Level";              // titre de la colonne niveau
            dgvEtudiants.Columns["stageActuel"].HeaderText = "Current internship";   // titre de la colonne stageActuel

            lblTotal.Text = "Number of students: " + dt.Rows.Count;   // le compteur au-dessus de la grille
        }

        private void Actualiser()     // après un enregistrement : tout réafficher
        {
            txtRecherche.Effacer();   // on efface la recherche (sans relancer une recherche)
            Charger();                // on remplit la grille
            Vider();                  // on vide les champs
            Outils.PrevenirMenu();    // le menu ouvre les étapes suivantes si besoin
        }

        private void dgvEtudiants_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)   // la grille vient d'être remplie ou triée
        {
            Outils.Surligner(dgvEtudiants, "idEtudiant", txtId.Text);   // on surligne la ligne qui est dans le formulaire (aucune si rien n'est choisi)
        }

        private void dgvEtudiants_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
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

        private void AfficherLigne(int index)                                // remplit les champs avec une ligne de la grille (lecture seule)
        {
            enModification = false;                                          // on n'est pas (ou plus) en train de modifier
            DataGridViewRow ligne = dgvEtudiants.Rows[index];                // la ligne n° index de la grille
            txtId.Text = Convert.ToString(ligne.Cells["idEtudiant"].Value);         // la case « id » reçoit la colonne idEtudiant
            txtNom.Text = Convert.ToString(ligne.Cells["nom"].Value);               // la case « nom » reçoit la colonne nom
            txtPrenom.Text = Convert.ToString(ligne.Cells["prenom"].Value);         // la case « prenom » reçoit la colonne prenom
            txtEmail.Text = Convert.ToString(ligne.Cells["email"].Value);           // la case « email » reçoit la colonne email
            txtTelephone.Text = Convert.ToString(ligne.Cells["telephone"].Value);   // la case « telephone » reçoit la colonne telephone
            txtFiliere.Text = Convert.ToString(ligne.Cells["filiere"].Value);       // la case « filiere » reçoit la colonne filiere
            txtNiveau.Text = Convert.ToString(ligne.Cells["niveau"].Value);         // la case « niveau » reçoit la colonne niveau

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

            dgvEtudiants.Enabled = !enModification;   // pendant une modification, on ne peut pas changer de ligne
            txtRecherche.Enabled = !enModification;   // pas de recherche pendant une modification
            Outils.ModificationEnCours = enModification;   // le menu demandera confirmation avant de quitter la page
        }

        private void Vider()                 // vide les champs pour une nouvelle saisie (ne supprime rien)
        {
            txtId.Text = "";                 // plus aucune ligne choisie (l'id caché est vide)
            txtNom.Text = "";                // on vide la case « nom »
            txtPrenom.Text = "";             // on vide la case « prenom »
            txtEmail.Text = "";              // on vide la case « email »
            txtTelephone.Text = "";          // on vide la case « telephone »
            txtFiliere.Text = "";            // on vide la case « filiere »
            txtNiveau.Text = "";             // on vide la case « niveau »
            dgvEtudiants.ClearSelection();   // aucune ligne surlignée dans « etudiants »
            enModification = false;          // on n'est pas (ou plus) en train de modifier
            EtatBoutons();                   // on met à jour les boutons (actifs ou non)
        }

        private void btnVider_Click(object sender, EventArgs e)     // clic sur le bouton « vider »
        {
            if (enModification)                                     // si on est en train de modifier
            {
                int index = Outils.TrouverLigne(dgvEtudiants, "idEtudiant", txtId.Text);   // la ligne qu'on modifiait, retrouvée avec son id (même après un tri)
                if (index != -1)                                  // si elle est toujours dans la grille
                    AfficherLigne(index);                         // on remet ses valeurs : rien n'est enregistré
                else                                              // sinon
                    Vider();                                      // on vide les champs
                return;                                             // on s'arrête ici
            }

            Vider();          // on vide les champs
            txtNom.Focus();   // le curseur va dans « nom »
        }

        private bool EmailExisteDeja()        // vrai si un AUTRE a déjà cet email
        {
            if (txtEmail.Text.Trim() == "")   // pas d'email : rien à comparer
                return false;                 // on répond non (false)

            int id = 0;                             // 0 = nouvelle ligne (personne à exclure)
            if (txtId.Text != "")                   // si une ligne est choisie (Modifier)
                id = Convert.ToInt32(txtId.Text);   // on prend son id pour ne pas se compter soi-même

            // compte les AUTRES lignes qui ont déjà cette valeur (on ne se compte pas soi-même)
            string sql = @"SELECT COUNT(*) FROM ETUDIANT
                           WHERE email = @email AND idEtudiant <> @id";
            using (SqlConnection cn = new SqlConnection(Connexion.cs))         // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                      // la commande SQL, sur cette connexion
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());   // @email = le texte de la case « email » (sans espaces autour)
                cmd.Parameters.AddWithValue("@id", id);                        // @id = la variable id
                cn.Open();                                                     // on ouvre la connexion
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;               // ExecuteScalar lit le COUNT : plus de 0 = existe déjà
            }
        }

        private bool SaisieValide()                                                       // toutes les vérifications avant d'enregistrer (true = tout est bon)
        {
            if (txtNom.Text.Trim() == "" || txtPrenom.Text.Trim() == "")                  // si le nom ou le prénom est vide
            {
                Outils.Attention("The last name and first name are required.");               // message d'avertissement
                return false;                                                             // on répond non (false)
            }
            if (!Outils.EmailValide(txtEmail.Text))                                              // si l'email n'a pas la bonne forme
            {
                Outils.Attention("The email is not valid (example: name@mail.com).");   // message d'avertissement
                return false;                                                             // on répond non (false)
            }
            if (!Outils.TelephoneValide(txtTelephone.Text))                                      // si le téléphone n'est pas bon
            {
                Outils.Attention("The phone number must have exactly 10 digits (or stay empty).");   // message d'avertissement
                return false;                                                             // on répond non (false)
            }
            if (EmailExisteDeja())                                                        // si un autre a déjà cet email
            {
                Outils.Attention("Another student already uses this email.");    // message d'avertissement
                return false;                                                             // on répond non (false)
            }
            return true;                                                                  // on répond oui (true)
        }

        private void btnAjouter_Click(object sender, EventArgs e)   // clic sur le bouton « ajouter »
        {
            // ajoute une nouvelle ligne dans ETUDIANT (les @ seront remplis plus bas)
            string sql = @"INSERT INTO ETUDIANT (nom, prenom, email, telephone, filiere, niveau)
                           VALUES (@nom, @prenom, @email, @telephone, @filiere, @niveau)";
            try                                                     // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;                        // si la saisie n'est pas bonne : on s'arrête

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                    // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                                 // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text.Trim());                  // @nom = le texte de la case « nom » (sans espaces autour)
                    cmd.Parameters.AddWithValue("@prenom", txtPrenom.Text.Trim());            // @prenom = le texte de la case « prenom » (sans espaces autour)
                    cmd.Parameters.AddWithValue("@email", Outils.ValeurOuNull(txtEmail.Text));       // @email = la case « email », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@telephone", Outils.ValeurOuNull(txtTelephone.Text));   // @telephone = la case « telephone », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@filiere", Outils.ValeurOuNull(txtFiliere.Text));   // @filiere = la case « filiere », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@niveau", Outils.ValeurOuNull(txtNiveau.Text));     // @niveau = la case « niveau », ou NULL si elle est vide
                    cn.Open();                                                                // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                                    // on exécute la commande dans la base
                }
                Outils.Info("Student added.");                                              // message d'information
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
                txtNom.Focus();                                      // le curseur va dans « nom »
                return;                                              // on s'arrête ici
            }

            // modifie la ligne choisie dans ETUDIANT (WHERE id = @id)
            string sql = @"UPDATE ETUDIANT
                           SET nom = @nom,
                               prenom = @prenom,
                               email = @email,
                               telephone = @telephone,
                               filiere = @filiere,
                               niveau = @niveau
                           WHERE idEtudiant = @id";
            try                                // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;   // si la saisie n'est pas bonne : on s'arrête

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                    // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                                 // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text.Trim());                  // @nom = le texte de la case « nom » (sans espaces autour)
                    cmd.Parameters.AddWithValue("@prenom", txtPrenom.Text.Trim());            // @prenom = le texte de la case « prenom » (sans espaces autour)
                    cmd.Parameters.AddWithValue("@email", Outils.ValeurOuNull(txtEmail.Text));       // @email = la case « email », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@telephone", Outils.ValeurOuNull(txtTelephone.Text));   // @telephone = la case « telephone », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@filiere", Outils.ValeurOuNull(txtFiliere.Text));   // @filiere = la case « filiere », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@niveau", Outils.ValeurOuNull(txtNiveau.Text));     // @niveau = la case « niveau », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));          // @id = l'id de la ligne choisie
                    cn.Open();                                                                // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                                    // on exécute la commande dans la base
                }
                Outils.Info("Student updated.");                                             // message d'information
                Actualiser();                                                                 // on recharge la grille et on vide les champs
            }
            catch (Exception ex)                                                              // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                                      // message d'erreur avec le texte de l'erreur
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)                  // clic sur le bouton « supprimer »
        {
            if (!Outils.Confirmer("Do you really want to delete the student \"" +   // on demande Oui / Non avant de supprimer
                                               txtNom.Text + " " + txtPrenom.Text + "\"?")) return;   // (suite de la question) si on répond Non : on s'arrête

            string sql = "DELETE FROM ETUDIANT WHERE idEtudiant = @id";                // supprime la ligne choisie dans ETUDIANT
            try                                                                        // on essaie ; si une erreur arrive, on passe dans catch
            {
                using (SqlConnection cn = new SqlConnection(Connexion.cs))             // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                          // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));   // @id = l'id de la ligne choisie
                    cn.Open();                                                         // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                             // on exécute la commande dans la base
                }
                Outils.Info("Student deleted.");                                     // message d'information
                Actualiser();                                                          // on recharge la grille et on vide les champs
            }
            catch (SqlException ex) when (ex.Number == 547)                            // erreur 547 = la clé étrangère refuse (ligne encore utilisée ailleurs)
            {
                Outils.Attention("Not possible: this student is part of an internship.\nRemove them from the internship first.");   // message d'avertissement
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
                Charger(txtRecherche.Text.Trim());                     // on recharge la grille avec seulement les lignes qui contiennent le texte cherché
                Vider();                                               // on vide les champs
            }
            catch (Exception ex)                                       // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);               // message d'erreur avec le texte de l'erreur
            }
        }
    }
}
