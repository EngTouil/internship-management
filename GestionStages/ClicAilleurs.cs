namespace GestionStages
{
    // Quand on clique dans un endroit vide (fond, carte, texte...), on sort du champ : son cadre violet disparaît.
    // Sans cela, Windows Forms garde le curseur dans le dernier champ.
    internal class ClicAilleurs : IMessageFilter
    {
        const int WM_LBUTTONDOWN = 0x0201;                                       // le message Windows « bouton gauche de la souris »

        public bool PreFilterMessage(ref Message m)                              // appelé pour chaque message reçu par l'application
        {
            if (m.Msg != WM_LBUTTONDOWN) return false;                           // seul le clic gauche nous intéresse
            Control? c = Control.FromHandle(m.HWnd);                             // le contrôle cliqué
            if (c is Label || c is Panel || c is Form || c is PictureBox)        // un endroit où on ne peut rien saisir
                Sortir(c);
            return false;                                                        // false = le clic continue normalement
        }

        public static void Sortir(Control c)                                     // plus aucun champ actif
        {
            Form? page = c.FindForm();                                           // la page
            if (page != null) page.ActiveControl = null;
            if (page != null && page.TopLevelControl is Form fenetre && fenetre != page)
                fenetre.ActiveControl = null;                                    // et la fenêtre qui la contient
        }
    }
}
