using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class Amount
    {
        public string CurrencyCode { get; set; }
        public string Value { get; set; }
    }
}
