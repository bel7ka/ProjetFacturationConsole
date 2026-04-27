using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace ProjetFacturationConsole.App;

public class GestionFacturation
{
    private const string ClientsCsv = "clients.csv";
    private const string EntreprisesCsv = "entreprises.csv";
    private const string ClientsJson = "clients.json";
    private const string EntreprisesJson = "entreprises.json";

    private readonly List<Client> clients = new();
    private readonly List<Entreprise> entreprises = new();
    private readonly Dictionary<int, Client> dictionnaireClients = new();
    private readonly Dictionary<int, Entreprise> dictionnaireEntreprises = new();

    public void AfficherMenu()
    {
        while (true)
        {
            Console.WriteLine("1 - Importer les clients depuis le CSV");
            Console.WriteLine("2 - Importer les entreprises depuis le CSV");
            Console.WriteLine("3 - Afficher les clients");
            Console.WriteLine("4 - Afficher les entreprises");
            Console.WriteLine("5 - Créer une facture");
            Console.WriteLine("6 - Afficher le carnet de contacts");
            Console.WriteLine("0 - Quitter");
            Console.Write("> ");

            var choix = Console.ReadLine();
            Console.WriteLine();

            switch (choix)
            {
                case "1": ImporterClientsDepuisCsv(); break;
                case "2": ImporterEntreprisesDepuisCsv(); break;
                case "3": AfficherClients(); break;
                case "4": AfficherEntreprises(); break;
                case "5": CreerFacture(); break;
                case "6": AfficherCarnetContacts(); break;
                case "0": return;
                default:
                    Console.WriteLine("Option invalide. Veuillez choisir un numéro valide.");
                    break;
            }

            Console.WriteLine();
        }
    }

    public void ImporterClientsDepuisCsv()
    {
        try
        {
            string path = TrouverFichier(ClientsCsv);
            var lignes = File.ReadAllLines(path);

            clients.Clear();
            dictionnaireClients.Clear();

            for (int i = 1; i < lignes.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lignes[i]))
                {
                    continue;
                }

                try
                {
                    var colonnes = lignes[i].Split(';');
                    if (colonnes.Length != 8)
                    {
                        throw new FormatException("Format de ligne invalide pour un client.");
                    }

                    int id = int.Parse(colonnes[0]);
                    string nom = colonnes[1];
                    string email = colonnes[2];
                    string telephone = colonnes[3];
                    string adresse = colonnes[4];
                    string ville = colonnes[5];
                    string codePostal = colonnes[6];
                    DateTime dateInscription = DateTime.ParseExact(colonnes[7], "dd/MM/yyyy", CultureInfo.InvariantCulture);

                    var client = new Client(id, nom, email, telephone, adresse, ville, codePostal, dateInscription);
                    clients.Add(client);
                    dictionnaireClients[id] = client;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur import client ligne {i + 1} : {ex.Message}");
                }
            }

