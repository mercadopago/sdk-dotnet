namespace MercadoPago.Resource.Order
{
    /// <summary>Cardholder identification returned for an order payment.</summary>
    public class OrderCardholderIdentification
    {
        /// <summary>Identification document type.</summary>
        public string Type { get; set; }

        /// <summary>Identification document number.</summary>
        public string Number { get; set; }
    }
}
