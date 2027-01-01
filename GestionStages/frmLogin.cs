using System.Data;                      // pour DataTable
using System.Security.Cryptography;     // pour Rfc2898DeriveBytes (hachage du mot de passe)
using Microsoft.Data.SqlClient;         // pour SqlConnection, SqlCommand... (paquet NuGet)

namespace GestionStages
{
    public partial class frmLogin : Form
    {
        private int essaisMax = 3;              // nombre d'essais avant le blocage
        private int dureeBlocage = 30;          // durée du blocage en secondes

        private int essais = 0;              // le nombre d'essais ratés
        private bool dejaMontree = false;    // vrai après la première apparition de la fenêtre
        private int secondesRestantes = 0;   // le compte à rebours pendant le blocage

        public frmLogin()
        {
            InitializeComponent();
        }

        protected override void OnHandleCreated(EventArgs e)   // la fenêtre vient d'être créée
        {
            base.OnHandleCreated(e);
            Sombre.BarreTitre(this);                           // la barre de titre est noire (voir Sombre.cs)
            if (!dejaMontree) Apparition.Cacher(this);         // invisible pendant son premier dessin (voir Apparition.cs)
        }

        protected override void OnShown(EventArgs e)           // la fenêtre est ouverte
        {
            dejaMontree = true;
            Apparition.Montrer(this);                          // elle apparaît d'un seul coup
            txtUtilisateur.Focus();                            // le curseur est directement dans la première case
            base.OnShown(e);
        }

        private void frmLogin_Load(object sender, EventArgs e)   // quand la fenêtre s'ouvre
        {
            if (BackgroundImage != null)                         // on met l'image à la taille de la fenêtre UNE fois (sinon Windows la recalcule à chaque dessin)
            {
                BackgroundImage = new Bitmap(BackgroundImage, ClientSize);   // la carte recopie le morceau qui est derrière elle (voir Cartes.cs)
                BackgroundImageLayout = ImageLayout.None;        // elle est déjà à la bonne taille
            }
            lblErreur.Text = "";                                 // pas de message d'erreur au départ
            VerifierMajuscules();                                // on regarde tout de suite si Verr. Maj est allumé
        }

        private void btnConnexion_Click(object sender, EventArgs e)   // clic sur le bouton « connexion »
        {
            if (txtUtilisateur.Text.Trim() == "" || txtMotDePasse.Text == "")   // 1) une case est vide
            {
                lblErreur.Text = "Enter the username and the password.";   // message en rouge
                if (txtUtilisateur.Text.Trim() == "") txtUtilisateur.Focus();   // le curseur va dans la case vide
                else txtMotDePasse.Focus();
                return;                                               // on s'arrête ici
            }

            bool bon;                                                 // la réponse de la vérification
            try                                                       // on essaie ; si une erreur arrive, on passe dans catch
            {
                bon = MotDePasseCorrect(txtUtilisateur.Text.Trim(), txtMotDePasse.Text);   // on compare avec la table UTILISATEUR
            }
            catch (Exception ex)                                      // la base ne répond pas : ce n'est pas un essai raté
            {
                Outils.Erreur("Cannot connect to the database.\nCheck that SQL Server is running and that the gestion_stages.sql script has been executed.\n\n" + ex.Message);
                return;                                               // on s'arrête ici
            }

            if (bon)                                // 2) le nom et le mot de passe sont bons
            {
                frmMenu menu = new frmMenu(txtUtilisateur.Text.Trim());   // la fenêtre principale
                menu.Shown += (envoyeur, args) => Hide();       // on cache la connexion seulement quand le menu est affiché (pas de trou entre les deux)
                menu.FormClosed += (envoyeur, args) => Close(); // quand le menu se ferme, l'application se termine
                menu.Show();                                    // on l'ouvre
                return;                                         // on s'arrête ici
            }

            essais = essais + 1;     // 3) le nom ou le mot de passe est faux : un essai raté de plus
            txtMotDePasse.Clear();   // on vide la case

            if (essais >= essaisMax)   // si c'est le 3e essai raté
            {
                Bloquer();             // on bloque 30 secondes
                return;                // on s'arrête ici
            }

            int reste = essaisMax - essais;   // les essais qui restent
            lblErreur.Text = "Wrong username or password. Attempts left: " + reste + ".";   // message en rouge
            txtMotDePasse.Focus();            // le curseur va dans « mot de passe »
        }

