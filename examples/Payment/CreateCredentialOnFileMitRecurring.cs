using System;
using System.Threading.Tasks;
using MercadoPago.Client;
using MercadoPago.Client.Payment;
using MercadoPago.Config;
using MercadoPago.Http;
using MercadoPago.Resource.Payment;

// Subsequent subscription charge on a fixed schedule, initiated by the merchant (MIT).
// Send the identifiers stored from the transaction that started the chain.
internal class CreateCredentialOnFileMitRecurringExample
{
    private static async Task Main(string[] args)
    {
        MercadoPagoConfig.AccessToken = "YOUR_ACCESS_TOKEN";

        var request = new PaymentCreateRequest
        {
            TransactionAmount = 100,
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
                SubType = "recurring",
                // Optional: send only when your tax classification depends on the payment's state or province.
                // Location = new PaymentLocationRequest { StateId = "AR-B", Source = "collector" },
                TransactionData = new PaymentTransactionDataRequest
                {
                    FirstTransaction = false,
                    Storage = "stored",
                    TransactionInitiator = "merchant",
                    // Values from Payment.Expanded.Gateway.Reference of the reference transaction.
                    NetworkData = new PaymentNetworkDataRequest
                    {
                        TransactionId = "NETWORK_TRANSACTION_ID",
                        TransactionLinkId = "NETWORK_TRANSACTION_LINK_ID", // Mastercard only
                    },
                    SubscriptionId = "SUBSCRIPTION_ID",
                    SubscriptionSequence = new PaymentSubscriptionSequenceRequest { Number = 2, Total = 12 },
                    InvoicePeriod = new PaymentInvoicePeriodRequest { Period = 1, Type = "monthly" },
                    BillingDate = "2026-02-25",
                    // ID of the first CIT payment of the chain.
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
