using System.Data;                // pour DataTable
using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmOffres : Form, IPage
    {
        private bool enModification = false;   // false = ligne en lecture seule, true = on a cliqué sur Modifier

        public frmOffres()
        {
            InitializeComponent();
        }

        private void frmOffres_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            Recharger();                                         // on charge les données
        }

        public void Recharger()                                  // aussi appelé par frmMenu chaque fois qu'on revient sur la page
        {
            try                                                          // on essaie ; si une erreur arrive, on passe dans catch
            {
                txtRecherche.Effacer();                                  // on repart sans recherche
                RemplirTypes();                                          // on remplit la liste des types de stage
                ChargerEntreprises();                                    // on appelle ChargerEntreprises()
                ChargerOffres();                                         // on appelle ChargerOffres()
                Vider();                                                 // on vide les champs
            }
            catch (Exception ex)                                         // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Cannot connect: " + ex.Message);   // SQL Server ne répond pas : message d'erreur
            }
        }

        private void RemplirTypes()                 // la liste des types de stage (fixe, écrite dans le code)
        {
            cmbTypeStage.Items.Clear();             // on vide la liste d'abord
            cmbTypeStage.Items.Add("Introductory");   // type 1 : Initiation dans la base
            cmbTypeStage.Items.Add("Technical");      // type 2 : Technique dans la base
            cmbTypeStage.Items.Add("Final project");  // type 3 : PFE dans la base
        }

        private void ChargerEntreprises()                                           // la liste des entreprises (vient de la base)
        {
            string sql = "SELECT idEntreprise, nom FROM ENTREPRISE ORDER BY nom";   // l'id et le nom de chaque entreprise

            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);   // l'adaptateur va exécuter le SELECT
            DataTable dt = new DataTable();                              // un tableau vide en mémoire
            da.Fill(dt);                                                 // on remplit le tableau avec le résultat du SELECT

            cmbEntreprise.DataSource = dt;                // la liste « entreprise » se remplit avec le tableau
            cmbEntreprise.DisplayMember = "nom";          // on voit la colonne nom
            cmbEntreprise.ValueMember = "idEntreprise";   // on garde l'id (idEntreprise) sans l'afficher
        }

        private void ChargerOffres(string recherche = "")   // remplit la grille (recherche vide = toutes les lignes)
        {
            // les offres + leur entreprise (JOIN) + placesLibres ; LIKE @mot = la recherche
            string sql = @"SELECT o.idOffre, e.nom AS entreprise, o.titre, o.typeStage,
                                  o.dureeMois, o.nbPlaces,
                                  CASE WHEN o.nbPlaces IS NULL THEN N'no limit'
                                       ELSE CAST(o.nbPlaces - (SELECT COUNT(*) FROM EFFECTUER f
                                                               JOIN STAGE s ON s.idStage = f.idStage
                                                               WHERE s.idOffre = o.idOffre) AS NVARCHAR(10))
                                  END AS placesLibres,
                                  o.description, o.idEntreprise
                           FROM OFFRE_STAGE o
                           JOIN ENTREPRISE e ON e.idEntreprise = o.idEntreprise
                           WHERE o.titre LIKE @mot
                              OR e.nom LIKE @mot
                              OR CASE o.typeStage WHEN N'Initiation' THEN 'Introductory' WHEN N'Technique' THEN 'Technical' WHEN 'PFE' THEN 'Final project' END LIKE @mot
                           ORDER BY o.idOffre";

            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);                 // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@mot", Outils.MotRecherche(recherche));   // @mot = %recherche% (voir Outils.cs)

            DataTable dt = new DataTable();   // un tableau vide en mémoire
            da.Fill(dt);                      // on remplit le tableau avec le résultat du SELECT
            dgvOffres.DataSource = dt;        // la grille affiche le tableau

            dgvOffres.Columns["idEntreprise"].Visible = false;   // on cache la colonne idEntreprise
            dgvOffres.Columns["description"].Visible = false;    // on cache la colonne description

            dgvOffres.Columns["idOffre"].Visible = false;                     // on cache la colonne idOffre
            dgvOffres.Columns["entreprise"].HeaderText = "Company";        // titre de la colonne entreprise
            dgvOffres.Columns["titre"].HeaderText = "Title";                  // titre de la colonne titre
            dgvOffres.Columns["typeStage"].HeaderText = "Type";               // titre de la colonne typeStage
            dgvOffres.Columns["dureeMois"].HeaderText = "Length (months)";       // titre de la colonne dureeMois
            dgvOffres.Columns["nbPlaces"].HeaderText = "Places";              // titre de la colonne nbPlaces
            dgvOffres.Columns["placesLibres"].HeaderText = "Free places";   // titre de la colonne placesLibres

            lblTotal.Text = "Number of offers: " + dt.Rows.Count;   // le compteur au-dessus de la grille
        }

        private void Actualiser()     // après un enregistrement : tout réafficher
        {
            txtRecherche.Effacer();   // on efface la recherche (sans relancer une recherche)
            ChargerOffres();          // on appelle ChargerOffres()
            Vider();                  // on vide les champs
            Outils.PrevenirMenu();    // le menu ouvre les étapes suivantes si besoin
        }

        private void dgvOffres_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)   // la grille vient d'être remplie ou triée
        {
            Outils.Surligner(dgvOffres, "idOffre", txtId.Text);   // on surligne la ligne qui est dans le formulaire (aucune si rien n'est choisi)
        }

        private void dgvOffres_LigneChoisie(object? sender, DataGridViewCellEventArgs e)   // une ligne est choisie, avec la souris ou les flèches du clavier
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

        private void AfficherLigne(int index)                                    // remplit les champs avec une ligne de la grille (lecture seule)
        {
            enModification = false;                                              // on n'est pas (ou plus) en train de modifier
            DataGridViewRow ligne = dgvOffres.Rows[index];                       // la ligne n° index de la grille
            txtId.Text          = Convert.ToString(ligne.Cells["idOffre"].Value);       // la case « id » reçoit la colonne idOffre
            txtTitre.Text       = Convert.ToString(ligne.Cells["titre"].Value);         // la case « titre » reçoit la colonne titre
            txtDureeMois.Text   = Convert.ToString(ligne.Cells["dureeMois"].Value);     // la case « duree mois » reçoit la colonne dureeMois
            txtNbPlaces.Text    = Convert.ToString(ligne.Cells["nbPlaces"].Value);      // la case « nb places » reçoit la colonne nbPlaces
            txtDescription.Text = Convert.ToString(ligne.Cells["description"].Value);   // la case « description » reçoit la colonne description

            cmbEntreprise.SelectedValue = ligne.Cells["idEntreprise"].Value;   // la liste « entreprise » choisit l'id idEntreprise de la ligne

            string type = Convert.ToString(ligne.Cells["typeStage"].Value);         // le type de stage de la ligne
            cmbTypeStage.SelectedIndex = cmbTypeStage.Items.IndexOf(Outils.Anglais(type));   // on choisit ce texte dans la liste (-1 s'il n'y est pas)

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

            dgvOffres.Enabled = !enModification;      // pendant une modification, on ne peut pas changer de ligne
            txtRecherche.Enabled = !enModification;   // pas de recherche pendant une modification
            Outils.ModificationEnCours = enModification;   // le menu demandera confirmation avant de quitter la page
        }

        private void Vider()                    // vide les champs pour une nouvelle saisie (ne supprime rien)
        {
            txtId.Text = "";                    // plus aucune ligne choisie (l'id caché est vide)
            cmbEntreprise.SelectedIndex = -1;   // rien de choisi dans la liste « entreprise »
            txtTitre.Text = "";                 // on vide la case « titre »
            cmbTypeStage.SelectedIndex = -1;    // rien de choisi dans la liste « type stage »
            txtDureeMois.Text = "";             // on vide la case « duree mois »
            txtNbPlaces.Text = "";              // on vide la case « nb places »
            txtDescription.Text = "";           // on vide la case « description »
            dgvOffres.ClearSelection();         // aucune ligne surlignée dans « offres »
            enModification = false;             // on n'est pas (ou plus) en train de modifier
            EtatBoutons();                      // on met à jour les boutons (actifs ou non)
        }

        private void btnVider_Click(object sender, EventArgs e)   // clic sur le bouton « vider »
        {
            if (enModification)                                   // si on est en train de modifier
            {
                int index = Outils.TrouverLigne(dgvOffres, "idOffre", txtId.Text);   // la ligne qu'on modifiait, retrouvée avec son id (même après un tri)
                if (index != -1)                                  // si elle est toujours dans la grille
                    AfficherLigne(index);                         // on remet ses valeurs : rien n'est enregistré
                else                                              // sinon
                    Vider();                                      // on vide les champs
                return;                                           // on s'arrête ici
            }

            Vider();            // on vide les champs
            txtTitre.Focus();   // le curseur va dans « titre »
        }

        private object NombreOuNull(string texte)   // nombre vide -> NULL, sinon le nombre
        {
            if (texte.Trim() == "")                 // si le texte est vide
                return DBNull.Value;                // case vide -> NULL dans la base
            return Convert.ToInt32(texte.Trim());   // le nombre
        }

        private bool NombreValide(string texte)             // vrai si vide OU un nombre entier plus grand que 0
        {
            if (texte.Trim() == "")                         // si le texte est vide
                return true;                                // on répond oui (true)
            try                                             // on essaie ; si une erreur arrive, on passe dans catch
            {
                return Convert.ToInt32(texte.Trim()) > 0;   // le nombre doit être plus grand que 0
            }
            catch                                           // une erreur : on la gère ici
            {
                return false;                               // on répond non (false)
            }
        }

        private object TypeOuNull()                 // type pas choisi -> NULL, sinon le type
        {
            if (cmbTypeStage.SelectedIndex == -1)   // rien de choisi
                return DBNull.Value;                // case vide -> NULL dans la base
            if (cmbTypeStage.SelectedIndex == 0) return "Initiation";   // la valeur écrite dans la base
            if (cmbTypeStage.SelectedIndex == 1) return "Technique";
            return "PFE";
        }

        private bool OffreExisteDeja()              // vrai si la même offre (même titre, même entreprise) existe déjà
        {
            int id = 0;                             // 0 = nouvelle ligne (personne à exclure)
            if (txtId.Text != "")                   // si une ligne est choisie (Modifier)
                id = Convert.ToInt32(txtId.Text);   // on prend son id pour ne pas se compter soi-même

            // compte les AUTRES lignes qui ont déjà cette valeur (on ne se compte pas soi-même)
            string sql = @"SELECT COUNT(*) FROM OFFRE_STAGE
                           WHERE titre = @titre AND idEntreprise = @entreprise AND idOffre <> @id";
            using (SqlConnection cn = new SqlConnection(Connexion.cs))                     // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                                  // la commande SQL, sur cette connexion
                cmd.Parameters.AddWithValue("@titre", txtTitre.Text.Trim());               // @titre = le texte de la case « titre » (sans espaces autour)
                cmd.Parameters.AddWithValue("@entreprise", cmbEntreprise.SelectedValue);   // @entreprise = l'id choisi dans la liste « entreprise »
                cmd.Parameters.AddWithValue("@id", id);                                    // @id = la variable id
                cn.Open();                                                                 // on ouvre la connexion
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;                           // ExecuteScalar lit le COUNT : plus de 0 = existe déjà
            }
        }

        private int PlacesPrises()                                                 // nombre d'étudiants déjà placés dans les stages de cette offre
        {
            if (txtId.Text == "")                                                  // si aucune ligne n'est choisie
                return 0;                                                          // nouvelle offre : personne encore
            // compte les étudiants des stages de cette offre
            string sql = @"SELECT COUNT(*) FROM EFFECTUER f
                           JOIN STAGE s ON s.idStage = f.idStage
                           WHERE s.idOffre = @id";
            using (SqlConnection cn = new SqlConnection(Connexion.cs))             // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                          // la commande SQL, sur cette connexion
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));   // @id = l'id de la ligne choisie
                cn.Open();                                                         // on ouvre la connexion
                return Convert.ToInt32(cmd.ExecuteScalar());                       // ExecuteScalar lit le COUNT
            }
        }

        private bool SaisieValide()                                                        // toutes les vérifications avant d'enregistrer (true = tout est bon)
        {
            if (cmbEntreprise.SelectedIndex == -1 || txtTitre.Text.Trim() == "")           // pas d'entreprise choisie ou pas de titre
            {
                Outils.Attention("The company and the title are required.");           // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            if (!NombreValide(txtDureeMois.Text) || !NombreValide(txtNbPlaces.Text))       // durée ou places : pas un nombre plus grand que 0
            {
                Outils.Attention("The length and the number of places must be whole numbers greater than 0.");   // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            if (txtNbPlaces.Text.Trim() != "")                                             // si un nombre de places est donné
            {
                int prises = PlacesPrises();                                               // les places déjà prises
                if (Convert.ToInt32(txtNbPlaces.Text.Trim()) < prises)                     // moins de places que d'étudiants déjà placés ?
                {
                    Outils.Attention(prises + " student(s) already placed on this offer: " +   // message d'avertissement
                                    "the number of places cannot be smaller.");   // (suite du message)
                    return false;                                                          // on répond non (false)
                }
            }
            if (OffreExisteDeja())                                                         // si cette offre existe déjà
            {
                Outils.Attention("This company already has an offer with this title.");      // message d'avertissement
                return false;                                                              // on répond non (false)
            }
            return true;                                                                   // on répond oui (true)
        }

        private void btnAjouter_Click(object sender, EventArgs e)   // clic sur le bouton « ajouter »
        {
            // ajoute une nouvelle ligne dans OFFRE_STAGE (les @ seront remplis plus bas)
            string sql = @"INSERT INTO OFFRE_STAGE (titre, typeStage, dureeMois, nbPlaces, description, idEntreprise)
                           VALUES (@titre, @type, @duree, @places, @desc, @entreprise)";
            try                                                     // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;                        // si la saisie n'est pas bonne : on s'arrête

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                     // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                                  // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@titre", txtTitre.Text.Trim());               // @titre = le texte de la case « titre » (sans espaces autour)
                    cmd.Parameters.AddWithValue("@type", TypeOuNull());                        // @type = la valeur TypeOuNull()
                    cmd.Parameters.AddWithValue("@duree", NombreOuNull(txtDureeMois.Text));    // @duree = la valeur NombreOuNull(txtDureeMois.Text)
                    cmd.Parameters.AddWithValue("@places", NombreOuNull(txtNbPlaces.Text));    // @places = la valeur NombreOuNull(txtNbPlaces.Text)
                    cmd.Parameters.AddWithValue("@desc", Outils.ValeurOuNull(txtDescription.Text));   // @desc = la case « description », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@entreprise", cmbEntreprise.SelectedValue);   // @entreprise = l'id choisi dans la liste « entreprise »
                    cn.Open();                                                                 // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                                     // on exécute la commande dans la base
                }
                Outils.Info("Offer added.");                                                 // message d'information
                Actualiser();                                                                  // on recharge la grille et on vide les champs
            }
            catch (Exception ex)                                                               // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                                       // message d'erreur avec le texte de l'erreur
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)   // clic sur le bouton « modifier »
        {
            if (!enModification)                                     // si on n'est pas encore en train de modifier
            {
                enModification = true;                               // on passe en mode modification
                EtatBoutons();                                       // on met à jour les boutons (actifs ou non)
                txtTitre.Focus();                                    // le curseur va dans « titre »
                return;                                              // on s'arrête ici
            }

            // modifie la ligne choisie dans OFFRE_STAGE (WHERE id = @id)
            string sql = @"UPDATE OFFRE_STAGE
                           SET titre = @titre, typeStage = @type, dureeMois = @duree,
                               nbPlaces = @places, description = @desc, idEntreprise = @entreprise
                           WHERE idOffre = @id";
            try                                // on essaie ; si une erreur arrive, on passe dans catch
            {
                if (!SaisieValide()) return;   // si la saisie n'est pas bonne : on s'arrête

                using (SqlConnection cn = new SqlConnection(Connexion.cs))                     // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                                  // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@titre", txtTitre.Text.Trim());               // @titre = le texte de la case « titre » (sans espaces autour)
                    cmd.Parameters.AddWithValue("@type", TypeOuNull());                        // @type = la valeur TypeOuNull()
                    cmd.Parameters.AddWithValue("@duree", NombreOuNull(txtDureeMois.Text));    // @duree = la valeur NombreOuNull(txtDureeMois.Text)
                    cmd.Parameters.AddWithValue("@places", NombreOuNull(txtNbPlaces.Text));    // @places = la valeur NombreOuNull(txtNbPlaces.Text)
                    cmd.Parameters.AddWithValue("@desc", Outils.ValeurOuNull(txtDescription.Text));   // @desc = la case « description », ou NULL si elle est vide
                    cmd.Parameters.AddWithValue("@entreprise", cmbEntreprise.SelectedValue);   // @entreprise = l'id choisi dans la liste « entreprise »
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));           // @id = l'id de la ligne choisie
                    cn.Open();                                                                 // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                                     // on exécute la commande dans la base
                }
                Outils.Info("Offer updated.");                                                // message d'information
                Actualiser();                                                                  // on recharge la grille et on vide les champs
            }
            catch (Exception ex)                                                               // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                                       // message d'erreur avec le texte de l'erreur
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)               // clic sur le bouton « supprimer »
        {
            if (!Outils.Confirmer("Do you really want to delete the offer \"" +   // on demande Oui / Non avant de supprimer
                                               txtTitre.Text + "\"?")) return;   // (suite de la question) si on répond Non : on s'arrête

            string sql = "DELETE FROM OFFRE_STAGE WHERE idOffre = @id";                    // supprime la ligne choisie dans OFFRE_STAGE
            try                                                                            // on essaie ; si une erreur arrive, on passe dans catch
            {
                using (SqlConnection cn = new SqlConnection(Connexion.cs))                 // connexion à SQL Server (fermée toute seule à la fin du using)
                {
                    SqlCommand cmd = new SqlCommand(sql, cn);                              // la commande SQL, sur cette connexion
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));       // @id = l'id de la ligne choisie
                    cn.Open();                                                             // on ouvre la connexion
                    cmd.ExecuteNonQuery();                                                 // on exécute la commande dans la base
                }
                Outils.Info("Offer deleted.");                                           // message d'information
                Actualiser();                                                              // on recharge la grille et on vide les champs
            }
            catch (SqlException ex) when (ex.Number == 547)                                // erreur 547 = la clé étrangère refuse (ligne encore utilisée ailleurs)
            {
                Outils.Attention("Not possible: an internship still uses this offer.\n" +   // 547 : un stage utilise encore cette offre
                                "Delete the internship first.");                            // (suite du message)
            }
            catch (Exception ex)                                                           // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);                                   // message d'erreur avec le texte de l'erreur
            }
        }

        private void txtRecherche_RechercheDemandee(object? sender, EventArgs e)   // on a fini de taper dans la case Rechercher
        {
            try                                                        // on essaie ; si une erreur arrive, on passe dans catch
            {
                ChargerOffres(txtRecherche.Text.Trim());               // on recharge la grille avec seulement les lignes qui contiennent le texte cherché
                Vider();                                               // on vide les champs
            }
            catch (Exception ex)                                       // une erreur est arrivée (ex contient l'erreur)
            {
                Outils.Erreur("Error: " + ex.Message);               // message d'erreur avec le texte de l'erreur
            }
        }
    }
}
