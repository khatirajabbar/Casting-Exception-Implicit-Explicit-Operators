namespace ConsoleApp1;

public class CargoService : ICargoService
{
    private Customer[] Customers = [];
    private Courier[] Couriers = [];
    private CargoOrder[] Orders = [];


    public void AddCustomer(Customer customer)
    {
        Array.Resize(ref Customers, Customers.Length + 1);
        Customers[^1] = customer;
    }

    public void AddCourier(Courier courier)
    {
        Array.Resize(ref Couriers, Couriers.Length + 1);
        Couriers[^1] = courier;
    }

    public void CompleteOrder(int id)
    {
        CargoOrder currentOrder = null;
        foreach (var order in Orders)
        {
            if (order.Id == id)
            {
                currentOrder = order;
                break;
            }
        }

        if (currentOrder == null)
            throw new InvalidOperationException("Order not found.");
        currentOrder.UpdateStatus(OrderStatus.Delivered);
        
            foreach (var courier in Couriers)
            {
                if (courier.Id == currentOrder.CourierId)
                {
                    courier.IsAvailble = true;
                    break;
                }
            }
    }

    public void CreateOrder(CargoOrder order)
    {
        int customerId = order.CustomerId;
        bool customerExists = false;
        foreach (var customer in Customers)
        {
            if (customer.Id == customerId)
            {
                customerExists = true;
                break;
            }
        }

        if (!customerExists)
        {
            throw new InvalidOperationException("Customer not found.");
        }

        int courierId = order.CourierId;
        bool courierExists = false;
        foreach (var courier in Couriers)
        {
            if (courier.Id == courierId && courier.IsAvailble)
            {
                courierExists = true;
                courier.IsAvailble = false;
                break;
            }
        }

        if (!courierExists)
        {
            throw new InvalidOperationException("Courier not found or not available.");
        }

        Array.Resize(ref Orders, Orders.Length + 1);
        Orders[^1] = order;
    }
}
    
