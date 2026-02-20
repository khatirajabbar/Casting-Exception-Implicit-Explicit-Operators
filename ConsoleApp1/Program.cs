using System.Runtime.InteropServices.Java;

namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        try 
        {
            ICargoService service = new CargoService();
            Customer c1 = new Customer("Ali", "Baku");
            Courier k1 = new Courier("Lale", "Sumqayit");
            
            service.AddCustomer(c1);
            service.AddCourier(k1);

            Console.WriteLine("Order is being created...");
            CargoOrder order1 = new CargoOrder(c1.Id, k1.Id, 25.50);
            service.CreateOrder(order1);
            Console.WriteLine($"Order Status {order1.Status}, Is Courier Availble?: {k1.IsAvailble}");
            Console.WriteLine("\n--- Order is processing ---");
            service.CompleteOrder(order1.Id);
            Console.WriteLine($"Order Status: {order1.Status}, Is Courier Availble?: {k1.IsAvailble}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Something went wrong: {ex.Message}");
        }
         CargoOrder order2 = new CargoOrder(999, 1, 30.00);
        
    }
}