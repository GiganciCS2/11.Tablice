namespace zadanie3;

class Program
{
    static void Main(string[] args)

    {
        int[] tabliczLiczb = { 15, 39, 13, 58, 41 };
        int aktualnieNajwieksza = 0;
        int aktualnieNajmniejsza = 0;
        foreach (int liczba in tabliczLiczb)
        {
            if (aktualnieNajwieksza < liczba)
            {
                aktualnieNajwieksza = liczba;
            }

            if (aktualnieNajmniejsza > liczba || aktualnieNajmniejsza == 0)
            {
                aktualnieNajmniejsza = liczba;
            }
        }
        Console.WriteLine($"Największa liczba to: {aktualnieNajwieksza}");
        Console.WriteLine($"Najmniejsza liczba to: {aktualnieNajmniejsza}");
        Console.ReadKey();

    }

}