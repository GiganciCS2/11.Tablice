namespace zadanie1;

class Program
{
    static void Main(string[] args)
    {
        // CZĘŚĆ PIERWSZA
        string[] bibliotekaGier = { "Fortnite", "Minecraft", "GTA V", "Red Redemption 2", "Fifa 22", "Mount & Blade", "Wiedźmin" };

        Console.WriteLine(bibliotekaGier[0]);
        Console.WriteLine(bibliotekaGier[1]);
        Console.WriteLine(bibliotekaGier[2]);
        Console.WriteLine(bibliotekaGier[3]);
        Console.WriteLine(bibliotekaGier[4]);
        Console.WriteLine(bibliotekaGier[5]);
        Console.WriteLine(bibliotekaGier[6]);
        Console.ReadKey();

        // CZĘŚĆ DRUGA

        Random liczbaLosowa = new Random();
        int wyborGry = liczbaLosowa.Next(0, bibliotekaGier.Length);

        Console.WriteLine($"Wylosowana na dziś gra to: {bibliotekaGier[wyborGry]}");
        Console.ReadKey();
    }
}
