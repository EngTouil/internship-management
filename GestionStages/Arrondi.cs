using System.Drawing.Drawing2D;     // pour GraphicsPath

namespace GestionStages
{
    internal static class Arrondi                                                // les dessins arrondis partagés par tous nos contrôles
    {
        public static GraphicsPath Chemin(Rectangle r, int rayon)                // rectangle aux coins arrondis
        {
            GraphicsPath p = new GraphicsPath();
            int d = Math.Min(rayon * 2, Math.Min(r.Width, r.Height));            // diamètre d'un coin
            if (d < 2)                                                           // contrôle trop petit (pendant l'ouverture)
            {
                p.AddRectangle(new Rectangle(r.X, r.Y, Math.Max(r.Width, 1), Math.Max(r.Height, 1)));   // simple rectangle, pas d'erreur
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);                                   // coin haut gauche
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);                           // coin haut droit
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);                    // coin bas droit
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);                           // coin bas gauche
            p.CloseFigure();                                                     // on ferme la forme
            return p;
        }

        public static void DessinerCadre(Control c, Graphics g, Color fond, bool actif)   // le cadre arrondi d'un champ (texte, liste, date)
        {
            g.Clear(c.Parent == null ? Theme.Carte : c.Parent.BackColor);        // les coins prennent la couleur de derrière
            g.SmoothingMode = SmoothingMode.AntiAlias;                           // bords lisses
            Color bord = actif ? Theme.Accent : Theme.BordureChamp;              // violet quand on est dans le champ
            using (GraphicsPath chemin = Chemin(new Rectangle(1, 1, c.Width - 3, c.Height - 3), c.LogicalToDeviceUnits(7)))
            using (SolidBrush pinceau = new SolidBrush(fond))
            using (Pen stylo = new Pen(bord, actif ? 2 : 1))
            {
                g.FillPath(pinceau, chemin);                                     // l'intérieur
                g.DrawPath(stylo, chemin);                                       // le trait
            }
        }

        public static void DessinerCoche(Graphics g, Rectangle r, bool cochee, bool active, bool actif)   // une case à cocher moderne
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;                           // bords lisses
            Color fond = Theme.Saisie;                                            // pas cochée : blanche
            if (cochee) fond = active ? Theme.Bouton : Theme.TexteDesactive;       // cochée : violette (grise si on ne peut pas changer)
            Color bord = cochee ? fond : Theme.TexteDesactive;          // trait gris si elle est vide
            if (actif) bord = Theme.Accent;                                      // trait violet si on est dessus au clavier
            using (GraphicsPath chemin = Chemin(r, Math.Max(2, r.Width / 5)))
            using (SolidBrush pinceau = new SolidBrush(fond))
            using (Pen stylo = new Pen(bord, Math.Max(1F, r.Width / 14F)))
            {
                g.FillPath(pinceau, chemin);
                g.DrawPath(stylo, chemin);
            }
            if (!cochee) return;
            using (Pen stylo = new Pen(Theme.BoutonTexte, Math.Max(1.5F, r.Width / 8F)))   // le petit « v » blanc
                g.DrawLines(stylo, new PointF[] {
                    new PointF(r.X + r.Width * 0.24F, r.Y + r.Height * 0.52F),
                    new PointF(r.X + r.Width * 0.43F, r.Y + r.Height * 0.70F),
                    new PointF(r.X + r.Width * 0.77F, r.Y + r.Height * 0.32F) });
        }
    }
}
