using ConsoleApp8.Module.Nums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8.Module.Delivery
{
    public class DeliveryRequest 
    {

        public int DeliveryId { get; set; }
        public Customer Customer { get; set; }

        public double quantity { get; set; }
        public double pricing { get; set; }
        public DeliveryRequest() { }

        public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;

        public void UpdateStatus(DeliveryStatus newStatus)
        {
            Status = newStatus;
        }







    }
}
