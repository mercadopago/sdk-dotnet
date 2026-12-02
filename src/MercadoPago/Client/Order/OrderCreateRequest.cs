// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Client.Order
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Request payload for creating a new payment order via <c>POST /v1/orders</c>.
    /// Contains all the information needed to define an order: type, amounts, transactions,
    /// payer details, line items, configuration, and shipping.
    /// </summary>
    /// <remarks>
    /// Check the parameters
    /// <a href="https://www.mercadopago.com/developers/en/reference/online-payments/checkout-api/create-order/post/">here</a>.
    /// </remarks>
    /// <seealso cref="OrderClient.Create(OrderCreateRequest, RequestOptions)"/>
    /// <seealso cref="OrderClient.CreateAsync(OrderCreateRequest, RequestOptions, System.Threading.CancellationToken)"/>
    public class OrderCreateRequest : IdempotentRequest
    {
        /// <summary>
        /// Order type identifier. Determines the processing flow (e.g., "online" for e-commerce transactions).
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Unique external reference that you can use to synchronize this order with your own payment system.
        /// </summary>
        public string ExternalReference { get; set; }

        /// <summary>
        /// Total monetary amount of the order, expressed as a decimal string (e.g., "100.50").
        /// </summary>
        public string TotalAmount { get; set; }

        /// <summary>
        /// ISO 4217 currency code for the order (e.g., "BRL", "ARS", "MXN").
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Determines when online payment funds are captured. Omit to use the API default.
        /// Leave unset for Point and QR orders, which do not accept this property.
        /// Use "manual" to authorize first and capture later via <see cref="OrderClient.Capture(string, RequestOptions)"/>.
        /// </summary>
        [JsonProperty("capture_mode")]
        public string CaptureMode { get; set; }

        /// <summary>
        /// Configures the order processing mode.
        /// </summary>
        /// <remarks>
        /// Supported values:
        /// - "manual": Requires explicit processing using POST /v1/orders/{order_id}/process.
        /// - "automatic": Processes the order immediately.
        /// </remarks>
        public string ProcessingMode { get; set; }

        /// <summary>
        /// Human-readable description of the order, shown to the payer during checkout.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Marketplace identifier indicating the origin of the payment when operating as a marketplace.
        /// </summary>
        public string Marketplace { get; set; }

        /// <summary>
        /// Fee amount collected by a marketplace or MercadoPago application, expressed as a decimal string.
        /// </summary>
        public string MarketplaceFee { get; set; }

        /// <summary>
        /// Expiration time for the order in ISO 8601 format. After this time the order can no longer be processed.
        /// </summary>
        public string ExpirationTime { get; set; }

        /// <summary>
        /// Date and time (ISO 8601) from which the checkout becomes available to the payer.
        /// </summary>
        public string CheckoutAvailableAt { get; set; }

        /// <summary>
        /// Transaction information containing the list of payments associated with the order.
        /// </summary>
        /// <seealso cref="OrderTransactionRequest"/>
        public OrderTransactionRequest Transactions { get; set; }

        /// <summary>
        /// Payer details including name, email, identification, phone, and address.
        /// </summary>
        /// <seealso cref="OrderPayerRequest"/>
        public OrderPayerRequest Payer { get; set; }

        /// <summary>
        /// List of line items (products or services) included in the order.
        /// </summary>
        /// <seealso cref="OrderItemsRequest"/>
        public IList<OrderItemsRequest> Items { get; set; }

        /// <summary>
        /// Order-level configuration for payment method restrictions and online checkout behavior.
        /// </summary>
        /// <seealso cref="OrderConfigRequest"/>
        public OrderConfigRequest Config { get; set; }

        /// <summary>
        /// Payment-method discounts for a QR order creation request.
        /// </summary>
        /// <seealso cref="OrderDiscountsRequest"/>
        [JsonProperty("discounts")]
        public OrderDiscountsRequest Discounts { get; set; }

        /// <summary>
        /// Shipping information for the order, including the delivery address.
        /// </summary>
        /// <seealso cref="OrderShipmentRequest"/>
        public OrderShipmentRequest Shipment { get; set; }

        /// <summary>
        /// Typed additional metadata to attach to the order for fraud analysis and risk scoring.
        /// Contains payer behaviour signals and shipment preferences using the dotted-key convention
        /// required by the Orders API.
        /// </summary>
        /// <seealso cref="OrderAdditionalInfoRequest"/>
        public OrderAdditionalInfoRequest AdditionalInfo { get; set; }

        /// <summary>
        /// Integration metadata identifying the integrator, platform, corporation, and sponsor.
        /// </summary>
        /// <seealso cref="OrderIntegrationDataRequest"/>
        public OrderIntegrationDataRequest IntegrationData { get; set; }

        /// <summary>
        /// Receivers and assigned amounts for a Split Payments 1:N order.
        /// </summary>
        [JsonProperty("splits")]
        public IList<OrderSplitRequest> Splits { get; set; }

        /// <summary>Taxes for order types and sites that support them.</summary>
        public IList<OrderTaxRequest> Taxes { get; set; }
    }

    /// <summary>
    /// Receiver allocation in a Split Payments 1:N order creation request.
    /// </summary>
    public class OrderSplitRequest
    {
        /// <summary>
        /// Required API identifier: the owner's user ID or a partner's consent UUID.
        /// </summary>
        [JsonProperty("receiver_id")]
        public string ReceiverId { get; set; }

        /// <summary>
        /// Required API role: owner or partner.
        /// </summary>
        [JsonProperty("receiver_type")]
        public string ReceiverType { get; set; }

        /// <summary>
        /// Required allocation as a string: money for fixed rules or an integer percentage.
        /// </summary>
        [JsonProperty("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// Description of this split portion.
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }
    }

    /// <summary>
    /// QR Code settings for a payment order creation request.
    /// </summary>
    public class OrderQrConfigRequest
    {
        /// <summary>
        /// External identifier of the point of sale where the QR order is created.
        /// </summary>
        [JsonProperty("external_pos_id")]
        public string ExternalPosId { get; set; }

        /// <summary>
        /// QR Code mode (for example, dynamic or hybrid).
        /// </summary>
        [JsonProperty("mode")]
        public string Mode { get; set; }
    }

    /// <summary>
    /// Payment-method-specific discounts for a QR order creation request.
    /// </summary>
    public class OrderDiscountsRequest
    {
        /// <summary>
        /// Discount entries grouped by payment method type.
        /// </summary>
        [JsonProperty("payment_methods")]
        public IList<OrderDiscountPaymentMethodRequest> PaymentMethods { get; set; }
    }

    /// <summary>
    /// Adjusted order total for a particular QR payment method type.
    /// </summary>
    public class OrderDiscountPaymentMethodRequest
    {
        /// <summary>
        /// Payment method type eligible for the discounted total.
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// New total amount after the discount, expressed as a decimal string.
        /// </summary>
        [JsonProperty("new_total_amount")]
        public string NewTotalAmount { get; set; }
    }
}
