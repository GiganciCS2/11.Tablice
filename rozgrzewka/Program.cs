namespace rozgrzewka;

class Program
{
    static void Main(string[] args)
    {
        int[] uczestnicy = { 15, 39, 13, 58, 41 };
        Console.WriteLine(uczestnicy[0]);
        Console.WriteLine(uczestnicy[1]);
        Console.WriteLine(uczestnicy[2]);
        Console.WriteLine(uczestnicy[3]);
        Console.WriteLine(uczestnicy[4]);

        float wynik = 0f;

        for (int i = 0; i < uczestnicy.Length; i++)
        {
            wynik += uczestnicy[i];
        }

        wynik /= (float)uczestnicy.Length;

        Console.WriteLine(wynik);

        Console.ReadKey();
    }
}
