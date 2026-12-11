namespace MercadoPago.Resource.Payment
{
    /// <summary>
    /// Location recorded in a <see cref="PaymentPointOfInteraction"/>.
    /// </summary>
    public class PaymentLocation
    {
        /// <summary>
        /// State or province identifier (e.g., "AR-B", "MX-DIF").
        /// </summary>
        public string StateId { get; set; }

        /// <summary>
        /// Origin of the location: "collector", "payer", "store" or "shipment".
        /// </summary>
        public string Source { get; set; }
    }
}
