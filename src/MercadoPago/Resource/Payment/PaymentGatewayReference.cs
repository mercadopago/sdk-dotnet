namespace MercadoPago.Resource.Payment
{
    /// <summary>
    /// Card-network identifiers returned in <c>expanded.gateway.reference</c> when the request
    /// sends the <c>X-Expand-Response-Nodes: gateway.reference</c> header
    /// (see <see cref="MercadoPago.Http.Headers.EXPAND_RESPONSE_NODES"/>).
    /// </summary>
    /// <remarks>
    /// Store both identifiers and resend them as
    /// <c>point_of_interaction.transaction_data.network_data</c> in the next credential-on-file charge.
    /// </remarks>
    public class PaymentGatewayReference
    {
        /// <summary>
        /// Card-network transaction identifier (transaction ID for Visa, trace ID for Mastercard).
        /// Resend it as <c>point_of_interaction.transaction_data.network_data.transaction_id</c>.
        /// </summary>
        public string NetworkTransactionId { get; set; }

        /// <summary>
        /// Mastercard Transaction Link ID. Other card networks do not return it. Resend it as
        /// <c>point_of_interaction.transaction_data.network_data.transaction_link_id</c>.
        /// </summary>
        public string NetworkTransactionLinkId { get; set; }
    }
}
