using System.ComponentModel;        // pour DesignerSerializationVisibility
using System.Drawing.Drawing2D;     // pour GraphicsPath

namespace GestionStages
{
    internal class BoutonRond : Button                                           // bouton aux coins arrondis, qui change de couleur au survol
    {
        public int Rayon = 8;                                                    // taille des coins
        protected bool survol = false;                                           // vrai quand la souris est dessus

        public BoutonRond()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);                 // dessin sans clignotement
            FlatStyle = FlatStyle.Flat;                                          // pas de relief
            FlatAppearance.BorderSize = 0;                                       // pas de cadre
            Cursor = Cursors.Hand;                                               // la main au survol
            Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { survol = true; Invalidate(); base.OnMouseEnter(e); }     // couleur du survol
        protected override void OnMouseLeave(EventArgs e) { survol = false; Invalidate(); base.OnMouseLeave(e); }    // couleur normale

        protected override void OnPaint(PaintEventArgs pevent)
        {
            if (Width < 4 || Height < 4) { base.OnPaint(pevent); return; }       // pas encore à sa taille : dessin normal
            Graphics g = pevent.Graphics;
            g.Clear(Parent == null ? BackColor : Parent.BackColor);              // les coins montrent le fond derrière
            g.SmoothingMode = SmoothingMode.AntiAlias;                           // bords lisses

            Color cible = BackColor.GetBrightness() > 0.8F                       // couleur du survol :
                ? Theme.Melanger(BackColor, Color.Black, 0.10F)                  // un bouton clair devient un peu plus foncé
                : Theme.Melanger(BackColor, Color.White, 0.18F);                 // un bouton foncé devient un peu plus clair
            Color fond = survol ? cible : BackColor;                             // couleur du survol ou normale
            if (!Enabled) fond = Theme.Desactive;                                // gris s'il est désactivé
            Color encre = Enabled ? ForeColor : Theme.TexteDesactive;

            using (GraphicsPath chemin = Arrondi.Chemin(new Rectangle(0, 0, Width - 1, Height - 1), LogicalToDeviceUnits(Rayon)))
            using (SolidBrush pinceau = new SolidBrush(fond))
            {
                g.FillPath(pinceau, chemin);                                     // fond du bouton
                if (Focused && ShowFocusCues)                                    // on navigue au clavier : on montre où on est
                {
                    using (Pen stylo = new Pen(Theme.Accent, 2))
                        g.DrawPath(stylo, chemin);
                }
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, encre,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);   // texte au centre
        }
    }

    internal class BoutonMenu : BoutonRond                                       // une ligne de la barre de gauche : icône + texte
    {
        bool actif = false;                                                      // vrai = c'est la page ouverte

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Icone { get; set; } = "";                                  // un caractère de la police d'icônes de Windows (Segoe MDL2 Assets)

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Actif                                                        // frmMenu met true pour la page ouverte
        {
            get { return actif; }
            set { if (actif != value) { actif = value; Invalidate(); } }         // on redessine seulement si ça change
        }

        public BoutonMenu()
        {
            BackColor = Theme.Barre;                                            // même couleur que la barre
            ForeColor = Theme.BarreTexte;
            Font = new Font("Segoe UI", 10F);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            if (Width < 4 || Height < 4) { base.OnPaint(pevent); return; }       // pas encore à sa taille : dessin normal
            Graphics g = pevent.Graphics;
            g.Clear(Parent == null ? BackColor : Parent.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;                           // bords lisses

            Color fond = Theme.Barre;                                           // couleur normale
            if (actif) fond = Theme.BarreActive;                                 // page ouverte
            else if (Enabled && survol) fond = Theme.Melanger(Theme.Barre, Theme.BarreActive, 0.6F);   // survol
            Color encre = Theme.BarreTexte;                         // texte gris clair
            if (actif) encre = Theme.BarreTexteActif;                                      // page ouverte : blanc
            if (!Enabled) encre = Theme.BarreInactif;                  // étape pas encore ouverte : gris foncé

            using (GraphicsPath chemin = Arrondi.Chemin(new Rectangle(0, 0, Width - 1, Height - 1), LogicalToDeviceUnits(8)))
            using (SolidBrush pinceau = new SolidBrush(fond))
            {
                g.FillPath(pinceau, chemin);
                if (Focused && ShowFocusCues)                                    // navigation au clavier
                {
                    using (Pen stylo = new Pen(Theme.Accent))
                        g.DrawPath(stylo, chemin);
                }
            }

            int large = LogicalToDeviceUnits(44);                                // place de l'icône
            using (Font policeIcones = new Font("Segoe MDL2 Assets", 12F))
                TextRenderer.DrawText(g, Icone, policeIcones, new Rectangle(0, 0, large, Height), actif ? Theme.BarreIconeActive : encre,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(large, 0, Width - large - 6, Height), encre,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    internal class CaseACocher : CheckBox                                        // case à cocher moderne, sans le rectangle gris en pointillés
    {
        public CaseACocher()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            Cursor = Cursors.Hand;
        }

        public override Size GetPreferredSize(Size proposedSize)                 // la taille quand AutoSize = true
        {
            Size t = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            return new Size(t.Width + LogicalToDeviceUnits(28), Math.Max(t.Height, LogicalToDeviceUnits(18)) + LogicalToDeviceUnits(4));
        }

        protected override void OnPaintBackground(PaintEventArgs pevent) { }     // tout est dessiné dans OnPaint

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(Parent == null ? Theme.Carte : Parent.BackColor);
            int cote = LogicalToDeviceUnits(16);
            Arrondi.DessinerCoche(g, new Rectangle(1, (Height - cote) / 2, cote, cote), Checked, Enabled, Focused && ShowFocusCues);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(cote + LogicalToDeviceUnits(8), 0, Width - cote - LogicalToDeviceUnits(8), Height), ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
