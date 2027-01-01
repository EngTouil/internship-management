using System.Media;     // pour SystemSounds

namespace GestionStages
{
    // Notre fenêtre de message. Elle s'utilise comme MessageBox, mais avec les couleurs de l'application.
    internal class FenetreMessage : Form
    {
        private FenetreMessage(string message, string titre, MessageBoxButtons boutons, MessageBoxIcon icone)
        {
            int marge = LogicalToDeviceUnits(24), rond = LogicalToDeviceUnits(36);
            Text = titre;
            BackColor = Theme.Carte;
            ForeColor = Theme.Texte;
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.None;                                  // les tailles sont déjà calculées pour le zoom de l'écran
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = false;

            Label signe = new Label();                                           // le signe à gauche : i, !, x ou ?
            signe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            signe.TextAlign = ContentAlignment.MiddleCenter;
            signe.SetBounds(marge, marge, rond, rond);
            signe.Text = icone == MessageBoxIcon.Error ? "×" : icone == MessageBoxIcon.Warning ? "!" : icone == MessageBoxIcon.Question ? "?" : "i";
            signe.ForeColor = icone == MessageBoxIcon.Error ? Theme.Rouge : Theme.Titre;
            Controls.Add(signe);

            Label texte = new Label();                                           // le message
            texte.UseMnemonic = false;                                           // un « & » reste un « & »
            texte.Text = message;
            Size place = TextRenderer.MeasureText(message, Font, new Size(LogicalToDeviceUnits(400), 0), TextFormatFlags.WordBreak);
            texte.SetBounds(signe.Right + marge / 2, marge, Math.Max(place.Width + 4, LogicalToDeviceUnits(240)), Math.Max(place.Height + 4, rond));
            if (place.Height < rond) texte.TextAlign = ContentAlignment.MiddleLeft;   // une seule ligne : au milieu du signe
            Controls.Add(texte);

            int largeur = texte.Right + marge, haut = texte.Bottom + marge;
            if (boutons == MessageBoxButtons.YesNo)                              // une question : Oui et Non
            {
                Button non = Bouton("No", DialogResult.No, false, largeur - marge, haut);
                Button oui = Bouton("Yes", DialogResult.Yes, true, non.Left - LogicalToDeviceUnits(10), haut);
                oui.TabIndex = 0;                                                // Oui est choisi au départ, comme avec MessageBox
                non.TabIndex = 1;
                AcceptButton = oui;                                              // Entrée = Oui
                CancelButton = non;                                              // Échap ou la croix = Non
            }
            else                                                                 // un message : OK
            {
                Button ok = Bouton("OK", DialogResult.OK, true, largeur - marge, haut);
                AcceptButton = ok;
                CancelButton = ok;
            }
            ClientSize = new Size(largeur, haut + LogicalToDeviceUnits(36) + marge * 2 / 3);
        }

        private Button Bouton(string texte, DialogResult reponse, bool principal, int droite, int haut)   // ajoute un bouton, aligné à droite
        {
            BoutonRond b = new BoutonRond();
            int large = LogicalToDeviceUnits(100);
            b.Text = texte;
            b.DialogResult = reponse;                                            // le clic ferme la fenêtre avec cette réponse
            b.BackColor = principal ? Theme.Bouton : Theme.Neutre;
            b.ForeColor = principal ? Theme.BoutonTexte : Theme.Titre;
            b.SetBounds(droite - large, haut, large, LogicalToDeviceUnits(36));
            Controls.Add(b);
            return b;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Sombre.BarreTitre(this);
            Apparition.Cacher(this);                                             // invisible pendant son premier dessin
        }

        protected override void OnShown(EventArgs e)
        {
            Apparition.Montrer(this);                                            // elle apparaît d'un seul coup
            base.OnShown(e);
        }

        public static DialogResult Montrer(string message, string titre, MessageBoxButtons boutons, MessageBoxIcon icone)   // montre le message et attend la réponse
        {
            Form? devant = ActiveForm;                                           // la fenêtre ouverte en ce moment
            using (FenetreMessage f = new FenetreMessage(message, titre, boutons, icone))
            {
                f.StartPosition = devant == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
                if (icone == MessageBoxIcon.Error) SystemSounds.Hand.Play();     // les mêmes sons que MessageBox
                else if (icone == MessageBoxIcon.Warning) SystemSounds.Exclamation.Play();
                else SystemSounds.Asterisk.Play();
                return f.ShowDialog(devant);
            }
        }
    }
}
