namespace ProjetFacturationConsole.App;

public class LigneFacture
{
    public string Description { get; set; }
    public int Quantite { get; set; }
    public decimal PrixUnitaireHT { get; set; }
    public decimal TauxTVA { get; set; }

    public LigneFacture(string description, int quantite, decimal prixUnitaireHT, decimal tauxTVA)
    {
        if (quantite <= 0)
        {
            throw new ArgumentException("La quantité doit être supérieure à zéro.");
        }

        if (prixUnitaireHT < 0)
        {
            throw new ArgumentException("Le prix unitaire HT doit être positif.");
        }

        if (tauxTVA < 0)
        {
            throw new ArgumentException("Le taux de TVA doit être positif ou nul.");
        }

        Description = description;
        Quantite = quantite;
        PrixUnitaireHT = prixUnitaireHT;
        TauxTVA = tauxTVA;
    }

    public decimal CalculerTotalHT() => Quantite * PrixUnitaireHT;

    public decimal CalculerMontantTVA() => CalculerTotalHT() * TauxTVA / 100m;

    public decimal CalculerTotalTTC() => CalculerTotalHT() + CalculerMontantTVA();
}
