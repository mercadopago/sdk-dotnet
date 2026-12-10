namespace MercadoPago.Resource.Payment
{
    using MercadoPago.Client.Common;

    /// <summary>
    /// Expanded payment data containing additional gateway-level details
    /// returned when the payment is processed in gateway mode.
    /// </summary>
    public class PaymentExpandedData
    {
        /// <summary>
        /// Gateway-specific data including network transaction references
        /// used for recurring and subsequent transactions.
        /// </summary>
        /// <seealso cref="PaymentGatewayData"/>
        public PaymentGatewayData Gateway { get; set; }
    }

    /// <summary>
    /// Gateway-level data containing network transaction references
    /// for payments processed in gateway mode.
    /// </summary>
    public class PaymentGatewayData
    {
        /// <summary>
        /// Network transaction reference data from the payment processor,
        /// typically used for recurring or merchant-initiated transactions.
        /// </summary>
        /// <remarks>
        /// Returned when the request sends the <c>X-Expand-Response-Nodes: gateway.reference</c>
        /// header (see <see cref="MercadoPago.Http.Headers.EXPAND_RESPONSE_NODES"/>). Store
        /// <see cref="PaymentGatewayReference.NetworkTransactionId"/> and
        /// <see cref="PaymentGatewayReference.NetworkTransactionLinkId"/> and resend them as
        /// <c>point_of_interaction.transaction_data.network_data</c> in the next charge.
        /// </remarks>
        public PaymentGatewayReference Reference { get; set; }
    }
}