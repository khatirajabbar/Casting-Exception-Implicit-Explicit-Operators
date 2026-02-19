public class Customer
{
    private static int _idCounter = 0;
    public int Id { get; }
    public string Name { get; set; }
    public string City { get; set; }

    public Customer(string name, string city) 
    {
        Id = ++_idCounter;
        Name = name;
        City = city;
    }
}