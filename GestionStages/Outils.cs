using Microsoft.Data.SqlClient;   // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    internal static class Outils                                              // nos outils partagés : static = Outils.Info(...) sans faire new
    {
        // ---------- Lien entre les pages et la fenêtre principale ----------

        public static bool ModificationEnCours = false;                       // true = une page est en train de modifier une ligne (pas encore enregistrée)
        public static Action? MenuAActualiser;                                // la méthode de frmMenu à appeler quand les données changent

        public static void PrevenirMenu()                                     // appelé après un ajout, une modification ou une suppression
        {
            MenuAActualiser?.Invoke();                                        // le menu recompte les données et ouvre les bonnes étapes
        }

        // ---------- Messages ----------

        public static void Info(string message)   // message d'information (icône i)
        {
            Apparition.ToutMontrer();                                     // la fenêtre doit être visible avant le message
            FenetreMessage.Montrer(message, "Internship Management", MessageBoxButtons.OK, MessageBoxIcon.Information);   // fenêtre de message avec un bouton OK
        }

        public static void Attention(string message)   // message d'avertissement (icône !)
        {
            Apparition.ToutMontrer();                                     // la fenêtre doit être visible avant le message
            FenetreMessage.Montrer(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);   // fenêtre de message jaune avec OK
        }

        public static void Erreur(string message)      // message d'erreur (icône X rouge)
        {
            Apparition.ToutMontrer();                                     // la fenêtre doit être visible avant le message
            FenetreMessage.Montrer(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);   // fenêtre de message rouge avec OK
        }

        public static bool Confirmer(string question)   // question Oui / Non : true si on répond Oui
        {
            Apparition.ToutMontrer();                   // la fenêtre doit être visible avant la question
            DialogResult rep = FenetreMessage.Montrer(question, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);   // on pose la question, rep = le bouton cliqué
            return rep == DialogResult.Yes;             // true si c'est Oui
        }

        // ---------- Saisie ----------

        public static void Verrouiller(Control zone, bool modifiable)                   // ouvre (true) ou ferme (false) tous les champs d'une zone
        {
            foreach (Control c in zone.Controls)                                        // on passe chaque contrôle de la zone
            {
                if (c is ListeDeroulante || c is CadreListe)                            // une liste ou des cases à cocher
                    c.Enabled = modifiable;                                             // activée seulement si on peut modifier
                else if (c is ChampTexte)                                               // une case de texte ou une date
                    ((ChampTexte)c).ReadOnly = !modifiable;                             // lecture seule si on ne peut pas modifier (elle devient grise)
            }
        }

        public static object ValeurOuNull(string texte)   // texte vide -> NULL, sinon le texte
        {
            if (texte.Trim() == "")                       // si le texte est vide
                return DBNull.Value;                      // case vide -> NULL dans la base
            return texte.Trim();                          // sinon le texte sans espaces autour
        }

        public static bool TelephoneValide(string tel)    // vrai si le téléphone est vide ou fait 10 chiffres
        {
            tel = tel.Trim();                             // on enlève les espaces autour
            if (tel == "")                                // vide = accepté (pas obligatoire)
                return true;                              // on répond oui (true)
            if (tel.Length != 10)                         // pas 10 caractères = refusé
                return false;                             // on répond non (false)
            foreach (char c in tel)                       // on regarde chaque caractère
            {
                if (c < '0' || c > '9')                   // si ce n'est pas un chiffre de 0 à 9 = refusé
                    return false;                         // on répond non (false)
            }
            return true;                                  // on répond oui (true)
        }

        public static bool EmailValide(string email)                                 // vrai si l'email est vide ou de la forme texte@texte.texte
        {
            email = email.Trim();                                                    // on enlève les espaces autour
            if (email == "")                                                         // vide = accepté (pas obligatoire)
                return true;                                                         // on répond oui (true)
            if (email.Contains(' '))                                                 // un espace au milieu = refusé
                return false;                                                        // on répond non (false)
            int arobase = email.IndexOf('@');                                        // position du premier @ (-1 s'il n'y en a pas)
            if (arobase != email.LastIndexOf('@'))                                   // il y a deux @ = refusé
                return false;                                                        // on répond non (false)
            int point = email.LastIndexOf('.');                                      // position du dernier point
            return arobase > 0 && point > arobase + 1 && point < email.Length - 1;   // du texte avant @, un point après @, du texte après le point
        }

        public static string MotRecherche(string texte)     // prépare le texte cherché pour LIKE : %texte%
        {
            // dans LIKE, les signes [ % _ ont un sens spécial ; entre crochets, ils redeviennent des caractères normaux
            texte = texte.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return "%" + texte + "%";                       // % = n'importe quel texte avant ou après
        }

        // ---------- Grilles ----------

        public static int TrouverLigne(DataGridView grille, string colonneId, string id)     // le numéro de la ligne qui a cet id (-1 si elle n'y est pas)
        {
            if (id == "") return -1;                                                         // aucun id : rien à chercher
            foreach (DataGridViewRow ligne in grille.Rows)                                   // on passe chaque ligne
            {
                if (Convert.ToString(ligne.Cells[colonneId].Value) == id)                    // c'est le même id ?
                    return ligne.Index;                                                      // on a trouvé
            }
            return -1;                                                                       // pas trouvé
        }

        public static void Surligner(DataGridView grille, string colonneId, string id)       // surligne la ligne affichée dans le formulaire (après un tri par exemple)
        {
            grille.ClearSelection();                                                         // d'abord, plus rien n'est surligné
            int index = TrouverLigne(grille, colonneId, id);                                 // où est la ligne maintenant ?
            if (index == -1) return;                                                         // elle n'y est pas : on s'arrête
            grille.CurrentCell = grille.Rows[index].Cells.Cast<DataGridViewCell>().First(c => c.Visible);   // la ligne active = celle du formulaire
            grille.Rows[index].Selected = true;                                              // on la surligne
        }

        // ---------- Stages ----------

        public static string StatutSelonDates(DateTime debut, DateTime fin)   // donne le statut d'un stage avec ses dates
        {
            DateTime aujourdhui = DateTime.Today;                             // la date du jour
            if (fin.Date < aujourdhui)                                        // la fin est passée
                return "Terminé";                                             // -> Terminé
            if (debut.Date <= aujourdhui)                                     // le début est passé (et pas la fin)
                return "En cours";                                            // -> En cours
            return "Prévu";                                                   // sinon : pas encore commencé -> Prévu
        }

        public static string Anglais(string? valeur)                      // la base garde ses valeurs en français : on les traduit pour l'écran
        {
            if (valeur == "Prévu") return "Planned";                      // les 3 statuts
            if (valeur == "En cours") return "In progress";
            if (valeur == "Terminé") return "Finished";
            if (valeur == "Initiation") return "Introductory";            // les 3 types de stage
            if (valeur == "Technique") return "Technical";
            if (valeur == "PFE") return "Final project";
            return valeur ?? "";                                          // un autre texte : on ne change rien
        }

        public static void MettreAJourStatuts()                          // met à jour le statut de TOUS les stages selon la date du jour
        {
            // CASE WHEN = le if / else du SQL
            string sql = @"UPDATE STAGE SET statut =
                               CASE
                                   WHEN dateFin < CAST(GETDATE() AS DATE)    THEN N'Terminé'
                                   WHEN dateDebut <= CAST(GETDATE() AS DATE) THEN N'En cours'
                                   ELSE N'Prévu'
                               END";
            using (SqlConnection cn = new SqlConnection(Connexion.cs))   // connexion à SQL Server (fermée toute seule à la fin du using)
            {
                SqlCommand cmd = new SqlCommand(sql, cn);                // la commande SQL, sur cette connexion
                cn.Open();                                               // on ouvre la connexion
                cmd.ExecuteNonQuery();                                   // on exécute la commande dans la base
            }
        }
    }
}
