// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Client.Order
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Identifies a single transaction within an order refund request and the amount to refund.
    /// Used inside <see cref="OrderRefundPaymentRequest"/> to perform full or partial refunds
    /// on individual transactions.
    /// </summary>
    /// <seealso cref="OrderRefundPaymentRequest"/>
    public class OrderRefundTransactionRequest
    {
        /// <summary>
        /// Unique identifier of the transaction to refund.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Amount to refund for this transaction, expressed as a decimal string (e.g., "50.00").
        /// If omitted, the full transaction amount is refunded.
        /// </summary>
        [JsonProperty("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// Split participants to refund when a split refund is requested.
        /// </summary>
        public IList<OrderRefundSplitRequest> Splits { get; set; }

    }

    /// <summary>
    /// Split participant and optional amount for a split refund.
    /// </summary>
    public class OrderRefundSplitRequest
    {
        /// <summary>
        /// Amount to refund to this participant, expressed as a decimal string.
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// Numeric user ID for a Checkout Pro split participant.
        /// </summary>
        [JsonProperty("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// Receiver ID for a Split 1:N participant.
        /// </summary>
        [JsonProperty("receiver_id")]
        public string ReceiverId { get; set; }
    }

}
