using ConsoleApp8.Module.Delivery;
using ConsoleApp8.Module.Nums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8.Module.Driver
{
    public class Driver
    {

        public int DriverId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string VhicleNumber { get; set; }

        public List<DeliveryRequest> Delivery = new List<DeliveryRequest>();
       
        public void AssignDelivery(DeliveryRequest delivery)
        {
            Delivery.Add(delivery);
        }
        public List<DeliveryRequest> GetDeliveryRequests() {
            return Delivery.Where(d => d.Status == DeliveryStatus.Pending).ToList();


        }
    }
}
