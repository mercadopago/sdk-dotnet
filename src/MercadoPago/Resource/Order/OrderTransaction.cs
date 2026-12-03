// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Resource.Order
{
    using System.Collections.Generic;
    using MercadoPago.Http;

    /// <summary>
    /// Represents the transaction container within an <see cref="Order"/>, grouping all payment attempts,
    /// refunds, and chargebacks associated with the order.
    /// </summary>
    public class OrderTransaction : IResource
    {
        /// <summary>
        /// List of <see cref="OrderPayment"/> records representing each payment attempt made against this order.
        /// </summary>
        public IList<OrderPayment> Payments { get; set; }

        /// <summary>
        /// Cash-out transactions returned for a QR order, independently of payment transactions.
        /// </summary>
        /// <seealso cref="OrderCashOut"/>
        [Newtonsoft.Json.JsonProperty("cash_outs")]
        public IList<OrderCashOut> CashOuts { get; set; }

        /// <summary>
        /// List of <see cref="OrderRefundItem"/> records representing partial or full refunds issued for this order.
        /// </summary>
        public IList<OrderRefundItem> Refunds { get; set; }

        /// <summary>
        /// List of <see cref="OrderChargeback"/> records representing disputes initiated by the payer's financial institution.
        /// </summary>
        public IList<OrderChargeback> Chargebacks { get; set; }

        /// <summary>
        /// Raw HTTP response returned by the MercadoPago API for this request.
        /// </summary>
        public MercadoPagoResponse ApiResponse { get; set; }

    }

    /// <summary>
    /// Cash-out transaction returned for a QR order.
    /// </summary>
    public class OrderCashOut
    {
        /// <summary>Cash-out transaction identifier.</summary>
        public string Id { get; set; }

        /// <summary>External reference for the cash-out transaction.</summary>
        public string ReferenceId { get; set; }

        /// <summary>Current cash-out status.</summary>
        public string Status { get; set; }

        /// <summary>Details of the cash-out status.</summary>
        public string StatusDetail { get; set; }

        /// <summary>Cash-out amount expressed as a decimal string.</summary>
        [Newtonsoft.Json.JsonProperty("amount")]
        public string Amount { get; set; }

        /// <summary>Additional information returned for the cash-out transaction.</summary>
        [Newtonsoft.Json.JsonProperty("additional_info")]
        public OrderCashOutAdditionalInfo AdditionalInfo { get; set; }
    }

    /// <summary>
    /// Additional information returned for a QR cash-out transaction.
    /// </summary>
    public class OrderCashOutAdditionalInfo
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

        /// <summary>Whether the cash-out amount is fixed.</summary>
        [Newtonsoft.Json.JsonProperty("fixed_amount")]
        public bool? FixedAmount { get; set; }
    }
}
