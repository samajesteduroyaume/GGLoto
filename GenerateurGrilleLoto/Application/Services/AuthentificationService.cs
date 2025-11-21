using GrilleEuroMillion.Interface;

namespace GrilleEuroMillion.Application.Services;

internal class AuthentificationService(IInteractionUtilisateur ui)
{
    private readonly IInteractionUtilisateur _ui = ui;

    internal bool VerifierConnexion(string utilisateurMail, string utilisateurMotDePasse)
    {
        int tentativesMax = 3;

        for (int tentative = 1; tentative <= tentativesMax; tentative++)
        {
            string saisieidentifiant = _ui.DemanderMail("\r\nVeuillez saisir votre Identifiant de connexion : ");
            string saisieMotDePasse = _ui.DemanderString("Veuillez saisir votre Mot de passe : ");

            if (saisieidentifiant == utilisateurMail && saisieMotDePasse == utilisateurMotDePasse)
                return true;

            int restantes = tentativesMax - tentative;
            if (restantes > 0)
                _ui.AfficherStringLine($"Identifiants incorrects. Il vous reste {restantes} tentative(s).");
        }

        _ui.AfficherStringLine("Compte temporairement bloqué après plusieurs échecs.");
        return false;
    }
}
