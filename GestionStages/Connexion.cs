namespace GestionStages
{
    internal static class Connexion   // notre classe : static = on l'utilise sans faire new
    {
        public static string cs =     // la chaîne de connexion, utilisée partout avec Connexion.cs
            @"Server=localhost;Database=gestion_stages;Trusted_Connection=True;TrustServerCertificate=True;";   // serveur local, base gestion_stages, compte Windows
    }
}
