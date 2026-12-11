namespace MercadoPago.Client.Payment
{
    /// <summary>
    /// Location of a <see cref="PaymentPointOfInteractionRequest"/>. Optional; sellers send it when
    /// their tax classification depends on the province or state of the payment.
    /// </summary>
    public class PaymentLocationRequest
    {
        /// <summary>
        /// State or province identifier valid for the payment's site (e.g., "AR-B", "MX-DIF").
        /// The API validates the value.
        /// </summary>
        public string StateId { get; set; }

        /// <summary>
        /// Origin of the location: "collector", "payer", "store" or "shipment".
        /// </summary>
        public string Source { get; set; }
    }
}
