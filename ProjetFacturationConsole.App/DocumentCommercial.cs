using System.Collections.Generic;
using System.Linq;

namespace ProjetFacturationConsole.App;

public abstract class DocumentCommercial
{
    public string Numero { get; set; }
    public DateTime DateEmission { get; set; }
    public DateTime DateEcheance { get; set; }
    public string Statut { get; set; }
    public Entreprise Entreprise { get; set; }
    public Client Client { get; set; }
    public List<LigneFacture> Lignes { get; set; } = new();

    protected DocumentCommercial(string numero, DateTime dateEmission, string statut, Entreprise entreprise, Client client)
    {
        Numero = numero;
        DateEmission = dateEmission;
        Statut = statut;
        Entreprise = entreprise;
        Client = client;
    }

    public void AjouterLigne(LigneFacture ligne)
    {
        Lignes.Add(ligne);
    }

    public decimal CalculerTotalHT() => Lignes.Sum(l => l.CalculerTotalHT());

    public decimal CalculerTotalTVA() => Lignes.Sum(l => l.CalculerMontantTVA());

    public decimal CalculerTotalTTC() => Lignes.Sum(l => l.CalculerTotalTTC());

    public abstract void AfficherFacture();
}
