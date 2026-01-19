using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class PayPalOrderResponse
    {
        public string OrderId { get; set; }
        public string Status { get; set; }
        public List<PayPalLink> Links { get; set; }
    }
}
