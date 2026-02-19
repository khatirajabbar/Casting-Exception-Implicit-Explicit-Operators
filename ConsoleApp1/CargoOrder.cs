namespace ConsoleApp1;

public class CargoOrder 
{
    private static int ID;
    public int Id { get; }
    public int CustomerId { get; set; }
    public int CourierId { get; set; }
    public double TotalCost { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public CargoOrder()
    {
        Id = ++ID;
    }

    public void UpdateStatus(OrderStatus newStatus)
    { if ((Status == OrderStatus.Cancelled) || Status == OrderStatus.Delivered)
        {
            Console.WriteLine("Cannot update status of a cancelled or delivered order.");
            return;
        }
        Status = newStatus;
    }
    public CargoOrder(int customerId, int courierId, double totalCost)
    {
        Id = ++ID;
        CustomerId = customerId;
        CourierId = courierId;
        TotalCost = totalCost;
        Status = OrderStatus.Created; 
        CreatedAt = DateTime.Now;  
    }
    
}