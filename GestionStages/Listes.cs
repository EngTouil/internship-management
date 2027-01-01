using System.Collections;                 // pour IList
using System.ComponentModel;              // pour DesignerSerializationVisibility
using System.Diagnostics.CodeAnalysis;    // pour AllowNull
using System.Drawing.Drawing2D;           // pour SmoothingMode
using System.Runtime.InteropServices;     // pour DllImport

namespace GestionStages
{
    // La petite fenêtre qui s'ouvre sous un champ (liste de noms ou calendrier). Elle se ferme toute seule quand on clique ailleurs.
    internal class FenetreFlottante : ToolStripDropDown
    {
        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr fenetre, int option, ref int valeur, int taille);

        DateTime fermeture = DateTime.MinValue;                                  // l'heure de la dernière fermeture

        public bool VientDeSeFermer                                              // un clic sur le champ ferme la fenêtre : il ne doit pas la rouvrir aussitôt
        {
            get { return (DateTime.Now - fermeture).TotalMilliseconds < 200; }
        }

        public FenetreFlottante(Control contenu)
        {
            AutoSize = true;
            Padding = new Padding(1);                                            // 1 pixel de bordure
            BackColor = Theme.Saisie;
            DropShadowEnabled = true;                                            // une ombre légère
            Renderer = new Dessin();
            ToolStripControlHost hote = new ToolStripControlHost(contenu);       // on met le contenu dedans
            hote.Margin = new Padding(0);
            hote.Padding = new Padding(0);
            Items.Add(hote);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int petitsCoins = 3;
            DwmSetWindowAttribute(Handle, 33, ref petitsCoins, sizeof(int));     // coins arrondis (Windows 11 ; ignoré avant)
        }

        protected override void OnClosed(ToolStripDropDownClosedEventArgs e)
        {
            base.OnClosed(e);
            fermeture = DateTime.Now;
        }

        public void Montrer(Control champ)                                       // ouvre la fenêtre juste sous le champ
        {
            Show(champ, new Point(0, champ.Height + 2), ToolStripDropDownDirection.BelowRight);
        }

