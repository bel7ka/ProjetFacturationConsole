using System.Globalization;
using System.Text;

namespace ProjetFacturationConsole.App;

public class Facture : DocumentCommercial
{
    public Facture(string numero, DateTime dateEmission, string statut, Entreprise entreprise, Client client)
        : base(numero, dateEmission, statut, entreprise, client)
    {
        DateEcheance = dateEmission.AddDays(30);
    }

    public override void AfficherFacture()
    {
        Console.WriteLine(BuildFactureTexte());
    }

    public string BuildFactureTexte()
    {
        if (Lignes.Count < 2)
        {
            throw new InvalidOperationException("Une facture doit contenir au minimum deux lignes.");
        }

        var sb = new StringBuilder();
        sb.AppendLine("FACTURE");
        sb.AppendLine($"Numéro : {Numero}");
        sb.AppendLine($"Date d'émission : {DateEmission.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Date d'échéance : {DateEcheance.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Statut : {Statut}");
        sb.AppendLine("Entreprise :");
        sb.AppendLine(EntrepriseToString());
        sb.AppendLine("Client :");
        sb.AppendLine(ClientToString());
        sb.AppendLine("Lignes :");

        for (int i = 0; i < Lignes.Count; i++)
        {
            var ligne = Lignes[i];
            sb.AppendLine($"{i + 1}. {ligne.Description} - Qté : {ligne.Quantite} - PU HT : {FormatDecimal(ligne.PrixUnitaireHT)} - TVA : {FormatDecimal(ligne.TauxTVA)} - Total HT : {FormatDecimal(ligne.CalculerTotalHT())} - Total TTC : {FormatDecimal(ligne.CalculerTotalTTC())}");
        }

        sb.AppendLine($"Total HT : {FormatDecimal(CalculerTotalHT())}");
        sb.AppendLine($"Total TVA : {FormatDecimal(CalculerTotalTVA())}");
        sb.AppendLine($"Total TTC : {FormatDecimal(CalculerTotalTTC())}");

        return sb.ToString().TrimEnd();
    }

    private static string FormatDecimal(decimal valeur)
    {
        return valeur % 1 == 0 ? valeur.ToString("0", CultureInfo.InvariantCulture) : valeur.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private string EntrepriseToString()
    {
        return $"{Entreprise.Id} - {Entreprise.Nom} - {Entreprise.Email} - {Entreprise.Telephone} - {Entreprise.Adresse} - {Entreprise.Ville} - {Entreprise.CodePostal} - {Entreprise.Siret}";
    }

    private string ClientToString()
    {
        return $"{Client.Id} - {Client.Nom} - {Client.Email} - {Client.Telephone} - {Client.Adresse} - {Client.Ville} - {Client.CodePostal} - {Client.DateInscription.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}";
    }
}
