using System;
using System.Threading.Tasks;
using MercadoPago.Client;
using MercadoPago.Client.Payment;
using MercadoPago.Config;
using MercadoPago.Http;
using MercadoPago.Resource.Payment;

// First charge of a subscription with the cardholder present (customer-initiated, CIT).
// This transaction stores the card and starts the credential-on-file chain.
internal class CreateCredentialOnFileCitExample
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
                    FirstTransaction = true,
                    Storage = "store",
                    TransactionInitiator = "customer",
                    SubscriptionId = "SUBSCRIPTION_ID",
                    SubscriptionSequence = new PaymentSubscriptionSequenceRequest { Number = 1, Total = 12 },
                    InvoicePeriod = new PaymentInvoicePeriodRequest { Period = 1, Type = "monthly" },
                    BillingDate = "2026-01-25",
                },
            },
        };

        var requestOptions = new RequestOptions();
        requestOptions.CustomHeaders.Add("X-Idempotency-Key", Guid.NewGuid().ToString());
        // Ask the API to return the card-network identifiers in expanded.gateway.reference.
        requestOptions.CustomHeaders.Add(Headers.EXPAND_RESPONSE_NODES, "gateway.reference");

        var client = new PaymentClient();
        Payment payment = await client.CreateAsync(request, requestOptions);

        // Store these values: the payment ID is sent as reference.id and the network
        // identifiers as network_data in every following charge of this chain.
        Console.WriteLine($"payment id: {payment.Id}");
        Console.WriteLine($"network_transaction_id: {payment.Expanded?.Gateway?.Reference?.NetworkTransactionId}");
        Console.WriteLine($"network_transaction_link_id: {payment.Expanded?.Gateway?.Reference?.NetworkTransactionLinkId}");
    }
}
