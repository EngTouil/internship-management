using System.Drawing.Drawing2D;     // pour GraphicsPath
using System.Globalization;         // pour CultureInfo

namespace GestionStages
{
    // Notre calendrier. On ne peut pas changer les couleurs de celui de Windows (MonthCalendar).
    internal class Calendrier : Control
    {
        public static readonly DateTime Min = new DateTime(1753, 1, 1);          // la plus petite date acceptée par SQL Server (type DATETIME)
        public static readonly DateTime Max = new DateTime(9998, 12, 31);        // la plus grande

        static readonly CultureInfo anglais = CultureInfo.GetCultureInfo("en-GB");
        static readonly string[] jours = { "Mo", "Tu", "We", "Th", "Fr", "Sa", "Su" };   // la semaine commence le lundi

        DateTime choisi = DateTime.Today;                                        // le jour choisi
        DateTime mois = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);   // le 1er jour du mois affiché
        Point souris = new Point(-1, -1);                                        // où est la souris (pour éclairer le jour)

        public event Action<DateTime>? JourChoisi;                               // l'utilisateur a choisi un jour

        public Calendrier()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.Selectable, true);
            BackColor = Theme.Saisie;
            Font = new Font("Segoe UI", 9.75F);
        }

        // 7 colonnes et 9 lignes : le mois, les noms des jours, 6 semaines, « Aujourd'hui »
        private int Case { get { return LogicalToDeviceUnits(36); } }            // la largeur d'une case
        private int Ligne { get { return LogicalToDeviceUnits(32); } }           // la hauteur d'une ligne
        private int Marge { get { return LogicalToDeviceUnits(8); } }
        public Size Taille { get { return new Size(7 * Case + 2 * Marge, 9 * Ligne + 2 * Marge); } }

        public void Placer(DateTime jour)                                        // montre et choisit ce jour
        {
            choisi = jour < Min ? Min : jour > Max ? Max : jour.Date;
            mois = new DateTime(choisi.Year, choisi.Month, 1);
            Invalidate();
        }

        private void ChangerMois(int combien)                                    // -1 = mois d'avant, 1 = mois d'après
        {
            DateTime limite = combien < 0 ? Min : new DateTime(Max.Year, Max.Month, 1);
            if (mois == limite) return;                                          // on ne sort pas des dates possibles
            mois = mois.AddMonths(combien);
            Invalidate();
        }

        private DateTime PremierJour()                                           // le lundi en haut à gauche
        {
            int recul = ((int)mois.DayOfWeek + 6) % 7;                           // lundi = 0 ... dimanche = 6
            return mois == Min ? mois : mois.AddDays(-recul);                    // le 1/1/1753 est un lundi : rien à reculer
        }

        private Rectangle Zone(int colonne, int ligne, int largeur)              // le rectangle d'une ou plusieurs cases
        {
            return new Rectangle(Marge + colonne * Case, Marge + ligne * Ligne, largeur * Case, Ligne);
        }

        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); souris = e.Location; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); souris = new Point(-1, -1); Invalidate(); }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); ChangerMois(e.Delta > 0 ? -1 : 1); }   // la molette change de mois

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (Zone(0, 0, 1).Contains(e.Location)) ChangerMois(-1);             // la flèche de gauche
            else if (Zone(6, 0, 1).Contains(e.Location)) ChangerMois(1);         // la flèche de droite
        }

        protected override void OnMouseUp(MouseEventArgs e)                      // on choisit quand le bouton de la souris est relâché
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            if (Zone(0, 8, 7).Contains(e.Location)) { JourChoisi?.Invoke(DateTime.Today); return; }   // « Aujourd'hui »
            for (int i = 0; i < 42; i++)                                         // on cherche le jour cliqué
                if (Zone(i % 7, 2 + i / 7, 1).Contains(e.Location))
                {
                    JourChoisi?.Invoke(PremierJour().AddDays(i));
                    return;
                }
        }

        protected override bool IsInputKey(Keys keyData)                         // les flèches déplacent le jour choisi
        {
            Keys k = keyData & Keys.KeyCode;
            return k == Keys.Up || k == Keys.Down || k == Keys.Left || k == Keys.Right || k == Keys.Enter || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left && choisi > Min) Placer(choisi.AddDays(-1));
            if (e.KeyCode == Keys.Right) Placer(choisi.AddDays(1));
            if (e.KeyCode == Keys.Up && choisi > Min.AddDays(7)) Placer(choisi.AddDays(-7));
            if (e.KeyCode == Keys.Down) Placer(choisi.AddDays(7));
            if (e.KeyCode == Keys.PageUp && choisi > Min.AddMonths(1)) Placer(choisi.AddMonths(-1));
            if (e.KeyCode == Keys.PageDown) Placer(choisi.AddMonths(1));
            if (e.KeyCode == Keys.Enter) JourChoisi?.Invoke(choisi);
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }          // tout est dessiné dans OnPaint, en une fois

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Saisie);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Font gras = new Font(Font, FontStyle.Bold))
            {
                Ecrire(g, mois.ToString("MMMM yyyy", anglais), gras, Zone(1, 0, 5), Theme.Titre);   // « décembre 2026 »
                Fleche(g, Zone(0, 0, 1), -1);
                Fleche(g, Zone(6, 0, 1), 1);
                for (int i = 0; i < 7; i++) Ecrire(g, jours[i], Font, Zone(i, 1, 1), Theme.TexteDoux);

                DateTime premier = PremierJour();
                for (int i = 0; i < 42; i++)                                     // 6 semaines de 7 jours
                {
                    DateTime jour = premier.AddDays(i);
                    Rectangle r = Zone(i % 7, 2 + i / 7, 1);
                    bool estChoisi = jour == choisi;
                    if (estChoisi) Fond(g, r, Theme.Bouton);                     // le jour choisi : plein
                    else if (r.Contains(souris)) Fond(g, r, Theme.Selection);    // sous la souris : gris
                    Color encre = estChoisi ? Theme.BoutonTexte : jour.Month == mois.Month ? Theme.Texte : Theme.TexteDesactive;   // les autres mois sont plus clairs
                    Ecrire(g, jour.Day.ToString(), jour == DateTime.Today ? gras : Font, r, encre);
                }

                Rectangle bas = Zone(0, 8, 7);
                if (bas.Contains(souris)) Fond(g, bas, Theme.Selection);
                Ecrire(g, "Today: " + DateTime.Today.ToString("dd/MM/yyyy"), Font, bas, Theme.TexteDoux);
            }
        }

        private void Fond(Graphics g, Rectangle r, Color couleur)                // un petit rectangle arrondi
        {
            r.Inflate(-LogicalToDeviceUnits(2), -LogicalToDeviceUnits(1));
            using (GraphicsPath chemin = Arrondi.Chemin(r, LogicalToDeviceUnits(6)))
            using (SolidBrush pinceau = new SolidBrush(couleur))
                g.FillPath(pinceau, chemin);
        }

        private void Fleche(Graphics g, Rectangle r, int sens)                   // la flèche du mois d'avant (-1) ou d'après (1)
        {
            if (r.Contains(souris)) Fond(g, r, Theme.Selection);
            float x = r.X + r.Width / 2F, y = r.Y + r.Height / 2F, d = LogicalToDeviceUnits(4);
            using (Pen stylo = new Pen(Theme.Titre, LogicalToDeviceUnits(2) * 0.8F))
                g.DrawLines(stylo, new PointF[] { new PointF(x - sens * d / 2, y - d), new PointF(x + sens * d / 2, y), new PointF(x - sens * d / 2, y + d) });
        }

        private static void Ecrire(Graphics g, string texte, Font police, Rectangle r, Color couleur)   // un texte au centre
        {
            TextRenderer.DrawText(g, texte, police, r, couleur, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
