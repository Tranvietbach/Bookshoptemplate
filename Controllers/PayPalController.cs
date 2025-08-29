using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PayPal.Api;
using System;
using System.Collections.Generic;

[Route("api/paypal")]
[ApiController]
public class PayPalController : ControllerBase
{
    private readonly IConfiguration _config;

    public PayPalController(IConfiguration config)
    {
        _config = config;
    }

    private APIContext GetAPIContext()
    {
        var clientId = _config["PayPal:ClientId"];
        var secret = _config["PayPal:Secret"];
        var config = new Dictionary<string, string>
        {
            { "mode", _config["PayPal:Mode"] }
        };

        var accessToken = new OAuthTokenCredential(clientId, secret, config).GetAccessToken();
        return new APIContext(accessToken) { Config = config };
    }

    // API tạo thanh toán
    [HttpPost("create-payment")]
    public IActionResult CreatePayment([FromQuery] decimal amount)
    {
        var apiContext = GetAPIContext();
        var returnUrl = "https://yourwebsite.com/success";
        var cancelUrl = "https://yourwebsite.com/cancel";

        var payment = new Payment
        {
            intent = "sale",
            payer = new Payer { payment_method = "paypal" },
            transactions = new List<Transaction>
            {
                new Transaction
                {
                    amount = new Amount
                    {
                        currency = "USD",
                        total = amount.ToString("F2")
                    },
                    description = "Thanh toán đơn hàng"
                }
            },
            redirect_urls = new RedirectUrls
            {
                return_url = returnUrl,
                cancel_url = cancelUrl
            }
        };

        var createdPayment = payment.Create(apiContext);
        var approvalUrl = createdPayment.links.Find(link => link.rel == "approval_url")?.href;

        return Ok(new { approvalUrl });
    }

    // API xác nhận thanh toán
    [HttpPost("execute-payment")]
    public IActionResult ExecutePayment([FromQuery] string paymentId, [FromQuery] string payerId)
    {
        var apiContext = GetAPIContext();
        var paymentExecution = new PaymentExecution { payer_id = payerId };
        var payment = new Payment { id = paymentId };
        var executedPayment = payment.Execute(apiContext, paymentExecution);

        return Ok(new { status = executedPayment.state });
    }
}