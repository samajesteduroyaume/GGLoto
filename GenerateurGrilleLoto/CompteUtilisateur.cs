using GrilleEuroMillion.Interface;
using GrilleEuroMillion.Model;

namespace GrilleEuroMillion.Application.Services;

internal class UtilisateurService(IInteractionUtilisateur _ui, AuthentificationService authentificationService)
{
    private readonly IInteractionUtilisateur _ui = _ui;
    private readonly AuthentificationService _authentificationService = authentificationService;

    internal Utilisateur CreerNouvelUtilisateur()
    {
        string prenom = _ui.DemanderString("Veuillez saisir votre Prénom : ");
        string nom = _ui.DemanderString("Veuillez saisir votre Nom : ");
        string mail = _ui.DemanderMail("Veuillez saisir votre Mail : ");
        string motDePasse = _ui.DemanderString("Veuillez saisir votre mot De Passe : ");
        double montantCaisse = 200;
        return new(prenom, nom, mail, motDePasse, montantCaisse);
    }

    internal bool AuthentifierUtilisateur(Utilisateur utilisateur)
    {
        bool authentifie = _authentificationService.VerifierConnexion(utilisateur.Mail, utilisateur.MotDePasse);
        if (!authentifie)
        {
            _ui.AfficherStringLine("\r\nConnexion échouée. Merci de réessayer plus tard.");
            return false;
        }

        _ui.AfficherStringLine($"\r\nBonjour {utilisateur.Nom} {utilisateur.Prenom} ravi de vous compter parmi nos utilisateurs");
        return true;
    }

    internal void AffichageTicket(double nombreTicket)
    {
        Ticket ticket = new(_ui, nombreTicket);
        ticket.ImprimerTicket();
    }
}