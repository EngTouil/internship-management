using System.ComponentModel;     // pour DesignerSerializationVisibility

namespace GestionStages
{
    // Le contenu d'une page. Il garde une hauteur minimum : si l'écran est plus petit, on fait défiler au lieu de serrer les cartes.
    internal class PanneauDefilant : Panel
    {
        int hauteurMini = 0;

        [DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int HauteurMini                                                   // la hauteur dont la page a besoin (à 100 % de zoom)
        {
            get { return hauteurMini; }
            set { hauteurMini = value; Appliquer(); }
        }

        public PanneauDefilant() { DoubleBuffered = true; }                      // dessin sans clignotement

        private void Appliquer()                                                 // la hauteur suit le zoom de l'écran (100 %, 125 %, 150 %...)
        {
            AutoScroll = hauteurMini > 0;
            AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(hauteurMini));
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Appliquer(); }

        public static PanneauDefilant? Autour(Control c)                         // le panneau défilant qui contient ce contrôle
        {
            Control? p = c.Parent;
            while (p != null && p is not PanneauDefilant) p = p.Parent;          // on remonte de parent en parent
            return (PanneauDefilant?)p;
        }

        private void Aller(int y)                                                // fait défiler jusqu'à y (Windows corrige si y est trop petit ou trop grand)
        {
            AutoScrollPosition = new Point(0, y);
            PerformLayout();                                                     // les cartes sont replacées (Windows ne les déplace pas si la page est cachée)
            Update();                                                            // on dessine tout de suite : le défilement reste net
        }

        public void EnHaut() { Aller(0); }                                       // revient en haut de la page

        public void Defiler(int molette) { Aller(-AutoScrollPosition.Y - molette); }   // un cran de molette

        public void Montrer(Control c)                                           // défile juste assez pour voir ce contrôle en entier
        {
            Rectangle r = RectangleToClient(c.Parent!.RectangleToScreen(c.Bounds));   // sa place dans la page
            Invalidate(true);                                                    // la page change : tout sera redessiné
            int marge = LogicalToDeviceUnits(12), actuel = -AutoScrollPosition.Y;
            if (r.Bottom + marge > ClientSize.Height) Aller(actuel + Math.Min(r.Bottom + marge - ClientSize.Height, r.Top - marge));   // il dépasse en bas
            else if (r.Top < marge) Aller(actuel + r.Top - marge);               // il dépasse en haut
        }

        protected override Point ScrollToControl(Control activeControl)          // appelé par Windows Forms quand un champ devient actif
        {
            Rectangle r = RectangleToClient(activeControl.Parent!.RectangleToScreen(activeControl.Bounds));
            int visible = Math.Min(r.Bottom, ClientSize.Height) - Math.Max(r.Top, 0);   // la partie qu'on voit déjà
            if (visible >= Math.Min(r.Height, LogicalToDeviceUnits(80)))         // on le voit assez : la page ne saute pas quand on clique
                return AutoScrollPosition;
            return base.ScrollToControl(activeControl);                          // sinon on défile jusqu'à lui (touche Tab)
        }
    }
}
