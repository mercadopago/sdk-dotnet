namespace MercadoPago.Resource.Order
{
    /// <summary>Point configuration returned for an order.</summary>
    public class OrderPointConfig
    {
        /// <summary>Identifier of the terminal receiving the order.</summary>
        public string TerminalId { get; set; }

        /// <summary>Receipt printing mode.</summary>
        public string PrintOnTerminal { get; set; }
    }
}
