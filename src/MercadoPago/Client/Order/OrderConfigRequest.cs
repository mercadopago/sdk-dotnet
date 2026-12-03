// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Client.Order
{
    /// <summary>
    /// Top-level configuration for a payment order, grouping payment method restrictions
    /// and online checkout behavior settings.
    /// </summary>
    /// <seealso cref="OrderCreateRequest"/>
    /// <seealso cref="OrderPaymentMethodConfigRequest"/>
    /// <seealso cref="OrderOnlineConfigRequest"/>
    public class OrderConfigRequest
    {
        /// <summary>Allocation rules for a Split Payments 1:N order.</summary>
        public OrderSplitRulesRequest SplitRules { get; set; }

        /// <summary>Point terminal and receipt configuration.</summary>
        public OrderPointConfigRequest Point { get; set; }

        /// <summary>Geographic configuration for the order.</summary>
        public OrderLocationRequest Location { get; set; }

        /// <summary>
        /// Text shown on the payer's credit card statement.
        /// </summary>
        public string StatementDescriptor { get; set; }

        /// <summary>
        /// Default offline payment expiration duration in ISO 8601 duration format.
        /// </summary>
        public string DefaultPaymentDueDate { get; set; }

        /// <summary>
        /// Payment method restrictions and defaults, such as excluded methods, maximum
        /// installments, and the default payment method.
        /// </summary>
        public OrderPaymentMethodConfigRequest PaymentMethod { get; set; }

        /// <summary>
        /// Configuration specific to the online checkout flow, including redirect URLs,
        /// differential pricing, and 3-D Secure settings.
        /// </summary>
        public OrderOnlineConfigRequest Online { get; set; }

        /// <summary>
        /// QR Code configuration for the order, including the POS identifier and QR mode.
        /// </summary>
        /// <seealso cref="OrderQrConfigRequest"/>
        [Newtonsoft.Json.JsonProperty("qr")]
        public OrderQrConfigRequest Qr { get; set; }
    }
}
