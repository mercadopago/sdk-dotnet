namespace MercadoPago.Resource.Payment
{
    using MercadoPago.Client.Common;

    /// <summary>
    /// Card-network identifiers returned in <c>expanded.gateway.reference</c> when the request
    /// sends the <c>X-Expand-Response-Nodes: gateway.reference</c> header
    /// (see <see cref="MercadoPago.Http.Headers.EXPAND_RESPONSE_NODES"/>).
    /// </summary>
    /// <remarks>
    /// Store <see cref="NetworkTransactionData.NetworkTransactionId"/> and
    /// <see cref="NetworkTransactionLinkId"/> and resend them as
    /// <c>point_of_interaction.transaction_data.network_data</c> in the next credential-on-file charge.
    /// The API does not return <c>network_data</c> inside this node.
    /// </remarks>
    public class PaymentGatewayReference : NetworkTransactionData
    {
        /// <summary>
        /// Mastercard Transaction Link ID. Other card networks do not return it. Resend it as
        /// <c>point_of_interaction.transaction_data.network_data.transaction_link_id</c>.
        /// </summary>
        public string NetworkTransactionLinkId { get; set; }
    }
}
