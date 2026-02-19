namespace ConsoleApp1;

public class CargoManager : ICargoService
{
    private Customer[] _customers = new Customer[50];
    private Courier[] _couriers = new Courier[50];
    private CargoOrder[] _orders = new CargoOrder[50];
    
    private int _customerCount = 0;
    private int _courierCount = 0;
    private int _orderCount = 0;
    
    public void AddCustomer(Customer customer)
    {
        if (_customerCount < _customers.Length)
        {
            _customers[_customerCount] = customer;
            _customerCount++;
        }
    }

    public void AddCourier(Courier courier)
    {
        if (_courierCount < _couriers.Length)
        {
            _couriers[_courierCount] = courier;
            _courierCount++;
        }
    }

    public void CreateOrder(CargoOrder order)
    {
        throw new NotImplementedException();
    }