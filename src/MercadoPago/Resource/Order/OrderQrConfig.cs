namespace MercadoPago.Resource.Order
{
    /// <summary>QR configuration returned for an order.</summary>
    public class OrderQrConfig
    {
        /// <summary>External identifier of the point of sale.</summary>
        public string ExternalPosId { get; set; }

        /// <summary>QR mode, such as dynamic or hybrid.</summary>
        public string Mode { get; set; }
    }
}
