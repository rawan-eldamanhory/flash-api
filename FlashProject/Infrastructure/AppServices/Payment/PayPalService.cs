using Application.Interfaces.IAppServices.IPayment;
using Domain.Entities.Payment;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PayPal.Api;
using PayPalCheckoutSdk.Core;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.AppServices.Payment
{
    public class PayPalService : IPayPalService
    {
        private readonly APIContext _apiContext;
        IConfiguration config;
        public PayPalService(IConfiguration configuration)
        {
            config = configuration.GetSection("PayPal");
            var clientId = config["ClientId"];
            var clientSecret = config["ClientSecret"];
            var mode = config["Mode"];

            var accessToken = new OAuthTokenCredential(clientId, clientSecret).GetAccessToken();
            _apiContext = new APIContext(accessToken)
            {
                Config = new Dictionary<string, string>
                {
                    { "mode", mode }
                }
            };
        }

        public async Task<PayPalOrderResponse> CreateOrderAsync(decimal amount)
        {
            var environment = new SandboxEnvironment(config["ClientId"], config["ClientSecret"]);
            var client = new PayPalHttpClient(environment);

            var order = new OrderRequest()
            {
                CheckoutPaymentIntent = "CAPTURE",
                PurchaseUnits = new List<PurchaseUnitRequest>()
        {
            new PurchaseUnitRequest()
            {
                AmountWithBreakdown = new AmountWithBreakdown()
                {
                    CurrencyCode = "EUR",
                    Value = amount.ToString("F2")
                }
            }
        },
                ApplicationContext = new ApplicationContext()
                {
                    ReturnUrl = $"{config["ProjectUrl"]}Payment/Success",
                    CancelUrl = $"{config["ProjectUrl"]}Payment/Cancel",
                    LandingPage = "BILLING", // Enables guest checkout
                    UserAction = "PAY_NOW"   // Makes the 'Pay Now' button the primary button
                }
            };

            var request = new OrdersCreateRequest();
            request.RequestBody(order);

            var response = await client.Execute(request);
            var result = response.Result<PayPalCheckoutSdk.Orders.Order>();

            // Collect all the details you want to return
            var orderResponse = new PayPalOrderResponse
            {
                OrderId = result.Id,
                Status = result.Status,
                Links = result.Links.Select(link => new PayPalLink
                {
                    Href = link.Href,
                    Rel = link.Rel,
                    Method = link.Method
                }).ToList()
            };

            return orderResponse;
        }

        public async Task<PayPalResponse> CaptureOrderAsync(string orderId)
        {
            var environment = new SandboxEnvironment(config["ClientId"], config["ClientSecret"]);
            var client = new PayPalHttpClient(environment);

            var request = new OrdersCaptureRequest(orderId);
            request.RequestBody(new OrderActionRequest());

            var response = await client.Execute(request);
            var result = response.Result<PayPalCheckoutSdk.Orders.Order>();

            // Log the full response
            Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));

            // Map the response to your custom PayPalResponse object
            var orderResponse = new PayPalResponse
            {
                OrderId = result.Id,
                Status = result.Status,
                Payer = new Domain.Entities.Payment.PayerInfo
                {
                    PayerId = result.Payer.PayerId,
                    Email = result.Payer.Email,
                    Name = $"{result.Payer.Name.GivenName} {result.Payer.Name.Surname}",
                    CountryCode = result.Payer.AddressPortable.CountryCode
                },
                PurchaseUnits = result.PurchaseUnits.Select(pu => new PurchaseUnitResponse
                {
                    ReferenceId = pu.ReferenceId,
                    Shipping = new Domain.Entities.Payment.ShippingInfo
                    {
                        Name = pu.ShippingDetail.Name.FullName,
                        Address = new Domain.Entities.Payment.Address
                        {
                            AddressLine1 = pu.ShippingDetail.AddressPortable.AddressLine1,
                            AdminArea1 = pu.ShippingDetail.AddressPortable.AdminArea1,
                            AdminArea2 = pu.ShippingDetail.AddressPortable.AdminArea2,
                            PostalCode = pu.ShippingDetail.AddressPortable.PostalCode,
                            CountryCode = pu.ShippingDetail.AddressPortable.CountryCode
                        }
                    },
                    Captures = pu.Payments.Captures.Select(c => new CaptureInfo
                    {
                        Id = c.Id,
                        Status = c.Status,
                        CreateTime = c.CreateTime,
                        UpdateTime = c.UpdateTime,
                        Amount = new Domain.Entities.Payment.Amount
                        {
                            CurrencyCode = c.Amount.CurrencyCode,
                            Value = c.Amount.Value
                        },
                        SellerProtection = new Domain.Entities.Payment.SellerProtection
                        {
                            Status = c.SellerProtection.Status,
                            DisputeCategories = c.SellerProtection.DisputeCategories.ToList()
                        },
                        SellerReceivableBreakdown = new SellerReceivableBreakdown
                        {
                            GrossAmount = new Domain.Entities.Payment.Amount
                            {
                                CurrencyCode = c.SellerReceivableBreakdown.GrossAmount.CurrencyCode,
                                Value = c.SellerReceivableBreakdown.GrossAmount.Value
                            },
                            NetAmount = new Domain.Entities.Payment.Amount
                            {
                                CurrencyCode = c.SellerReceivableBreakdown.NetAmount.CurrencyCode,
                                Value = c.SellerReceivableBreakdown.NetAmount.Value
                            },
                            PayPalFee = new Domain.Entities.Payment.Amount
                            {
                                CurrencyCode = c.SellerReceivableBreakdown.PaypalFee.CurrencyCode,
                                Value = c.SellerReceivableBreakdown.PaypalFee.Value
                            },
                            ReceivableAmount = new Domain.Entities.Payment.Amount
                            {
                                CurrencyCode = c.SellerReceivableBreakdown.ReceivableAmount.CurrencyCode,
                                Value = c.SellerReceivableBreakdown.ReceivableAmount.Value
                            }
                        }
                    }).ToList()
                }).ToList()
            };

            return orderResponse;
        }
        
    }
}
