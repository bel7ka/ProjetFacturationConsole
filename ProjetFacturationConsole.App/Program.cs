namespace ProjetFacturationConsole.App;

class Program
{
    static void Main(string[] args)
    {
        var gestion = new GestionFacturation();
        gestion.AfficherMenu();
    }
}
