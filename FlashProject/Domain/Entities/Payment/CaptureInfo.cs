using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class CaptureInfo
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public string CreateTime { get; set; }
        public string UpdateTime { get; set; }
        public Amount Amount { get; set; }
        public SellerProtection SellerProtection { get; set; }
        public SellerReceivableBreakdown SellerReceivableBreakdown { get; set; }
    }
}
