namespace MercadoPago.Resource.Order
{
    /// <summary>Rules used to allocate a Split Payments 1:N order.</summary>
    public class OrderSplitRules
    {
        /// <summary>Allocation unit: fixed or percentage.</summary>
        public string AmountType { get; set; }
    }
}
