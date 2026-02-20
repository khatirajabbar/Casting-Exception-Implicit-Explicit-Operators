namespace ConsoleApp1;

public class Courier 
{
    private static int ID;
    public int Id { get; }
    public string Name { get; set; }
    public bool IsAvailble { get; set; }

    public Courier(string name, string city)
    {
        Id = ++ID;
        Name = name;
        IsAvailble = true;
    }
}