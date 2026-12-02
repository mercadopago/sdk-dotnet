namespace MercadoPago.Client.Order
{
    /// <summary>Geographic configuration when creating an order.</summary>
    public class OrderLocationRequest
    {
        /// <summary>State or province identifier valid for the order's site.</summary>
        public string StateId { get; set; }
    }
}
