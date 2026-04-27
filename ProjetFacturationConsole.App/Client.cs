using System;
using System.Globalization;

namespace ProjetFacturationConsole.App;

public class Client : Personne
{
    public DateTime DateInscription { get; set; }

    public Client(int id, string nom, string email, string telephone, string adresse, string ville, string codePostal, DateTime dateInscription)
        : base(id, nom, email, telephone, adresse, ville, codePostal)
    {
        if (dateInscription > DateTime.Today)
        {
            throw new ArgumentException("La date d'inscription ne peut pas être supérieure à la date du jour.");
        }

        DateInscription = dateInscription;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine($"{Id} - {Nom} - {Email} - {Telephone} - {Adresse} - {Ville} - {CodePostal} - {DateInscription.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
    }
}
