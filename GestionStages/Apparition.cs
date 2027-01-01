using System.Runtime.InteropServices;     // pour DllImport (appeler une fonction de Windows)

namespace GestionStages
{
    // À l'ouverture d'une fenêtre, on la cache pendant que Windows dessine ses contrôles, puis on la montre finie.
    internal static class Apparition
    {
        const int DWMWA_CLOAK = 13;                                              // l'option Windows « fenêtre présente mais invisible »

        [DllImport("dwmapi.dll")]                                                // dwmapi = la partie de Windows qui affiche les fenêtres
        static extern int DwmSetWindowAttribute(IntPtr fenetre, int option, ref int valeur, int taille);

        static Form? cachee;                                                     // la fenêtre cachée en ce moment (null = aucune)

        public static void Cacher(Form f)                                        // appelé quand la fenêtre est créée
        {
            cachee = f;
            int oui = 1;
            DwmSetWindowAttribute(f.Handle, DWMWA_CLOAK, ref oui, sizeof(int));
        }

        public static void Montrer(Form f)                                       // appelé quand la fenêtre est ouverte
        {
            Application.DoEvents();                                              // on laisse Windows finir de dessiner tous ses contrôles
            ToutMontrer();                                                       // elle apparaît complète
        }

        public static void ToutMontrer()                                         // appelé aussi avant chaque message : un message d'une fenêtre cachée serait invisible
        {
            if (cachee == null || !cachee.IsHandleCreated) return;               // rien n'est caché
            int non = 0;
            DwmSetWindowAttribute(cachee.Handle, DWMWA_CLOAK, ref non, sizeof(int));
            cachee = null;
        }
    }
}
