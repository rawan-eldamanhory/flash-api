using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Payment
{
    public class ShippingInfo
    {
        public string Name { get; set; }
        public Address Address { get; set; }
    }
}
