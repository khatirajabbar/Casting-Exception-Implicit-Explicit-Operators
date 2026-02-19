namespace ConsoleApp1;

public class CourierNotAvailableException : Exception
{
        public CourierNotAvailableException(string message) : base(message) { }
}