using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class SellerProtection
    {
        public string Status { get; set; }
        public List<string> DisputeCategories { get; set; }
    }
}
