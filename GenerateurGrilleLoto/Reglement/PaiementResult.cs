namespace GrilleEuroMillion.Reglement;

enum PaiementStatut
{
    Reussi,
    FondsInsuffisants
}

sealed class PaiementResult
{
    private PaiementResult(PaiementStatut statut, double montantInitial, double montantPrix, double montantRestant)
    {
        Statut = statut;
        MontantInitial = montantInitial;
        MontantPrix = montantPrix;
        MontantRestant = montantRestant;
    }

    internal PaiementStatut Statut { get; }
    internal double MontantInitial { get; }
    internal double MontantPrix { get; }
    internal double MontantRestant { get; }
    internal bool EstValide => Statut == PaiementStatut.Reussi;

    internal static PaiementResult Reussite(double montantInitial, double montantPrix, double montantRestant)
    {
        return new PaiementResult(PaiementStatut.Reussi, montantInitial, montantPrix, montantRestant);
    }

    internal static PaiementResult FondsInsuffisants(double montantInitial, double montantPrix)
    {
        return new PaiementResult(PaiementStatut.FondsInsuffisants, montantInitial, montantPrix, montantInitial);
    }
}
