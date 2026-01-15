namespace zadanie2;

class Program
{
    static void Main(string[] args)
    {
        int[] tablicaLiczb = { 2000, -300, 1, 30000, 234, 456, -700, 6500 };

        int aktualnieNajwieksza = tablicaLiczb[0];
        int aktualnieNajmniejsza = tablicaLiczb[0];

        for (int i = 0; i < tablicaLiczb.Length; i++)
        {
            if (aktualnieNajwieksza < tablicaLiczb[i])
            {
                aktualnieNajwieksza = tablicaLiczb[i];
            }

            if (aktualnieNajmniejsza > tablicaLiczb[i])
            {
                aktualnieNajmniejsza = tablicaLiczb[i];
            }
        }
        Console.WriteLine($"Największa liczba to: {aktualnieNajwieksza}");
        Console.WriteLine($"Najmniejsza liczba to: {aktualnieNajmniejsza}");
        Console.ReadKey();

    }
}
