namespace ConsoleApp1;

public class Courier 
{
    private static int _idCounter = 0;
    public int Id { get; }
    public string Name { get; set; }
    public string City { get; set; }
    public bool IsAvailble { get; set; }

    public Courier(string name, string city)
    {
        Id = ++_idCounter;
        Name = name;
        City = city;
        IsAvailble = true;
    }
}