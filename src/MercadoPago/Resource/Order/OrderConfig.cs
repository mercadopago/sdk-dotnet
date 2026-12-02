// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Resource.Order
{
    /// <summary>
    /// Order-level configuration returned by the API, grouping payment method rules and online checkout behavior.
    /// </summary>
    /// <seealso cref="Order"/>
    public class OrderConfig
    {
        /// <summary>Rules used to allocate the order among split participants.</summary>
        public OrderSplitRules SplitRules { get; set; }

        /// <summary>Point terminal and receipt configuration returned by the API.</summary>
        public OrderPointConfig Point { get; set; }

        /// <summary>QR point of sale and mode returned by the API.</summary>
        public OrderQrConfig Qr { get; set; }

        /// <summary>Geographic configuration returned by the API.</summary>
        public OrderLocation Location { get; set; }

        /// <summary>
        /// Text shown on the payer's credit card statement.
        /// </summary>
        public string StatementDescriptor { get; set; }

        /// <summary>
        /// Default offline payment expiration duration in ISO 8601 duration format.
        /// </summary>
        public string DefaultPaymentDueDate { get; set; }

        /// <summary>
        /// Configuration specific to the online checkout flow.
        /// </summary>
        /// <seealso cref="OrderOnlineConfig"/>
        public OrderOnlineConfig Online { get; set; }

        /// <summary>
        /// Payment method constraints configured for this order.
        /// </summary>
        /// <seealso cref="OrderPaymentMethodConfig"/>
        public OrderPaymentMethodConfig PaymentMethod { get; set; }
    }
}
