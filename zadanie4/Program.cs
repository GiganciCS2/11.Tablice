namespace zadanie4;

class Program
{
    static void Main(string[] args)
    {
        string[] filmy = { "Avatar: Istota wody", "John Wick 4", "Ant-Man i Osa: Kwantomania" };
        string[] godziny = { "13.30", "16.40", "18.25" };
        string[] etykietki = { "Tytuł filmu", "Godzina seansu", "Imię", "Nazwisko", "Telefon", "E-mail", "Liczba biletów" };
        string[] info_rezerwacyjne = new string[7];
        decimal cenaBiletu = 17.5m;
        Console.WriteLine("Witamy w panelu rezerwacji seansu filmowego w kinie Gigantów");
        while (true)
        {
            Console.WriteLine("Wybierz numer filmu:");
            for (int i = 0; i < filmy.Length; i++)
            {
                Console.WriteLine($"{i}. {filmy[i]}");
            }
            int wyborFilmu = int.TryParse(Console.ReadLine(), out wyborFilmu) ? wyborFilmu : 0;
            if (wyborFilmu >= 0 && wyborFilmu < filmy.Length)
            {
                info_rezerwacyjne[0] = filmy[wyborFilmu];
            }
            else
            {
                Console.WriteLine("Dokonano złego wyboru! Spróbuj jeszcze raz.");
                continue;
            }

            Console.WriteLine("Wybierz godzinę seansu:");
            for (int i = 0; i < godziny.Length; i++)
            {
                Console.WriteLine($"{i}. {godziny[i]}");
            }
            int wyborGodziny = int.TryParse(Console.ReadLine(), out wyborGodziny) ? wyborGodziny : 0;
            if (wyborGodziny >= 0 && wyborGodziny < godziny.Length)
            {
                info_rezerwacyjne[1] = godziny[wyborGodziny];
            }
            else
            {
                Console.WriteLine("Dokonano złego wyboru! Spróbuj jeszcze raz.");
                continue;
            }
            Console.WriteLine("Uzupełnij swoje dane osobowe:");
            for (int i = 2; i < info_rezerwacyjne.Length; i++)
            {
                Console.WriteLine($"Podaj {etykietki[i]}:");
                info_rezerwacyjne[i] = Console.ReadLine() ?? string.Empty;
            }
            Console.WriteLine("----------DANE ZŁOŻONEJ REZERWACJI----------");
            for (int i = 0; i < info_rezerwacyjne.Length; i++)
            {
                if (info_rezerwacyjne[i] == null || info_rezerwacyjne[i] == "") info_rezerwacyjne[i] = "[error: nie podano!]";
                Console.WriteLine($" {etykietki[i]}: {info_rezerwacyjne[i]}");
            }
            decimal koszt = cenaBiletu * decimal.Parse(info_rezerwacyjne[6]);
            Console.WriteLine("------------------------------");
            Console.WriteLine($"Łączna cena biletów to: {koszt:C}");
            break;

        }
        Console.ReadKey();
    }
}
