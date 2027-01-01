using System.Runtime.InteropServices;     // pour DllImport (appeler une fonction de Windows)

namespace GestionStages
{
    // La barre de titre et la barre de défilement du menu sont dessinées par Windows, en blanc : on les demande en noir, comme le menu.
    internal static class Sombre
    {
        [DllImport("dwmapi.dll")]                                                // dwmapi = la partie de Windows qui affiche les fenêtres
        static extern int DwmSetWindowAttribute(IntPtr fenetre, int option, ref int valeur, int taille);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]                    // uxtheme = les thèmes de Windows
        static extern int SetWindowTheme(IntPtr fenetre, string theme, string? partie);

        public static void BarreTitre(Form f)                                    // la barre de titre d'une fenêtre
        {
            int oui = 1;
            DwmSetWindowAttribute(f.Handle, 20, ref oui, sizeof(int));           // 20 = barre de titre sombre (Windows 10 et 11)
            int noir = ColorTranslator.ToWin32(Theme.Barre);
            DwmSetWindowAttribute(f.Handle, 35, ref noir, sizeof(int));          // 35 = sa couleur exacte (Windows 11 ; ignoré avant)
        }

        public static void Defilement(Control zone)                              // les barres de défilement d'une zone et de tout ce qu'elle contient
        {
            if (zone is ScrollBar || zone is ListBox || zone is ScrollableControl)   // seulement ce qui peut défiler
            {
                if (zone.IsHandleCreated) Noircir(zone);
                zone.HandleCreated += (sender, e) => Noircir(zone);              // aussi si Windows recrée le contrôle plus tard
            }
            foreach (Control c in zone.Controls) Defilement(c);                  // puis les contrôles à l'intérieur
        }

        private static void Noircir(Control c) { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); }   // le thème sombre de Windows
    }
}
