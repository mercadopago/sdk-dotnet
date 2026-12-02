namespace MercadoPago.Client.Order
{
    /// <summary>Tax information for an order type and site that supports taxes.</summary>
    public class OrderTaxRequest
    {
        /// <summary>Fiscal condition of the payer.</summary>
        public string PayerCondition { get; set; }

        /// <summary>Tax type identifier.</summary>
        public string Type { get; set; }

        /// <summary>Tax value as a decimal string.</summary>
        public string Value { get; set; }
    }
}
