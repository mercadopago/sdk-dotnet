namespace MercadoPago.Resource.Order
{
    /// <summary>Participant allocation returned for a Split Payments 1:N order.</summary>
    public class OrderSplit
    {
        /// <summary>Owner user ID or partner consent UUID.</summary>
        public string ReceiverId { get; set; }

        /// <summary>Participant role: owner or partner.</summary>
        public string ReceiverType { get; set; }

        /// <summary>Assigned value in the unit specified by the order's split rules.</summary>
        public string Amount { get; set; }

        /// <summary>Description of the participant's allocation.</summary>
        public string Description { get; set; }
    }
}
