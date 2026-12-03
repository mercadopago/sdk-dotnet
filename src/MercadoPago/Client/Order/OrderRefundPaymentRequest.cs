// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Client.Order
{
    using System.Collections.Generic;

    /// <summary>
    /// Request payload for refunding an order via <c>POST /v1/orders/{id}/refund</c>.
    /// Use transactions for ordinary refunds or root splits for participant refunds;
    /// do not combine both collections in one request.
    /// When sent without a body, a full refund of the entire order is performed.
    /// </summary>
    /// <seealso cref="OrderRefundClient.Refund(string, OrderRefundPaymentRequest, RequestOptions)"/>
    /// <seealso cref="OrderRefundTransactionRequest"/>
    public class OrderRefundPaymentRequest
    {
        /// <summary>
        /// List of transactions to refund. Each entry identifies a transaction and,
        /// optionally, the amount to refund for partial refunds.
        /// </summary>
        /// <seealso cref="OrderRefundTransactionRequest"/>
        public IList<OrderRefundTransactionRequest> Transactions { get; set; }

        /// <summary>
        /// Participants to refund. Split 1:N uses receiver_id; Checkout Pro uses numeric
        /// user_id. Amount is monetary, even for orders allocated by percentage.
        /// Omit amount to refund the participant's remaining balance.
        /// </summary>
        public IList<OrderRefundSplitRequest> Splits { get; set; }
    }

    /// <summary>
    /// A transaction and amount for a partial order refund.
    /// </summary>
    public class OrderPartialRefundTransactionRequest : OrderRefundTransactionRequest
    {
        /// <summary>
        /// Identifier of the payment transaction to refund.
        /// </summary>
        public new string Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        /// <summary>
        /// Amount to refund, expressed as a decimal string.
        /// </summary>
        public new string Amount
        {
            get => base.Amount;
            set => base.Amount = value;
        }
    }

}