            EnregistrerJson(ClientsJson, clients);
            Console.WriteLine($"{clients.Count} client(s) importé(s) et {ClientsJson} généré.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Impossible d'importer les clients : {ex.Message}");
        }
    }

    public void ImporterEntreprisesDepuisCsv()
    {
        try
        {
            string path = TrouverFichier(EntreprisesCsv);
            var lignes = File.ReadAllLines(path);

            entreprises.Clear();
            dictionnaireEntreprises.Clear();

            for (int i = 1; i < lignes.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lignes[i]))
                {
                    continue;
                }

                try
                {
                    var colonnes = lignes[i].Split(';');
                    if (colonnes.Length != 8)
                    {
                        throw new FormatException("Format de ligne invalide pour une entreprise.");
                    }

                    int id = int.Parse(colonnes[0]);
                    string nom = colonnes[1];
                    string email = colonnes[2];
                    string telephone = colonnes[3];
                    string adresse = colonnes[4];
                    string ville = colonnes[5];
                    string codePostal = colonnes[6];
                    string siret = colonnes[7];

                    var entreprise = new Entreprise(id, nom, email, telephone, adresse, ville, codePostal, siret);
                    entreprises.Add(entreprise);
                    dictionnaireEntreprises[id] = entreprise;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur import entreprise ligne {i + 1} : {ex.Message}");
                }
            }

            EnregistrerJson(EntreprisesJson, entreprises);
            Console.WriteLine($"{entreprises.Count} entreprise(s) importée(s) et {EntreprisesJson} généré.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Impossible d'importer les entreprises : {ex.Message}");
        }
    }

    public void ChargerClientsDepuisJson()
    {
        try
        {
            string path = TrouverFichier(ClientsJson);
            var contenu = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var clientsCharges = JsonSerializer.Deserialize<List<Client>>(contenu, options) ?? new List<Client>();

            clients.Clear();
            dictionnaireClients.Clear();

            foreach (var client in clientsCharges)
            {
                clients.Add(client);
                dictionnaireClients[client.Id] = client;
            }

            Console.WriteLine($"{clients.Count} client(s) chargé(s) depuis {ClientsJson}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Impossible de charger les clients depuis JSON : {ex.Message}");
        }
    }

    public void ChargerEntreprisesDepuisJson()
    {
        try
        {
            string path = TrouverFichier(EntreprisesJson);
            var contenu = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var entreprisesCharges = JsonSerializer.Deserialize<List<Entreprise>>(contenu, options) ?? new List<Entreprise>();

            entreprises.Clear();
            dictionnaireEntreprises.Clear();

            foreach (var entreprise in entreprisesCharges)
            {
                entreprises.Add(entreprise);
                dictionnaireEntreprises[entreprise.Id] = entreprise;
            }

            Console.WriteLine($"{entreprises.Count} entreprise(s) chargée(s) depuis {EntreprisesJson}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Impossible de charger les entreprises depuis JSON : {ex.Message}");
        }
    }

    public void AfficherClients()
    {
        if (!clients.Any())
        {
            ChargerClientsDepuisJson();
        }

        if (!clients.Any())
        {
            Console.WriteLine("Aucun client à afficher.");
            return;
        }

        foreach (var client in clients)
        {
            Console.WriteLine($"{client.Id} - {client.Nom}");
        }
    }

    public void AfficherEntreprises()
    {
        if (!entreprises.Any())
        {
            ChargerEntreprisesDepuisJson();
        }

        if (!entreprises.Any())
        {
            Console.WriteLine("Aucune entreprise à afficher.");
            return;
        }

        foreach (var entreprise in entreprises)
        {
            Console.WriteLine($"{entreprise.Id} - {entreprise.Nom}");
        }
    }

    public void CreerFacture()
    {
        if (!clients.Any())
        {
            ChargerClientsDepuisJson();
        }

        if (!entreprises.Any())
        {
            ChargerEntreprisesDepuisJson();
        }

        if (!clients.Any() || !entreprises.Any())
        {
            Console.WriteLine("Impossible de créer une facture sans clients et entreprises chargés.");
            return;
        }

        Console.WriteLine("Entreprises disponibles :");
        AfficherEntreprises();
        var entreprise = SelectionnerEntreprise();
        if (entreprise == null)
        {
            return;
        }

        Console.WriteLine("Clients disponibles :");
        AfficherClients();
        var client = SelectionnerClient();
        if (client == null)
        {
            return;
        }

        DateTime dateEmission = DemanderDate("Date d'émission (jj/MM/aaaa) : ");
        var facture = new Facture(GenererNumeroFacture(), dateEmission, "Brouillon", entreprise, client);

        ChargerLignes(facture);

        try
        {
            facture.AfficherFacture();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Impossible d'afficher la facture : {ex.Message}");
            return;
        }

        if (DemanderConfirmation("Confirmer la génération du fichier texte ? (oui/non) "))
        {
            GenererFichierTexteFacture(facture);
        }
    }

    public void GenererFichierTexteFacture(Facture facture)
    {
        try
        {
            string texte = facture.BuildFactureTexte();
            string nomFichier = $"facture_{facture.Numero}.txt";
            File.WriteAllText(nomFichier, texte);
            Console.WriteLine($"Fichier généré : {nomFichier}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Impossible de générer le fichier texte : {ex.Message}");
        }
    }

    public void AfficherCarnetContacts()
    {
        if (!clients.Any())
        {
            ChargerClientsDepuisJson();
        }

        if (!entreprises.Any())
        {
            ChargerEntreprisesDepuisJson();
        }

        var contacts = new List<Personne>();
        contacts.AddRange(clients);
        contacts.AddRange(entreprises);

        if (!contacts.Any())
        {
            Console.WriteLine("Aucun contact à afficher.");
            return;
        }

        foreach (var contact in contacts)
        {
            contact.AfficherInfos();
        }
    }

    private static void EnregistrerJson<T>(string nomFichier, List<T> objets)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string texteJson = JsonSerializer.Serialize(objets, options);
        File.WriteAllText(nomFichier, texteJson);
    }

    private string TrouverFichier(string nomFichier)
    {
        string dossier = AppContext.BaseDirectory;
        string candidat = Path.Combine(dossier, nomFichier);
        if (File.Exists(candidat))
        {
            return candidat;
        }

        candidat = Path.Combine(Environment.CurrentDirectory, nomFichier);
        if (File.Exists(candidat))
        {
            return candidat;
        }

        var current = new DirectoryInfo(dossier);
        while (current.Parent != null)
        {
            current = current.Parent;
            candidat = Path.Combine(current.FullName, nomFichier);
            if (File.Exists(candidat))
            {
                return candidat;
            }
        }

        throw new FileNotFoundException($"Fichier introuvable : {nomFichier}");
    }

    private int DemanderEntier(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? saisie = Console.ReadLine();
            if (int.TryParse(saisie, out int valeur))
            {
                return valeur;
            }

            Console.WriteLine("Valeur invalide. Veuillez saisir un entier.");
        }
    }

    private decimal DemanderDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? saisie = Console.ReadLine();
            if (decimal.TryParse(saisie, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valeur))
            {
                return valeur;
            }

            Console.WriteLine("Valeur invalide. Veuillez saisir un nombre.");
        }
    }

    private DateTime DemanderDate(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? saisie = Console.ReadLine();
            if (DateTime.TryParseExact(saisie, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                if (date > DateTime.Today)
                {
                    Console.WriteLine("La date ne peut pas être supérieure à aujourd'hui.");
                    continue;
                }

                return date;
            }

            Console.WriteLine("Date invalide. Utilisez le format jj/MM/aaaa.");
        }
    }

    private Client? SelectionnerClient()
    {
        while (true)
        {
            int id = DemanderEntier("Identifiant du client : ");
            if (dictionnaireClients.TryGetValue(id, out Client? client))
            {
                return client;
            }

            Console.WriteLine("Client introuvable. Veuillez réessayer.");
        }
    }

    private Entreprise? SelectionnerEntreprise()
    {
        while (true)
        {
            int id = DemanderEntier("Identifiant de l'entreprise : ");
            if (dictionnaireEntreprises.TryGetValue(id, out Entreprise? entreprise))
            {
                return entreprise;
            }

            Console.WriteLine("Entreprise introuvable. Veuillez réessayer.");
        }
    }

    private void ChargerLignes(Facture facture)
    {
        do
        {
            Console.Write("Description : ");
            string? description = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("La description ne peut pas être vide.");
                continue;
            }

            int quantite = DemanderEntier("Quantité : ");
            decimal prixUnitaireHT = DemanderDecimal("Prix unitaire HT : ");
            decimal tauxTVA = DemanderDecimal("Taux de TVA : ");

            try
            {
                var ligne = new LigneFacture(description.Trim(), quantite, prixUnitaireHT, tauxTVA);
                facture.AjouterLigne(ligne);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la création de la ligne : {ex.Message}");
                continue;
            }

            if (!DemanderConfirmation("Voulez-vous ajouter une autre ligne ? (oui/non) ") && facture.Lignes.Count >= 2)
            {
                break;
            }
        }
        while (facture.Lignes.Count < 2);

        if (facture.Lignes.Count < 2)
        {
            Console.WriteLine("Une facture doit contenir au minimum deux lignes. Veuillez ajouter encore des lignes.");
            ChargerLignes(facture);
        }
    }

    private static bool DemanderConfirmation(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? reponse = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (reponse == "oui" || reponse == "o") return true;
            if (reponse == "non" || reponse == "n") return false;
            Console.WriteLine("Réponse non reconnue. Tapez 'oui' ou 'non'.");
        }
    }

    private string GenererNumeroFacture()
    {
        int numero = 1;
        if (File.Exists("facture_sequence.txt"))
        {
            string contenu = File.ReadAllText("facture_sequence.txt");
            if (int.TryParse(contenu, out int valeur))
            {
                numero = valeur + 1;
            }
        }

        File.WriteAllText("facture_sequence.txt", numero.ToString());
        return $"F{DateTime.Today.Year}-{numero:D3}";
    }
}
