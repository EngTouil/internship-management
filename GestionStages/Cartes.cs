using System.ComponentModel;        // pour DesignerSerializationVisibility
using System.Drawing.Drawing2D;     // pour GraphicsPath

namespace GestionStages
{
    internal class Carte : Panel                                                 // panneau blanc aux coins arrondis
    {
        public int Rayon = 14;                                                   // taille des coins

        public Carte()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);   // dessin sans clignotement
            BackColor = Theme.Carte;                                             // fond blanc
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width < 4 || Height < 4) { base.OnPaintBackground(e); return; }   // pas encore à sa taille : dessin normal
            Graphics g = e.Graphics;
            Image? decor = Parent?.BackgroundImage;                              // la fenêtre de connexion a une image de fond
            if (decor != null)
                g.DrawImage(decor, ClientRectangle, new Rectangle(Location, Size), GraphicsUnit.Pixel);   // on recopie seulement le morceau derrière la carte
            else
                g.Clear(Parent == null ? BackColor : Parent.BackColor);          // fond uni
            g.SmoothingMode = SmoothingMode.AntiAlias;                           // bords lisses
            using (GraphicsPath chemin = Arrondi.Chemin(new Rectangle(0, 0, Width - 1, Height - 1), LogicalToDeviceUnits(Rayon)))
            using (SolidBrush pinceau = new SolidBrush(BackColor))
            using (Pen stylo = new Pen(Theme.Bordure))
            {
                g.FillPath(pinceau, chemin);                                     // fond de la carte
                g.DrawPath(stylo, chemin);                                       // contour de la carte
            }
        }
    }

    internal class CarteChiffre : Carte                                          // carte avec un grand nombre et son titre
    {
        string nombre = "-";                                                     // le texte affiché en grand ("-" = pas de valeur)

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Titre { get; set; } = "Title";                             // le texte sous le nombre

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color Accent { get; set; } = Theme.Bouton;                          // la couleur du petit trait

        public void Afficher(decimal valeur, string format = "0")                // affiche un nombre ("0" = entier, "0.00" = 2 chiffres après la virgule)
        {
            nombre = valeur.ToString(format);
            Invalidate();                                                        // on redessine la carte
        }

        public void AfficherVide()                                               // affiche un tiret (pas de valeur)
        {
            nombre = "-";
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int marge = LogicalToDeviceUnits(22);                                // la marge suit le zoom de l'écran

            using (Font grand = new Font("Segoe UI", 26F, FontStyle.Bold))
            using (Font petit = new Font("Segoe UI", 10F))
            using (SolidBrush trait = new SolidBrush(Accent))
            {
                int hNombre = TextRenderer.MeasureText("0", grand).Height;       // hauteur du nombre
                int hTitre = TextRenderer.MeasureText("0", petit).Height;        // hauteur du titre
                int haut = (Height - hNombre - hTitre) / 2;                      // le tout est centré en hauteur
                e.Graphics.FillRectangle(trait, marge, haut + 6, LogicalToDeviceUnits(4), hNombre + hTitre - 10);   // petit trait de couleur
                int gauche = marge + LogicalToDeviceUnits(14);
                Rectangle zoneNombre = new Rectangle(gauche, haut, Width - gauche - 8, hNombre);
                Rectangle zoneTitre = new Rectangle(gauche + 3, haut + hNombre, Width - gauche - 8, hTitre);
                TextRenderer.DrawText(e.Graphics, nombre, grand, zoneNombre, Theme.Titre, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, Titre, petit, zoneTitre, Theme.TexteDoux, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        }
    }
}