        private class Dessin : ToolStripRenderer                                 // une simple bordure grise
        {
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (Pen stylo = new Pen(Theme.BordureChamp))
                    e.Graphics.DrawRectangle(stylo, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }
        }
    }

    // Liste déroulante moderne. Elle remplace le ComboBox de Windows et s'utilise pareil :
    // DataSource, DisplayMember, ValueMember, SelectedValue, SelectedIndex, Items...  (tout vient de ListControl, la classe mère de ComboBox)
    internal class ListeDeroulante : ListControl
    {
        readonly List<object> elements = new List<object>();                     // les lignes de la liste
        readonly ListBox choix = new ListBox();                                  // la liste qui s'ouvre
        readonly FenetreFlottante fenetre;                                       // la fenêtre qui la contient
        int index = -1;                                                          // la ligne choisie (-1 = aucune)
        bool sourisDessus = false;

        public event EventHandler? SelectionChangeCommitted;                     // l'utilisateur vient de choisir une ligne

        public ListeDeroulante()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            FormattingEnabled = true;
            TabStop = true;
            Cursor = Cursors.Hand;

            choix.BorderStyle = BorderStyle.None;
            choix.BackColor = Theme.Saisie;
            choix.DrawMode = DrawMode.OwnerDrawFixed;                            // on dessine les lignes nous-mêmes
            choix.IntegralHeight = false;
            choix.DrawItem += Choix_DrawItem;
            choix.MouseMove += (sender, e) =>                                    // la ligne sous la souris s'éclaire
            {
                int i = choix.IndexFromPoint(e.Location);
                if (i >= 0 && i != choix.SelectedIndex) choix.SelectedIndex = i;
            };
            choix.MouseClick += (sender, e) => Choisir(choix.IndexFromPoint(e.Location));
            choix.KeyDown += (sender, e) => { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab) { Choisir(choix.SelectedIndex); e.Handled = true; } };
            fenetre = new FenetreFlottante(choix);
            fenetre.Closed += (sender, e) => Invalidate();                       // le cadre redevient gris
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<object> Items { get { return elements; } }                   // pour ajouter des lignes à la main (Items.Add)

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override int SelectedIndex                                        // le numéro de la ligne choisie
        {
            get { return index; }
            set
            {
                if (value < -1 || value >= elements.Count) value = -1;           // numéro impossible = rien
                if (index == value) return;                                      // rien ne change
                index = value;
                if (DataManager != null && index != -1 && DataManager.Position != index)
                    DataManager.Position = index;                                // la source de données suit
                Invalidate();
                OnSelectedIndexChanged(EventArgs.Empty);
            }
        }

        [AllowNull, Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text                                              // le texte affiché
        {
            get { return index == -1 ? "" : GetItemText(elements[index]) ?? ""; }
            set { }                                                              // on ne tape pas dedans : on choisit
        }

        protected override void SetItemsCore(IList items)                        // appelé par Windows Forms quand DataSource change
        {
            elements.Clear();
            foreach (object? o in items) if (o != null) elements.Add(o);
            index = -1;
            if (DataManager != null) SelectedIndex = DataManager.Position;       // même habitude que ComboBox : la 1re ligne
            Invalidate();
        }

        protected override void SetItemCore(int i, object value) { elements[i] = value; Invalidate(); }
        protected override void RefreshItem(int i) { Invalidate(); }
        protected override void RefreshItems()                                   // relit toutes les lignes de la source de données
        {
            if (DataManager != null) SetItemsCore(DataManager.List);
            else Invalidate();
        }
        protected override void OnDataSourceChanged(EventArgs e) { base.OnDataSourceChanged(e); RefreshItems(); }   // nouvelle source : on relit tout (sinon les anciens noms restent)

        private void Choisir(int i)                                              // l'utilisateur a choisi la ligne i
        {
            fenetre.Close();
            if (i < 0) return;
            SelectedIndex = i;
            SelectionChangeCommitted?.Invoke(this, EventArgs.Empty);
            Focus();
        }

        private void Ouvrir()                                                    // ouvre la liste sous le champ
        {
            if (!Enabled || elements.Count == 0) return;
            choix.Font = Font;
            choix.ItemHeight = Math.Min(255, LogicalToDeviceUnits(34));          // des lignes hautes, faciles à cliquer
            choix.Items.Clear();
            int large = Width - 2;
            foreach (object o in elements)
            {
                string t = GetItemText(o) ?? "";
                choix.Items.Add(t);
                large = Math.Max(large, TextRenderer.MeasureText(t, Font).Width + LogicalToDeviceUnits(40));   // assez large pour le plus long texte
            }
            large = Math.Min(large, Math.Max(Width - 2, LogicalToDeviceUnits(520)));
            Size taille = new Size(large, Math.Min(elements.Count, 8) * choix.ItemHeight);   // 8 lignes au maximum, puis on fait défiler
            choix.MinimumSize = taille;
            choix.MaximumSize = taille;
            choix.Size = taille;
            choix.SelectedIndex = index;
            fenetre.Montrer(this);
            choix.Focus();
            Invalidate();
        }

        private void Choix_DrawItem(object? sender, DrawItemEventArgs e)         // dessine une ligne de la liste ouverte
        {
            if (e.Index < 0 || e.Bounds.Width < 1 || e.Bounds.Height < 1) return;
            bool eclairee = (e.State & DrawItemState.Selected) != 0;
            using (BufferedGraphics memoire = BufferedGraphicsManager.Current.Allocate(e.Graphics, e.Bounds))   // en mémoire d'abord : pas de clignotement
            {
                memoire.Graphics.Clear(eclairee ? Theme.Selection : Theme.Saisie);
                Rectangle zone = new Rectangle(e.Bounds.X + LogicalToDeviceUnits(12), e.Bounds.Y, e.Bounds.Width - LogicalToDeviceUnits(16), e.Bounds.Height);
                TextRenderer.DrawText(memoire.Graphics, Convert.ToString(choix.Items[e.Index]), Font, zone, eclairee ? Theme.SelectionTexte : Theme.Texte,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsTranslateTransform);
                memoire.Render(e.Graphics);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)                    // clic : on ouvre la liste
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus();
            if (!fenetre.VientDeSeFermer) Ouvrir();
        }

        protected override bool IsInputKey(Keys keyData)                         // les flèches servent à changer de ligne
        {
            Keys k = keyData & Keys.KeyCode;
            return k == Keys.Up || k == Keys.Down || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)                        // utilisation au clavier
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.F4 || e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || (e.Alt && e.KeyCode == Keys.Down)) { Ouvrir(); e.Handled = true; return; }
            int nouveau = index;
            if (e.KeyCode == Keys.Down) nouveau = Math.Min(index + 1, elements.Count - 1);
            if (e.KeyCode == Keys.Up && index > 0) nouveau = index - 1;
            if (nouveau == index) return;
            SelectedIndex = nouveau;
            SelectionChangeCommitted?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }                        // cadre violet
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }                      // cadre gris
        protected override void OnMouseEnter(EventArgs e) { sourisDessus = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { sourisDessus = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnPaintBackground(PaintEventArgs e) { }          // tout est dessiné dans OnPaint, en une fois

        protected override void OnPaint(PaintEventArgs e)                        // dessine le champ fermé
        {
            Graphics g = e.Graphics;
            Arrondi.DessinerCadre(this, g, Enabled ? Theme.Saisie : Theme.SaisieBloquee, Focused || fenetre.Visible);
            int marge = LogicalToDeviceUnits(10), fleche = LogicalToDeviceUnits(30);
            string texte = index == -1 && Enabled ? "Choose..." : Text;         // aide grise quand rien n'est choisi
            TextRenderer.DrawText(g, texte, Font, new Rectangle(marge, 0, Width - marge - fleche, Height), index == -1 ? Theme.TexteDesactive : Theme.Texte,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            float x = Width - fleche / 2F - 2, y = Height / 2F, d = LogicalToDeviceUnits(4);   // la petite flèche fine
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen stylo = new Pen(!Enabled ? Theme.TexteDesactive : sourisDessus ? Theme.Titre : Theme.TexteDoux, LogicalToDeviceUnits(2) * 0.8F))
                g.DrawLines(stylo, new PointF[] { new PointF(x - d, y - d / 2), new PointF(x, y + d / 2), new PointF(x + d, y - d / 2) });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) fenetre.Dispose();                                    // on libère la liste avec le champ
            base.Dispose(disposing);
        }
    }

    internal class ListeACocher : CheckedListBox                                 // liste de cases à cocher modernes (les étudiants d'un stage)
    {
        public ListeACocher()
        {
            BorderStyle = BorderStyle.None;                                      // le cadre arrondi est dessiné par CadreListe
            CheckOnClick = true;                                                 // un seul clic pour cocher
            IntegralHeight = false;
            BackColor = Theme.Saisie;
        }

        public override int ItemHeight                                           // hauteur d'une ligne, adaptée au zoom de l'écran
        {
            get { return LogicalToDeviceUnits(26); }
            set { }
        }

        protected override void OnDrawItem(DrawItemEventArgs e)                  // dessine une ligne : case + nom, sans fond bleu
        {
            if (e.Index < 0 || e.Index >= Items.Count || e.Bounds.Width < 1 || e.Bounds.Height < 1) return;
            using (BufferedGraphics memoire = BufferedGraphicsManager.Current.Allocate(e.Graphics, e.Bounds))   // en mémoire d'abord
            {
                Graphics g = memoire.Graphics;
                g.Clear(Enabled ? Theme.Saisie : Theme.SaisieBloquee);
                int cote = LogicalToDeviceUnits(16);
                Rectangle carre = new Rectangle(e.Bounds.X + 1, e.Bounds.Y + (e.Bounds.Height - cote) / 2, cote, cote);
                Arrondi.DessinerCoche(g, carre, GetItemChecked(e.Index), Enabled, false);
                Rectangle zone = new Rectangle(carre.Right + LogicalToDeviceUnits(8), e.Bounds.Y, e.Bounds.Width - carre.Width - LogicalToDeviceUnits(10), e.Bounds.Height);
                TextRenderer.DrawText(g, GetItemText(Items[e.Index]), Font, zone, Enabled ? Theme.Texte : Theme.TexteDoux,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsTranslateTransform);
                memoire.Render(e.Graphics);
            }
        }
    }

    internal class CadreListe : Panel                                            // le cadre arrondi autour d'une ListeACocher
    {
        public CadreListe()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            foreach (Control c in Controls) c.BackColor = Enabled ? Theme.Saisie : Theme.SaisieBloquee;   // gris clair en lecture seule
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }          // tout est dessiné dans OnPaint

        protected override void OnPaint(PaintEventArgs e)
        {
            Arrondi.DessinerCadre(this, e.Graphics, Enabled ? Theme.Saisie : Theme.SaisieBloquee, false);
        }
    }
}
