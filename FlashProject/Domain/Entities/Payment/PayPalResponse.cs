using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class PayPalResponse
    {
        public string OrderId { get; set; }
        public string Status { get; set; }
        public PayerInfo Payer { get; set; }
        public List<PurchaseUnitResponse> PurchaseUnits { get; set; }
    }
}
