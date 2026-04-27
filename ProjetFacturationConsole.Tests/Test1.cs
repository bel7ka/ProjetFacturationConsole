using ProjetFacturationConsole.App;

namespace ProjetFacturationConsole.Tests;

[TestClass]
public sealed class FactureTests
{
    [TestMethod]
    public void LigneFacture_CalculerTotalHT_ReturnsExpected()
    {
        var ligne = new LigneFacture("Service", 3, 100m, 20m);

        decimal totalHT = ligne.CalculerTotalHT();

        Assert.AreEqual(300m, totalHT);
    }

    [TestMethod]
    public void LigneFacture_CalculerTotalTTC_ReturnsExpected()
    {
        var ligne = new LigneFacture("Service", 2, 150m, 20m);

        decimal totalTTC = ligne.CalculerTotalTTC();

        Assert.AreEqual(360m, totalTTC);
    }

    [TestMethod]
    public void Facture_CalculerTotalTTC_ReturnsSumOfLines()
    {
        var entreprise = new Entreprise(1, "TechNova", "contact@technova.fr", "0322000001", "25 rue des Lilas", "Amiens", "80000", "12345678900011");
        var client = new Client(2, "Paul Durand", "paul.durand@mail.fr", "0611223344", "12 rue Victor Hugo", "Amiens", "80000", new DateTime(2024, 3, 12));
        var facture = new Facture("F2026-001", new DateTime(2026, 5, 15), "Brouillon", entreprise, client);

        facture.AjouterLigne(new LigneFacture("Développement module connexion", 2, 150m, 20m));
        facture.AjouterLigne(new LigneFacture("Maintenance corrective", 1, 80m, 10m));

        decimal totalTTC = facture.CalculerTotalTTC();

        Assert.AreEqual(448m, totalTTC);
    }
}
