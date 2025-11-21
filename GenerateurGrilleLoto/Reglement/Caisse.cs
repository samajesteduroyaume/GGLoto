namespace GrilleEuroMillion.Reglement;

internal class Caisse(double montantCaisseInitial, double choixTotalDeGrille)
{
    private readonly double _montantInitial = montantCaisseInitial;
    private readonly double _nombreGrilles = choixTotalDeGrille;

    internal PaiementResult TraiterPaiement()
    {
        double montantPrix = Prix.RetournerPrix(_nombreGrilles);

        if (_montantInitial < montantPrix)
            return PaiementResult.FondsInsuffisants(_montantInitial, montantPrix);

        double montantRestant = _montantInitial - montantPrix;
        return PaiementResult.Reussite(_montantInitial, montantPrix, montantRestant);
    }
}