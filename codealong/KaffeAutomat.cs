class KaffeAutomat
{
    private readonly List<Kaffe> KaffeUtvalg;

    public KaffeAutomat()
    {

        KaffeUtvalg =
        [
            new Kaffe("Espresso"),
            new Kaffe("Doppio"),
            new Kaffe("Espresso macchiaio"),
            new Kaffe("Espresso conpana"),
            new Kaffe("Americano"),
            new Kaffe("Cappucino"),
            new Kaffe("Latte"),
            new Kaffe("Irish"),
            new Kaffe("Fredo"),
            new Kaffe("Frappe"),
            new Kaffe("Mocha"),
            new Kaffe("Caramel Macchiato"),
        ]; 
    }
    public void Meny()
    {
        Console.WriteLine("Takk for at du bruker vår KaffeAutomat");
        Console.WriteLine("1. Velg kaffe\n2. Legg til ny kaffe\n3. Avslutt bestiling");
        var input = Console.ReadKey();
        switch (input.Key)
        {
            case ConsoleKey.D1:
                Console.Clear();
                KaffeMeny();
                break;
            case ConsoleKey.D2:
                Console.Clear();
                Console.Clear();
                NyKaffe();
                break;
            case ConsoleKey.D3:
                Environment.Exit(0);
                break;
        }

    }
    public void NyKaffe()
    {
        Console.WriteLine("Skriv in hva den nye kaffen heter");
        string? input = Console.ReadLine();
        if (input != null)
        {
            KaffeUtvalg.Add(new Kaffe(input));
            Meny();
        }
    }
    public void KaffeMeny()
    {
        int index = 0;
        foreach (Kaffe k in KaffeUtvalg)
        {
            index++;
            k.PrintList(index);
        }
        string? input = Console.ReadLine();
        for (int i = 0; i < KaffeUtvalg.Count; i++)
        {
            if (input == $"{i + 1}")
            {
                KaffeUtvalg[i].PrintInfo();
            }
        }
    }
    public void Run()
    {
        Meny();
    }
}
