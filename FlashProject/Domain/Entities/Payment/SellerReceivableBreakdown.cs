using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class SellerReceivableBreakdown
    {
        public Amount GrossAmount { get; set; }
        public Amount NetAmount { get; set; }
        public Amount PayPalFee { get; set; }
        public Amount ReceivableAmount { get; set; }
    }
}
