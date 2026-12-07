namespace MercadoPago.Client.Common
{
    /// <summary>
    /// Contains network-level transaction identifiers returned by card payment networks.
    /// This data is typically used for reconciliation or when referencing a prior transaction
    /// in subsequent operations (e.g., recurring payments or refunds).
    /// </summary>
    public class NetworkTransactionData
    {
        /// <summary>
        /// Transaction identifier assigned by the card network (e.g., Visa, Mastercard)
        /// for the original payment, used to link follow-up transactions to the initial one.
        /// </summary>
        public string NetworkTransactionId { get; set; }

        /// <summary>
        /// Mastercard Transaction Link ID returned in <c>expanded.gateway.reference</c>.
        /// Other card networks do not return it. Send it in the next charge of a
        /// credential-on-file chain as
        /// <see cref="MercadoPago.Client.Payment.PaymentNetworkDataRequest.TransactionLinkId"/>.
        /// </summary>
        /// <remarks>Omitted from the request body when <c>null</c>.</remarks>
        public string NetworkTransactionLinkId { get; set; }

        /// <summary>
        /// Card-network identifiers grouped in a <c>network_data</c> node.
        /// </summary>
        /// <remarks>
        /// The API does not return <c>network_data</c> inside <c>expanded.gateway.reference</c>;
        /// there the identifiers come flat in <see cref="NetworkTransactionId"/> and
        /// <see cref="NetworkTransactionLinkId"/>.
        /// </remarks>
        public MercadoPago.Resource.Payment.PaymentNetworkData NetworkData { get; set; }
    }
}
