namespace GestionStages
{
    internal static class Theme                                               // toutes les couleurs au même endroit : on change ici, ça change partout
    {
        public static readonly Color Barre            = Color.FromArgb(11, 10, 16);        // la barre de gauche
        public static readonly Color BarreActive      = Color.FromArgb(43, 34, 80);        // la page ouverte dans la barre
        public static readonly Color BarreTexte       = Color.FromArgb(212, 212, 216);     // le texte de la barre
        public static readonly Color BarreTexteActif  = Color.FromArgb(255, 255, 255);     // le texte de la page ouverte
        public static readonly Color BarreIconeActive = Color.FromArgb(109, 74, 232);      // l'icône de la page ouverte
        public static readonly Color BarreInactif     = Color.FromArgb(107, 107, 115);     // une étape pas encore ouverte
        public static readonly Color Titre            = Color.FromArgb(11, 11, 12);        // les titres et les grands nombres
        public static readonly Color Texte            = Color.FromArgb(39, 39, 42);        // le texte normal
        public static readonly Color TexteDoux        = Color.FromArgb(95, 95, 104);       // le texte secondaire
        public static readonly Color TexteDesactive   = Color.FromArgb(133, 133, 143);     // le texte d'un bouton désactivé
        public static readonly Color Fond             = Color.FromArgb(243, 242, 247);     // derrière les cartes
        public static readonly Color Carte            = Color.FromArgb(255, 255, 255);     // les cartes et les grilles
        public static readonly Color Saisie           = Color.FromArgb(255, 255, 255);     // un champ où on peut écrire
        public static readonly Color SaisieBloquee    = Color.FromArgb(243, 242, 247);     // un champ en lecture seule
        public static readonly Color Bordure          = Color.FromArgb(227, 225, 236);     // les traits des cartes et des grilles
        public static readonly Color BordureChamp     = Color.FromArgb(203, 200, 216);     // le trait autour des champs
        public static readonly Color Bouton           = Color.FromArgb(109, 74, 232);      // les boutons principaux et les cases cochées
        public static readonly Color BoutonTexte      = Color.FromArgb(255, 255, 255);     // le texte sur ces boutons
        public static readonly Color Neutre           = Color.FromArgb(233, 231, 241);        // les boutons secondaires
        public static readonly Color Desactive        = Color.FromArgb(228, 228, 231);     // le fond d'un bouton désactivé
        public static readonly Color Accent           = Color.FromArgb(109, 74, 232);      // la couleur qui attire l'œil (champ actif)
        public static readonly Color Selection        = Color.FromArgb(228, 220, 255);     // la ligne choisie dans une grille
        public static readonly Color SelectionTexte   = Color.FromArgb(11, 11, 12);        // le texte de la ligne choisie
        public static readonly Color Rouge            = Color.FromArgb(190, 30, 30);     // les erreurs
        public static readonly Color Vert             = Color.FromArgb(21, 128, 61);       // statut En cours
        public static readonly Color Bleu             = Color.FromArgb(29, 78, 216);       // statut Prévu

        public static Color Melanger(Color a, Color b, float part)            // mélange 2 couleurs : part = 0 -> a, part = 1 -> b
        {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * part),            // le rouge
                                  (int)(a.G + (b.G - a.G) * part),            // le vert
                                  (int)(a.B + (b.B - a.B) * part));           // le bleu
        }
    }
}