        private bool MotDePasseCorrect(string nom, string motDePasse)     // vrai si ce mot de passe est celui de cet utilisateur
        {
            string sql = "SELECT sel, hash FROM UTILISATEUR WHERE nomUtilisateur = @nom";   // le mot de passe n'est PAS dans la base : seulement son hash
            SqlDataAdapter da = new SqlDataAdapter(sql, Connexion.cs);    // l'adaptateur va exécuter le SELECT
            da.SelectCommand.Parameters.AddWithValue("@nom", nom);        // @nom = le nom tapé
            DataTable dt = new DataTable();                               // un tableau vide en mémoire
            da.Fill(dt);                                                  // on remplit le tableau avec le résultat du SELECT
            if (dt.Rows.Count == 0) return false;                         // cet utilisateur n'existe pas

            byte[] sel = (byte[])dt.Rows[0]["sel"];                       // le sel : des octets au hasard, différents pour chaque utilisateur
            byte[] hashAttendu = (byte[])dt.Rows[0]["hash"];              // le hash enregistré
            // on refait le même calcul avec le mot de passe tapé (PBKDF2, 100 000 tours de SHA-256, 32 octets)
            byte[] hashTape = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, 100000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(hashTape, hashAttendu);   // même hash = même mot de passe
        }

        private void Bloquer()                                            // désactive la saisie et lance le compte à rebours
        {
            secondesRestantes = dureeBlocage;                             // on part de 30
            txtUtilisateur.Enabled = false;
            txtMotDePasse.Enabled = false;                                // on ne peut plus taper
            chkAfficher.Enabled = false;                                  // case Afficher désactivée
            btnConnexion.Enabled = false;                                 // bouton désactivé
            btnConnexion.Text = "Blocked (" + secondesRestantes + " s)";   // le bouton affiche le temps
            lblErreur.Text = "Too many attempts. Try again in " + secondesRestantes + " seconds.";   // message en rouge
            tmrBlocage.Start();                                           // le Timer démarre : il appelle tmrBlocage_Tick chaque seconde
        }

        private void tmrBlocage_Tick(object sender, EventArgs e)   // appelé par le Timer chaque seconde (Interval = 1000)
        {
            secondesRestantes = secondesRestantes - 1;             // une seconde de moins

            if (secondesRestantes > 0)                                        // il reste du temps
            {
                btnConnexion.Text = "Blocked (" + secondesRestantes + " s)";   // le bouton affiche le nouveau temps
                lblErreur.Text = "Too many attempts. Try again in " + secondesRestantes + " seconds.";   // le message suit le compte à rebours
                return;                                                       // on s'arrête ici
            }

            tmrBlocage.Stop();                    // fin du blocage : on arrête le Timer
            essais = 0;                           // 3 nouveaux essais
            txtUtilisateur.Enabled = true;
            txtMotDePasse.Enabled = true;         // on peut retaper
            chkAfficher.Enabled = true;           // case Afficher réactivée
            btnConnexion.Enabled = true;          // bouton réactivé
            btnConnexion.Text = "Log in";   // il reprend son nom
            lblErreur.Text = "";                  // on efface le message
            txtMotDePasse.Focus();                // le curseur va dans « mot de passe »
        }

        private void txtMotDePasse_KeyUp(object sender, KeyEventArgs e)   // après chaque touche tapée dans la case
        {
            VerifierMajuscules();                                         // on regarde si Verr. Maj est allumé
        }

        private void VerifierMajuscules()                                 // affiche « Majuscules activées » si Verr. Maj est allumé
        {
            lblMajuscules.Visible = Control.IsKeyLocked(Keys.CapsLock);   // visible seulement si Verr. Maj est allumé
        }

        private void chkAfficher_CheckedChanged(object sender, EventArgs e)   // la case « Afficher le mot de passe » change
        {
            txtMotDePasse.UseSystemPasswordChar = !chkAfficher.Checked;       // cochée = on voit les lettres, sinon des points
        }

        private void btnQuitter_Click(object sender, EventArgs e)   // clic sur le bouton « quitter »
        {
            tmrBlocage.Stop();                                      // on arrête le Timer s'il tournait
            Close();                                                // on ferme la fenêtre
        }
    }
}
