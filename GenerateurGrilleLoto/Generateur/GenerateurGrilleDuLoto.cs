using GrilleEuroMillion.Interface;
using GrilleEuroMillion.Model;
using GrilleEuroMillion.Reglement;

namespace GrilleEuroMillion.Generateur;

internal class GenerateurGrilleDuLoto(IInteractionUtilisateur _ui)
{
    private readonly IInteractionUtilisateur _ui = _ui;
    private readonly CompteUtilisateur _compteUtilisateur = new(_ui); // Collection des Utilisateurs
    private readonly List<Utilisateur> _utilisateurs = []; // Collection des Utilisateurs
    private readonly Commande _commande = new(_ui);

    internal void Lancer()
    {
        bool continuer = true;

        while (continuer)
        {
            _ui.AfficherStringLine("\r\n=== Menu principal ===");
            _ui.AfficherStringLine("1 - Créer un utilisateur");
            _ui.AfficherStringLine("2 - Continuer sans connexion");
            _ui.AfficherStringLine("3 - Quitter");

            string choix = ObtenirChoixPrincipal();

            if (choix == "3")
            {
                _ui.AfficherStringLine("A bientôt !");
                break;
            }

            double montantCaisse = 100;
            Utilisateur? utilisateurActif = null;

            if (choix == "1")
            {
                Utilisateur nouvelUtilisateur = _compteUtilisateur.CreerNouvelUtilisateur();//Nouvelle objet pour nouveau utilisateur

                if (!_compteUtilisateur.AuthentifierUtilisateur(nouvelUtilisateur))
                    continue;

                utilisateurActif = nouvelUtilisateur;
                montantCaisse = nouvelUtilisateur.MontantCaisse; // Montant caisse de l'utilisateur
                _utilisateurs.Add(nouvelUtilisateur); // Ajout Utilisateur dans la liste parente
            }

            double nombreGrille = _commande.DemanderNombreDeGrilles(0, choix); // return choix utilisateur du nombre de grille
            Caisse caisse = new(montantCaisse, nombreGrille);
            PaiementResult paiement = caisse.TraiterPaiement();

            _ui.AfficherStringLine($"\r\nPrix total est : {paiement.MontantPrix} euro");

            if (!paiement.EstValide)
            {
                _ui.AfficherStringLine($"\r\nMontant caisse insuffisant {paiement.MontantInitial} € pour un paiement de {paiement.MontantPrix} euro");
                _ui.AfficherStringLine("\r\nVeuillez reduire le nombre de grilles");
            }
            else
            {
                _ui.AfficherStringLine($"\r\nVotre compte est a : {paiement.MontantInitial} euro");
                _ui.AfficherStringLine($"Votre compte après paiement est a : {paiement.MontantRestant} euro");

                if (utilisateurActif is not null)
                    utilisateurActif.MontantCaisse = paiement.MontantRestant;

                _compteUtilisateur.AffichageTicket(nombreGrille);
            }

            _ui.AfficherStringLine("\r\nSouhaitez-vous effectuer une autre commande ?");
            _ui.AfficherStringLine("1 - Oui");
            _ui.AfficherStringLine("2 - Non");
            string relance = _ui.DemanderChoix("Votre choix est : ");

            if (relance == "2")
            {
                _ui.AfficherStringLine("Merci pour votre visite, à bientôt !");
                continuer = false;
            }
        }
    }

    private string ObtenirChoixPrincipal()
    {
        while (true)
        {
            string choix = _ui.DemanderString("Votre choix est : ");
            if (choix is "1" or "2" or "3")
                return choix;

            _ui.AfficherStringLine("Choix invalide. Veuillez saisir 1, 2 ou 3.");
        }
    }
}

