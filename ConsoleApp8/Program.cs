using ConsoleApp8.Module.Customer;
using ConsoleApp8.Module.Delivery;
using ConsoleApp8.Module.Driver;
using ConsoleApp8.Module.Nums;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var customer = new Customer { CustomerId = 1, Name = "Ahmed", Address = "Salalah Industrial Area", Phone = "91234567" };

            var driver = new Driver { DriverId = 1, Name = "Saeed", Phone = "92345678" };

            var delivery = new DeliveryRequest { DeliveryId = 100, Customer = customer, Driver = driver };
            driver.AssignDelivery(delivery);

            delivery.UpdateStatus(DeliveryStatus.OnTheWay);

            var pendingDeliveries = driver.GetPendingDeliveries();
            Console.WriteLine($"Pending deliveries for {driver.Name}: {pendingDeliveries.Count}");
        }
    }
}
