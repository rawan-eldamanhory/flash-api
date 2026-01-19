using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class PurchaseUnitResponse
    {
        public string ReferenceId { get; set; }
        public ShippingInfo Shipping { get; set; }
        public List<CaptureInfo> Captures { get; set; }
    }
}
