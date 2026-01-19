using Domain.Entities.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IAppServices.IPayment
{
    public interface IPayPalService
    {
        Task<PayPalOrderResponse> CreateOrderAsync(decimal amount);
        Task<PayPalResponse> CaptureOrderAsync(string orderId);
    }
}
