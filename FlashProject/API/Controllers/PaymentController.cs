using Application.Interfaces.IAppServices.IPayment;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPayPalService _payPalService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPayPalService payPalService, ILogger<PaymentController> logger)
        {
            _payPalService = payPalService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Pay(decimal amount)
        {
            var orderResponse = await _payPalService.CreateOrderAsync(amount);
            return Ok(orderResponse);
        }

        [HttpGet]
        public async Task<IActionResult> Success(string token)
        {
            var result = await _payPalService.CaptureOrderAsync(token);
            return Ok(result);
        }

    }
}
