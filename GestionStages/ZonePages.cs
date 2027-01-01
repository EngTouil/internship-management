using System.Runtime.InteropServices;     // pour DllImport (appeler une fonction de Windows)

namespace GestionStages
{
    internal interface IPage                                                     // ce que chaque page sait faire
    {
        void Recharger();                                                        // relire ses données et vider ses champs
    }

    // La zone à droite de la barre : une seule page visible à la fois.
    // Une page contient environ 40 contrôles, et Windows les dessine l'un après l'autre : c'est ce qu'on voyait clignoter.
    // Solution : on prépare la page sans l'afficher, on en prend une PHOTO, on affiche la photo d'un seul coup,
    // puis on enlève la photo : la vraie page est dessous, identique, donc on ne voit rien bouger.
    internal class ZonePages : Panel
    {
        const int WM_SETREDRAW = 0x000B;                                         // le message Windows « dessine / ne dessine plus »
        const uint A_REDESSINER = 0x0001 | 0x0080;                               // « cette zone et tout ce qu'elle contient sont à redessiner »
        const uint MAINTENANT = 0x0100 | 0x0080;                                 // « dessine tout de suite ce qui est en attente »

        [DllImport("user32.dll")]                                                // fonction de Windows qui redessine une zone tout de suite
        static extern bool RedrawWindow(IntPtr fenetre, IntPtr rectangle, IntPtr region, uint options);

        readonly Photo photo = new Photo();                                      // la photo de la nouvelle page
        Form? page;                                                              // la page affichée

        public ZonePages()
        {
            photo.Visible = false;                                               // cachée, sauf pendant un changement de page
            Controls.Add(photo);
        }

        public void Preparer(Form nouvelle)                                      // construit une page à l'avance, sans la montrer
        {
            if (nouvelle.Parent != null) return;                                 // déjà prête
            Dessin(false);
            try
            {
                Installer(nouvelle);                                             // le travail long (créer les contrôles, lire les données) est fait ici
                nouvelle.Hide();                                                 // elle attend, cachée
            }
            finally
            {
                Dessin(true);
            }
        }

        public void Montrer(Form nouvelle)                                       // remplace la page affichée par une autre
        {
            Dessin(false);                                                       // l'ancienne page reste à l'écran pendant la préparation
            try
            {
                if (nouvelle.Parent == null)
                    Installer(nouvelle);                                         // première ouverture de cette page
                else
                {
                    ((IPage)nouvelle).Recharger();                               // la page existe déjà : on relit seulement ses données
                    nouvelle.Show();
                }
                foreach (Control c in nouvelle.Controls)                         // une page s'ouvre toujours en haut
                    if (c is PanneauDefilant contenu) contenu.EnHaut();
                if (page != null && page != nouvelle) page.Hide();               // l'ancienne page est cachée
                page = nouvelle;
                ClicAilleurs.Sortir(nouvelle);                                   // aucun champ n'est actif au départ
            }
            finally
            {
                Dessin(true);
            }

            if (Width > 0 && Height > 0)
            {
                Bitmap image = new Bitmap(Width, Height);
                nouvelle.DrawToBitmap(image, new Rectangle(0, 0, Width, Height));   // on photographie la page
                photo.Image = image;
                photo.Bounds = ClientRectangle;                              // la photo couvre toute la zone
                photo.Visible = true;
                photo.BringToFront();                                        // elle passe devant
            }

            RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, A_REDESSINER);
            IntPtr fenetre = TopLevelControl == null ? Handle : TopLevelControl.Handle;   // toute la fenêtre (la page, le titre et la barre changent ensemble)
            RedrawWindow(fenetre, IntPtr.Zero, IntPtr.Zero, MAINTENANT);         // 1) la photo s'affiche d'un seul coup
            photo.Visible = false;                                               // 2) on enlève la photo...
            RedrawWindow(fenetre, IntPtr.Zero, IntPtr.Zero, MAINTENANT);         // ... et la vraie page se dessine au même endroit
            photo.Image?.Dispose();                                              // on libère la mémoire de l'image
            photo.Image = null;
        }

        private void Installer(Form nouvelle)                                    // met une page dans la zone
        {
            nouvelle.TopLevel = false;                                           // ce n'est plus une fenêtre séparée...
            nouvelle.FormBorderStyle = FormBorderStyle.None;                     // ... elle n'a pas de cadre
            nouvelle.Dock = DockStyle.Fill;                                      // elle prend toute la zone
            Controls.Add(nouvelle);                                              // et elle vit dans ce panneau
            nouvelle.Show();                                                     // son évènement Load charge les données
        }

        private void Dessin(bool actif)                                          // arrête ou reprend le dessin de cette zone
        {
            if (!IsHandleCreated) return;
            Message m = Message.Create(Handle, WM_SETREDRAW, (IntPtr)(actif ? 1 : 0), IntPtr.Zero);
            DefWndProc(ref m);                                                   // on envoie le message à Windows
        }

        private class Photo : Control                                            // affiche une image, sans clignotement
        {
            public Bitmap? Image;                                                // l'image à montrer

            public Photo()
            {
                DoubleBuffered = true;                                           // dessin en mémoire puis affichage d'un coup
            }

            protected override void OnPaintBackground(PaintEventArgs e) { }      // pas de fond : l'image couvre tout

            protected override void OnPaint(PaintEventArgs e)
            {
                if (Image != null) e.Graphics.DrawImageUnscaled(Image, 0, 0);
            }
        }
    }
}
