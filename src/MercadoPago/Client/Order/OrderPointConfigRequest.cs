namespace MercadoPago.Client.Order
{
    /// <summary>Point configuration when creating an order.</summary>
    public class OrderPointConfigRequest
    {
        /// <summary>Identifier of the terminal receiving the order.</summary>
        public string TerminalId { get; set; }

        /// <summary>Receipt printing mode, such as no_ticket.</summary>
        public string PrintOnTerminal { get; set; }
    }
}
