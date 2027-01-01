using System.Globalization;     // pour CultureInfo

namespace GestionStages
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            CultureInfo anglais = CultureInfo.GetCultureInfo("en-GB");        // l'application est en anglais : dates et nombres aussi (Thursday 24 December, 14.67)
            CultureInfo.CurrentCulture = anglais;
            CultureInfo.CurrentUICulture = anglais;

            Application.AddMessageFilter(new ClicAilleurs());                 // cliquer dans le vide fait sortir du champ (voir ClicAilleurs.cs)
            Application.Run(new frmLogin());   // on commence par la connexion ; si elle réussit, frmLogin ouvre frmMenu
        }
    }
}
