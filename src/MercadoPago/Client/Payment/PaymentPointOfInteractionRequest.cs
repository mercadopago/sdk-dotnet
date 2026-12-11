using MercadoPago.Client.Common;

namespace MercadoPago.Client.Payment
{
    /// <summary>
    /// Point of interaction information for a <see cref="PaymentCreateRequest"/>.
    /// Describes the context in which the payment originates, such as a physical POS terminal,
    /// an online checkout, or a subscription-based flow.
    /// </summary>
    public class PaymentPointOfInteractionRequest
    {
        /// <summary>
        /// Identifier of the linked resource or integration (e.g., a subscription or agreement ID).
        /// </summary>
        public string LinkedTo { get; set; }

        /// <summary>
        /// Type of the point of interaction (e.g., "PSP_TRANSFER", "CHECKOUT", "CREDENTIAL_ON_FILE").
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Sub-type providing further detail about the interaction channel
        /// (e.g., a specific POS terminal type or checkout variant).
        /// </summary>
        public string SubType { get; set; }

        /// <summary>
        /// Transaction data associated with this point of interaction, including
        /// subscription sequence, invoice period, and billing details.
        /// </summary>
        /// <seealso cref="PaymentTransactionDataRequest"/>
        public PaymentTransactionDataRequest TransactionData { get; set; }

        /// <summary>
        /// Optional location of the payment (state or province and its source).
        /// When <c>null</c>, the field is not sent.
        /// </summary>
        /// <seealso cref="PaymentLocationRequest"/>
        public PaymentLocationRequest Location { get; set; }

    }
}
