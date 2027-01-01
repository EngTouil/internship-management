using System.ComponentModel;        // pour ListChangedType

namespace GestionStages
{
    internal class Grille : DataGridView                                         // notre grille : même style partout, sans clignotement
    {
        readonly Font police = new Font("Segoe UI", 9.75F, FontStyle.Bold);      // le statut est en gras
        bool choisie = false;                                                    // vrai quand l'utilisateur a choisi une ligne

        // La page écoute cet évènement au lieu de CellClick : il marche avec la SOURIS et avec le CLAVIER.
        // Avec CellClick seul, les flèches haut / bas changeaient la ligne surlignée mais pas le formulaire :
        // on pouvait donc supprimer une autre ligne que celle qu'on voyait en couleur.
        public event DataGridViewCellEventHandler? LigneChoisie;

        [DefaultValue(null), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Control? MontrerAuClic { get; set; }                              // la carte à montrer après un clic sur une ligne (si elle est hors de l'écran)

        [DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string TexteVide { get; set; } = "";                              // le texte affiché quand la grille n'est pas encore remplie

        public Grille()
        {
            DoubleBuffered = true;                                               // défilement fluide
            AllowUserToAddRows = false;                                          // pas de ligne vide en bas
            AllowUserToDeleteRows = false;                                       // pas de suppression avec la touche Suppr
            AllowUserToResizeRows = false;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;          // les colonnes prennent toute la largeur
            BackgroundColor = Theme.Carte;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;      // seulement des traits horizontaux
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeight = LogicalToDeviceUnits(38);                      // les hauteurs suivent le zoom de l'écran (100 %, 125 %, 150 %...)
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            Dock = DockStyle.Fill;
            EnableHeadersVisualStyles = false;                                   // on choisit nos couleurs pour les titres
            GridColor = Theme.Bordure;
            MultiSelect = false;                                                 // une seule ligne à la fois
            ReadOnly = true;                                                     // on ne tape pas dans la grille
            RowHeadersVisible = false;
            RowTemplate.Height = LogicalToDeviceUnits(36);
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;             // on choisit toute la ligne
            StandardTab = true;                                                  // Tab sort de la grille (au lieu de changer de cellule)

            ColumnHeadersDefaultCellStyle.BackColor = Theme.Fond;                // titres des colonnes
            ColumnHeadersDefaultCellStyle.ForeColor = Theme.TexteDoux;
            ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ColumnHeadersDefaultCellStyle.Padding = new Padding(LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(4), 0);
            ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Fond;
            ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TexteDoux;

            DefaultCellStyle.BackColor = Theme.Carte;                            // les lignes
            DefaultCellStyle.ForeColor = Theme.Texte;
            DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            DefaultCellStyle.Padding = new Padding(LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(4), 0);
            DefaultCellStyle.SelectionBackColor = Theme.Selection;
            DefaultCellStyle.SelectionForeColor = Theme.SelectionTexte;
        }

        protected override void OnCellClick(DataGridViewCellEventArgs e)         // clic de la souris sur une cellule
        {
            base.OnCellClick(e);
            if (e.RowIndex < 0) return;                                          // -1 = clic sur les titres : on ne fait rien
            Choisir(e.RowIndex);
            if (MontrerAuClic != null) PanneauDefilant.Autour(this)?.Montrer(MontrerAuClic);   // on défile jusqu'à la carte qui vient de se remplir
        }

        protected override void OnMouseWheel(MouseEventArgs e)                   // la molette de la souris
        {
            int premiere = FirstDisplayedScrollingRowIndex;                      // la première ligne visible
            bool encore = e.Delta > 0 ? premiere > 0 : premiere >= 0 && premiere + DisplayedRowCount(false) < RowCount;   // reste-t-il des lignes de ce côté ?
            PanneauDefilant? contenu = PanneauDefilant.Autour(this);
            if (encore || contenu == null) { base.OnMouseWheel(e); return; }     // oui : la grille défile
            contenu.Defiler(e.Delta);                                            // non : c'est la page qui défile
            if (e is HandledMouseEventArgs h) h.Handled = true;                  // Windows ne doit pas le faire une 2e fois
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (TexteVide != "" && ColumnCount == 0)                             // grille pas encore remplie : on explique quoi faire
                TextRenderer.DrawText(e.Graphics, TexteVide, DefaultCellStyle.Font, ClientRectangle, Theme.TexteDoux, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void OnKeyUp(KeyEventArgs e)                          // une touche vient d'être relâchée
        {
            base.OnKeyUp(e);
            bool deplacement = e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown
                            || e.KeyCode == Keys.Home || e.KeyCode == Keys.End || e.KeyCode == Keys.Enter;   // les touches qui changent de ligne
            if (deplacement && CurrentRow != null && CurrentRow.Selected)
                Choisir(CurrentRow.Index);                                       // le formulaire suit la ligne surlignée
        }

        private void Choisir(int index)                                          // prévient la page qu'une ligne est choisie
        {
            choisie = true;
            LigneChoisie?.Invoke(this, new DataGridViewCellEventArgs(0, index));
        }

        protected override void OnDataBindingComplete(DataGridViewBindingCompleteEventArgs e)   // la grille vient d'être remplie ou triée
        {
            choisie = false;
            foreach (DataGridViewColumn c in Columns) c.FillWeight = Poids(c.Name);   // les textes longs ont plus de place
            ClearSelection();                                                    // Windows surligne la 1re ligne tout seul : on l'enlève
            base.OnDataBindingComplete(e);                                       // puis la page peut surligner la sienne
        }

        protected override void OnSorted(EventArgs e)                            // on a cliqué sur un titre de colonne pour trier
        {
            base.OnSorted(e);
            OnDataBindingComplete(new DataGridViewBindingCompleteEventArgs(ListChangedType.Reset));   // la page retrouve et surligne sa ligne
        }

        protected override void OnVisibleChanged(EventArgs e)                    // la grille apparaît
        {
            base.OnVisibleChanged(e);
            if (Visible && IsHandleCreated)
                BeginInvoke(() => { if (!choisie) ClearSelection(); });          // rien de surligné au départ
        }

        protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs e)   // le statut est écrit en couleur (texte seulement, sans fond)
        {
            base.OnCellFormatting(e);
            if (e.ColumnIndex < 0 || e.CellStyle == null) return;
            string colonne = Columns[e.ColumnIndex].Name;
            if (colonne != "statut" && colonne != "typeStage") return;           // seulement les colonnes statut et type
            string? valeur = Convert.ToString(e.Value);                          // la valeur de la base (en français)
            e.Value = Outils.Anglais(valeur);                                    // le texte affiché (en anglais)
            e.FormattingApplied = true;
            if (colonne != "statut") return;                                     // la couleur : seulement pour le statut
            Color couleur = Couleur(valeur);
            e.CellStyle.ForeColor = couleur;
            e.CellStyle.SelectionForeColor = couleur;                            // même couleur quand la ligne est choisie
            e.CellStyle.Font = police;
        }

        public static Color Couleur(string? statut)                              // la couleur de chaque statut
        {
            if (statut == "En cours") return Theme.Vert;        // vert
            if (statut == "Prévu") return Theme.Bleu;           // bleu
            return Theme.TexteDoux;                                              // Terminé : gris
        }

        protected override bool ShowFocusCues { get { return false; } }          // pas de rectangle en pointillés sur la cellule cliquée

        private static float Poids(string colonne)                               // la largeur de chaque colonne selon son contenu
        {
            if (colonne == "sujet" || colonne == "stage" || colonne == "etudiants" || colonne == "email" || colonne == "stageActuel" || colonne == "adresse" || colonne == "titre") return 150;   // textes longs
            if (colonne == "dureeMois" || colonne == "nbPlaces" || colonne == "nbOffres" || colonne == "niveau" || colonne == "filiere" || colonne == "moyenne") return 75;                    // petits textes
            return 100;                                                          // les autres
        }
    }
}
