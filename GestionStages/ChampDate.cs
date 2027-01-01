using System.ComponentModel;     // pour DesignerSerializationVisibility
using System.Globalization;      // pour CultureInfo

namespace GestionStages
{
    // Champ date moderne : on tape la date (jj/mm/aaaa) ou on clique sur l'icône pour ouvrir le calendrier.
    internal class ChampDate : ChampTexte
    {
        static readonly string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd/MM/yy", "d/M/yy", "ddMMyyyy", "dd-MM-yyyy", "d-M-yyyy" };   // les façons d'écrire acceptées
        DateTime valeur = DateTime.Today;                                        // la date choisie
        readonly Calendrier calendrier = new Calendrier();                       // le calendrier (voir Calendrier.cs)
        readonly FenetreFlottante fenetre;                                       // la petite fenêtre qui le contient

        public event EventHandler? ValueChanged;                                 // la date a changé

        public ChampDate()
        {
            calendrier.JourChoisi += jour => { fenetre!.Close(); Value = jour; };   // clic sur un jour
            fenetre = new FenetreFlottante(calendrier);
            interne.MaxLength = 10;
            interne.KeyDown += Interne_KeyDown;
            Ecrire();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Value                                                    // la date choisie
        {
            get { LireTexte(); return valeur; }                                  // on prend aussi ce qui vient d'être tapé
            set
            {
                bool change = valeur != value.Date;
                valeur = value.Date;
                Ecrire();                                                        // la case montre la date
                if (change) ValueChanged?.Invoke(this, EventArgs.Empty);         // on prévient la page
            }
        }

        private void Ecrire() { interne.Text = valeur.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); }

        private void LireTexte()                                                 // transforme le texte tapé en date
        {
            if (interne.Text == valeur.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)) return;   // rien de nouveau
            if (DateTime.TryParseExact(interne.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)
                && d >= Calendrier.Min && d <= Calendrier.Max)
                Value = d;                                                       // la date est bonne
            else
                Ecrire();                                                        // ce n'est pas une date : on remet l'ancienne
        }

        protected override void OnSortie() { LireTexte(); }                      // on quitte la case : on vérifie la date

        private void Interne_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down)) { Ouvrir(); e.Handled = true; }   // ouvrir le calendrier au clavier
            if (e.KeyCode == Keys.Enter) { LireTexte(); e.Handled = true; e.SuppressKeyPress = true; }       // Entrée = valider la date
        }

        private void Ouvrir()                                                    // montre le calendrier sous le champ
        {
            if (!Enabled || ReadOnly) return;
            LireTexte();
            calendrier.Placer(valeur);                                           // le calendrier s'ouvre sur la date actuelle
            calendrier.MinimumSize = calendrier.MaximumSize = calendrier.Size = calendrier.Taille;   // sa taille suit le zoom de l'écran
            fenetre.Montrer(this);
            calendrier.Focus();                                                  // les flèches du clavier marchent tout de suite
        }

        protected override int PlaceADroite() { return LogicalToDeviceUnits(26); }   // la place de l'icône

        protected override void OnMouseMove(MouseEventArgs e)                    // la main sur l'icône, le curseur de texte ailleurs
        {
            base.OnMouseMove(e);
            Cursor = e.X > Width - LogicalToDeviceUnits(36) ? Cursors.Hand : Cursors.IBeam;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && e.X > Width - LogicalToDeviceUnits(36) && !fenetre.VientDeSeFermer) Ouvrir();   // clic sur l'icône
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Font icones = new Font("Segoe MDL2 Assets", 11F))             // l'icône calendrier
                TextRenderer.DrawText(e.Graphics, "\uE787", icones, new Rectangle(Width - LogicalToDeviceUnits(36), 0, LogicalToDeviceUnits(32), Height),
                    Enabled && !ReadOnly ? Theme.TexteDoux : Theme.TexteDesactive, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) fenetre.Dispose();                                    // on libère le calendrier avec le champ
            base.Dispose(disposing);
        }
    }
}
