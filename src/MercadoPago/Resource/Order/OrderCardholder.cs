namespace MercadoPago.Resource.Order
{
    /// <summary>Cardholder information returned for an order payment.</summary>
    public class OrderCardholder
    {
        /// <summary>Cardholder name.</summary>
        public string Name { get; set; }

        /// <summary>Cardholder identification.</summary>
        public OrderCardholderIdentification Identification { get; set; }
    }
}
