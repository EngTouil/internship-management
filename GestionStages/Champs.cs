using System.ComponentModel;                   // pour DesignerSerializationVisibility
using System.Diagnostics.CodeAnalysis;         // pour AllowNull

namespace GestionStages
{
    // Zone de texte moderne : un cadre arrondi (dessiné par nous) avec une vraie TextBox sans bord à l'intérieur.
    // Quand on passe d'un champ à l'autre, seul ce petit cadre est redessiné : rien ne clignote autour.
    internal class ChampTexte : Control
    {
        protected readonly TextBox interne = new TextBox();                      // la vraie zone de saisie

        public ChampTexte()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.ContainerControl, true);
            SetStyle(ControlStyles.Selectable, false);                           // la touche Tab va directement dans la TextBox
            TabStop = false;
            Cursor = Cursors.IBeam;                                              // le curseur de texte sur tout le cadre
            interne.BorderStyle = BorderStyle.None;                              // pas de bord carré
            interne.BackColor = Theme.Saisie;
            interne.ForeColor = Theme.Texte;
            interne.TextChanged += (sender, e) => OnTextChanged(e);              // on fait suivre les évènements
            interne.SizeChanged += (sender, e) => Placer();                      // sa hauteur suit la police : on la recentre
            interne.KeyUp += (sender, e) => OnKeyUp(e);
            interne.Enter += (sender, e) => Invalidate();                        // cadre violet
            interne.Leave += (sender, e) => { Invalidate(); OnSortie(); };       // cadre gris
            Controls.Add(interne);
        }

        [AllowNull]
        public override string Text                                              // le texte tapé
        {
            get { return interne.Text; }
            set { interne.Text = value; }
        }

        [DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ReadOnly                                                     // true = on lit seulement
        {
            get { return interne.ReadOnly; }
            set
            {
                interne.ReadOnly = value;
                Colorer();
                interne.TabStop = !value;                                        // Tab saute les champs qu'on ne peut pas modifier
                Invalidate();
            }
        }

        [DefaultValue(32767), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int MaxLength                                                     // nombre maximum de lettres
        {
            get { return interne.MaxLength; }
            set { interne.MaxLength = value; }
        }

        [DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Multiline                                                    // plusieurs lignes (description)
        {
            get { return interne.Multiline; }
            set { interne.Multiline = value; Placer(); }
        }

        [DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string PlaceholderText                                            // le texte gris quand la case est vide
        {
            get { return interne.PlaceholderText; }
            set { interne.PlaceholderText = value; }
        }

        [DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool UseSystemPasswordChar                                        // true = des points à la place des lettres
        {
            get { return interne.UseSystemPasswordChar; }
            set { interne.UseSystemPasswordChar = value; }
        }

        public new bool Focus()                                                  // le curseur va à la fin du texte (sans tout surligner en bleu)
        {
            bool ok = interne.Focus();
            interne.Select(interne.TextLength, 0);
            return ok;
        }
        public void Clear() { interne.Clear(); }                                 // vide la case

        protected override bool ScaleChildren { get { return false; } }          // au zoom 150 %, c'est Placer qui place la TextBox (pas Windows Forms)
        protected virtual int PlaceADroite() { return 0; }                       // place gardée à droite (pour une icône)
        protected virtual void OnSortie() { }                                    // on vient de quitter la case

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); interne.Focus(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); interne.Focus(); }   // clic sur le cadre = on écrit
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Colorer(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Placer(); }   // autre taille de texte : on recentre

        private void Colorer()                                                   // blanc = on peut écrire, gris clair = on lit seulement
        {
            interne.BackColor = Enabled && !interne.ReadOnly ? Theme.Saisie : Theme.SaisieBloquee;
            Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs levent) { base.OnLayout(levent); Placer(); }
        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); Placer(); }          // aussi quand le zoom de l'écran change la taille
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Placer(); }

        private void Placer()                                                    // place la TextBox au milieu du cadre
        {
            int margeX = LogicalToDeviceUnits(10), margeY = LogicalToDeviceUnits(8);
            int largeur = Math.Max(1, Width - 2 * margeX - PlaceADroite());
            if (interne.Multiline)
                interne.SetBounds(margeX, margeY, largeur, Math.Max(1, Height - 2 * margeY));
            else
                interne.SetBounds(margeX, Math.Max(1, (Height - interne.PreferredHeight) / 2), largeur, interne.PreferredHeight);
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }          // tout est dessiné dans OnPaint, en une fois

        protected override void OnPaint(PaintEventArgs e)
        {
            Arrondi.DessinerCadre(this, e.Graphics, interne.BackColor, interne.Focused && !interne.ReadOnly);
        }
    }

    internal class ChampRecherche : ChampTexte                                   // case Rechercher : elle attend la fin de la frappe avant de chercher
    {
        readonly System.Windows.Forms.Timer attente = new System.Windows.Forms.Timer();   // le Timer qui attend

        public event EventHandler? RechercheDemandee;                            // la page écoute cet évènement pour recharger sa grille

        public ChampRecherche()
        {
            attente.Interval = 250;                                              // un quart de seconde sans taper = on cherche
            attente.Tick += (sender, e) =>                                       // quand l'attente est finie
            {
                attente.Stop();                                                  // une seule fois
                RechercheDemandee?.Invoke(this, EventArgs.Empty);                // on prévient la page
            };
        }

        protected override void OnTextChanged(EventArgs e)                       // à chaque lettre tapée
        {
            base.OnTextChanged(e);
            attente.Stop();                                                      // on recommence l'attente à zéro
            attente.Start();
        }

        public void Effacer()                                                    // vide la case SANS lancer une recherche
        {
            Text = "";                                                           // la case est vide
            attente.Stop();                                                      // on annule la recherche prévue
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) attente.Dispose();                                    // on libère le Timer avec la case
            base.Dispose(disposing);
        }
    }

    internal class PanneauChamps : TableLayoutPanel                              // le tableau qui range les champs, dessiné sans clignotement
    {
        public PanneauChamps()
        {
            DoubleBuffered = true;                                               // on dessine en mémoire puis on affiche d'un coup
        }
    }

    internal class Texte : Label                                                 // un texte qui commence exactement au bord (un Label normal laisse un petit vide à gauche)
    {
        public Texte()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);                 // dessin sans clignotement
        }

        public override Size GetPreferredSize(Size proposedSize)                 // la taille quand AutoSize = true
        {
            Size t = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            return new Size(t.Width + Padding.Horizontal + 2, t.Height + Padding.Vertical);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            TextFormatFlags place = TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
            if (TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.MiddleRight || TextAlign == ContentAlignment.MiddleCenter) place |= TextFormatFlags.VerticalCenter;
            if (TextAlign == ContentAlignment.BottomLeft) place |= TextFormatFlags.Bottom;
            if (TextAlign == ContentAlignment.MiddleRight) place |= TextFormatFlags.Right;
            if (TextAlign == ContentAlignment.MiddleCenter) place |= TextFormatFlags.HorizontalCenter;
            Rectangle zone = new Rectangle(Padding.Left, Padding.Top, Width - Padding.Horizontal, Height - Padding.Vertical);
            TextRenderer.DrawText(e.Graphics, Text, Font, zone, ForeColor, place);
        }
    }

    internal class TexteGauche : Texte                                           // texte collé à gauche : sa largeur suit son contenu, et il reste centré en hauteur
    {
        public TexteGauche()
        {
            AutoSize = false;
            Dock = DockStyle.Left;
            TextAlign = ContentAlignment.MiddleLeft;
        }

        private void Ajuster() { Width = GetPreferredSize(Size.Empty).Width; }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Ajuster(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Ajuster(); }
        protected override void OnPaddingChanged(EventArgs e) { base.OnPaddingChanged(e); Ajuster(); }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Ajuster(); }
    }

    internal class Etiquette : Texte                                             // petit titre gris au-dessus d'un champ
    {
        public Etiquette()
        {
            AutoSize = false;
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ForeColor = Theme.TexteDoux;
            Margin = new Padding(0);
            Padding = new Padding(0, 0, 0, 6);                                   // un petit vide avant le champ
            TextAlign = ContentAlignment.BottomLeft;                             // le titre est près de SON champ, loin de celui du dessus
        }
    }

    internal class TitreCarte : Texte                                            // titre en haut d'une carte
    {
        public TitreCarte()
        {
            AutoSize = false;
            Dock = DockStyle.Top;
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ForeColor = Theme.Titre;
            Height = 40;
            TextAlign = ContentAlignment.TopLeft;
        }
    }
}
