namespace MercadoPago.Client.Order
{
    /// <summary>Rules used to allocate a Split Payments 1:N order.</summary>
    public class OrderSplitRulesRequest
    {
        /// <summary>Allocation unit: fixed monetary amounts or integer percentage values.</summary>
        public string AmountType { get; set; }
    }
}
