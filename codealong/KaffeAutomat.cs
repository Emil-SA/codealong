class KaffeAutomat
{
    private List<Kaffe> KaffeUtvalg;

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
        Console.WriteLine("1. Velg kaffe\n2. Legg til ny kaffe");
        string? input = Console.ReadLine();
        if (input != null)
        {
            if (input == "1")
            {
                Console.Clear();
                KaffeMeny();
            } else
            {
                Console.Clear();
                NyKaffe();
            }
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
