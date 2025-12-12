class Kaffe(string name)
{
    private readonly string _name = name;

    public void PrintList(int index)
    {
        Console.WriteLine($"{index}: {_name}");
    }
    public void PrintInfo()
    {
        Console.Clear();
        Console.WriteLine($"Du valgte en {_name}");
    }
}
