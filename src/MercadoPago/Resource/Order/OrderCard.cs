namespace MercadoPago.Resource.Order
{
    /// <summary>Card information returned for an order payment.</summary>
    public class OrderCard
    {
        /// <summary>Card identifier.</summary>
        public string Id { get; set; }

        /// <summary>First six digits returned for the card.</summary>
        public string FirstSixDigits { get; set; }

        /// <summary>Last four digits returned for the card.</summary>
        public string LastFourDigits { get; set; }

        /// <summary>Card expiration month.</summary>
        public int? ExpirationMonth { get; set; }

        /// <summary>Card expiration year.</summary>
        public int? ExpirationYear { get; set; }

        /// <summary>Cardholder details.</summary>
        public OrderCardholder Cardholder { get; set; }
    }
}
