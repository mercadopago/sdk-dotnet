// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Client.Order
{
    using System.Collections.Generic;

    /// <summary>
    /// Request payload for adding a transaction to an existing order via
    /// <c>POST /v1/orders/{id}/transactions</c>. A transaction groups one or more
    /// individual payments that together fulfil the order amount.
    /// </summary>
    /// <seealso cref="OrderCreateRequest"/>
    /// <seealso cref="OrderTransactionClient.Create(string, OrderTransactionRequest, RequestOptions)"/>
    /// <seealso cref="OrderPaymentRequest"/>
    public class OrderTransactionRequest : IdempotentRequest
    {
        /// <summary>
        /// List of payments that compose this transaction. Each payment specifies an amount,
        /// payment method, and optional recurring-payment configuration.
        /// </summary>
        /// <seealso cref="OrderPaymentRequest"/>
        public IList<OrderPaymentRequest> Payments { get; set; }

        /// <summary>
        /// Cash-out transactions requested for a QR order. Omitted when not specified.
        /// </summary>
        /// <seealso cref="OrderCashOutRequest"/>
        [Newtonsoft.Json.JsonProperty("cash_outs")]
        public IList<OrderCashOutRequest> CashOuts { get; set; }
    }

    /// <summary>
    /// Cash-out transaction in a QR order creation request.
    /// </summary>
    public class OrderCashOutRequest
    {
        /// <summary>Cash-out amount expressed as a decimal string.</summary>
        [Newtonsoft.Json.JsonProperty("amount")]
        public string Amount { get; set; }

        /// <summary>Additional information specific to the cash-out transaction.</summary>
        [Newtonsoft.Json.JsonProperty("additional_info")]
        public OrderCashOutAdditionalInfoRequest AdditionalInfo { get; set; }
    }

    /// <summary>
    /// Additional cash-out information supplied when creating a QR order.
    /// </summary>
    public class OrderCashOutAdditionalInfoRequest
    {
        /// <summary>Type of agency processing the transaction.</summary>
        [Newtonsoft.Json.JsonProperty("agency_type")]
        public string AgencyType { get; set; }

        /// <summary>Bank service code associated with the transaction.</summary>
        [Newtonsoft.Json.JsonProperty("bank_service_code")]
        public string BankServiceCode { get; set; }

        /// <summary>Identifier of the cashier performing the transaction.</summary>
        [Newtonsoft.Json.JsonProperty("external_cashier_id")]
        public long? ExternalCashierId { get; set; }

        /// <summary>Whether the cash-out amount is fixed by the seller.</summary>
        [Newtonsoft.Json.JsonProperty("fixed_amount")]
        public bool? FixedAmount { get; set; }
    }

}
