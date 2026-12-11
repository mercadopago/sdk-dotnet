namespace MercadoPago.Tests.Http
{
    using MercadoPago.Http;
    using Xunit;

    public class HeadersTest
    {
        [Fact]
        public void ExpandResponseNodes_IsDocumentedHeaderName()
        {
            Assert.Equal("X-Expand-Response-Nodes", Headers.EXPAND_RESPONSE_NODES);
        }

        [Fact]
        public void ExpandRespondeNodes_KeepsLegacyValueForCompatibility()
        {
#pragma warning disable CS0618 // Legacy constant kept on purpose for 3.8.0 users.
            Assert.Equal("X-Expand-Responde-Nodes", Headers.EXPAND_RESPONDE_NODES);
#pragma warning restore CS0618
        }
    }
}
