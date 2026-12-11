using System;
using System.Threading.Tasks;
using MercadoPago.Client;
using MercadoPago.Client.Payment;
using MercadoPago.Config;
using MercadoPago.Http;
using MercadoPago.Resource.Payment;

// Merchant-initiated charge triggered by a usage event, without a fixed schedule (MIT).
// Unscheduled charges do not send the subscription fields.
internal class CreateCredentialOnFileMitUnscheduledExample
{
    private static async Task Main(string[] args)
    {
        MercadoPagoConfig.AccessToken = "YOUR_ACCESS_TOKEN";

        var request = new PaymentCreateRequest
        {
            TransactionAmount = 15,
            Token = "CARD_TOKEN",
            Installments = 1,
            PaymentMethodId = "master",
            Payer = new PaymentPayerRequest
            {
                Type = "customer",
                Id = "CUSTOMER_ID",
            },
            PointOfInteraction = new PaymentPointOfInteractionRequest
            {
                Type = "CREDENTIAL_ON_FILE",
                SubType = "unscheduled",
                // Optional: send only when your tax classification depends on the payment's state or province.
                // Location = new PaymentLocationRequest { StateId = "AR-B", Source = "collector" },
                TransactionData = new PaymentTransactionDataRequest
                {
                    FirstTransaction = false,
                    Storage = "stored",
                    TransactionInitiator = "merchant",
                    NetworkData = new PaymentNetworkDataRequest
                    {
                        TransactionId = "NETWORK_TRANSACTION_ID",
                        TransactionLinkId = "NETWORK_TRANSACTION_LINK_ID", // Mastercard only
                    },
                    Reference = new PaymentReferenceRequest { Id = "FIRST_PAYMENT_ID" },
                },
            },
        };

        var requestOptions = new RequestOptions();
        requestOptions.CustomHeaders.Add("X-Idempotency-Key", Guid.NewGuid().ToString());
        requestOptions.CustomHeaders.Add(Headers.EXPAND_RESPONSE_NODES, "gateway.reference");

        var client = new PaymentClient();
        Payment payment = await client.CreateAsync(request, requestOptions);
        Console.WriteLine($"{payment.Id} {payment.Status}");
    }
}
