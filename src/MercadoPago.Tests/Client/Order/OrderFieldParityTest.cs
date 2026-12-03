using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MercadoPago.Client;
using MercadoPago.Client.Order;
using MercadoPago.Http;
using MercadoPago.Serialization;
using Newtonsoft.Json.Linq;
using Xunit;

namespace MercadoPago.Tests.Client.Order
{
    public class OrderFieldParityTest
    {
        [Fact]
        public async Task Create_SerializesSplitRulesAndOptionalFields()
        {
            var transport = new RecordingClient("{\"id\":\"order\"}");
            var client = new OrderClient(transport, new DefaultSerializer());
            // Contract fixture: these optional fields belong to different order types.
            var request = new OrderCreateRequest
            {
                Type = "online",
                Config = new OrderConfigRequest
                {
                    SplitRules = new OrderSplitRulesRequest { AmountType = "fixed" },
                    Point = new OrderPointConfigRequest { TerminalId = "terminal", PrintOnTerminal = "no_ticket" },
                    Location = new OrderLocationRequest { StateId = "AR-B" },
                    Qr = new OrderQrConfigRequest { ExternalPosId = "pos", Mode = "dynamic" }
                },
                Splits = new List<OrderSplitRequest>
                {
                    new OrderSplitRequest { ReceiverId = "owner", ReceiverType = "owner", Amount = "350.00" },
                    new OrderSplitRequest { ReceiverId = "partner", ReceiverType = "partner", Amount = "150.00", Description = "Partner" }
                },
                Taxes = new List<OrderTaxRequest>
                {
                    new OrderTaxRequest { PayerCondition = "taxable", Type = "IVA", Value = "10.00" }
                },
                Items = new List<OrderItemsRequest>
                {
                    new OrderItemsRequest
                    {
                        Title = "Item", UnitMeasure = "unit",
                        ExternalCategories = new List<OrderExternalCategoryRequest> { new OrderExternalCategoryRequest { Id = "food" } }
                    }
                }
            };

            await client.CreateAsync(request, Options());

            var expected = JObject.Parse(@"{
                'type':'online',
                'config':{
                    'split_rules':{'amount_type':'fixed'},
                    'point':{'terminal_id':'terminal','print_on_terminal':'no_ticket'},
                    'location':{'state_id':'AR-B'},
                    'qr':{'external_pos_id':'pos','mode':'dynamic'}
                },
                'splits':[
                    {'receiver_id':'owner','receiver_type':'owner','amount':'350.00'},
                    {'receiver_id':'partner','receiver_type':'partner','amount':'150.00','description':'Partner'}
                ],
                'taxes':[{'payer_condition':'taxable','type':'IVA','value':'10.00'}],
                'items':[{'title':'Item','unit_measure':'unit','external_categories':[{'id':'food'}]}]
            }");
            Assert.True(JToken.DeepEquals(expected, JObject.Parse(transport.Request.Content)));
        }

        [Theory]
        [InlineData("online")]
        [InlineData("qr")]
        [InlineData("point")]
        public async Task Create_LeavesCaptureModeAndSplitFieldsAbsentUnlessSet(string type)
        {
            var transport = new RecordingClient("{\"id\":\"order\"}");
            var client = new OrderClient(transport, new DefaultSerializer());
            var request = new OrderCreateRequest { Type = type, TotalAmount = "50.00" };

            await client.CreateAsync(request, Options());

            Assert.True(JToken.DeepEquals(JObject.Parse("{'type':'" + type + "','total_amount':'50.00'}"), JObject.Parse(transport.Request.Content)));
        }

        [Fact]
        public async Task Get_PreservesAllocationPaymentCardAndConfigurationFields()
        {
            var transport = new RecordingClient(@"{
                'id':'order',
                'splits':[{'receiver_id':'owner','receiver_type':'owner','amount':'50.00','description':'Owner'}],
                'config':{
                    'split_rules':{'amount_type':'fixed'},
                    'point':{'terminal_id':'terminal','print_on_terminal':'no_ticket'},
                    'qr':{'external_pos_id':'pos','mode':'dynamic'},
                    'location':{'state_id':'AR-B'},
                    'online':{'transaction_security':{'validation':'on_fraud_risk','liability_shift':'required'}}
                },
                'shipment':{'address':{'country':'AR'}},
                'items':[{'external_code':'item','unit_measure':'unit'}],
                'transactions':{
                    'cash_outs':[{'id':'cash','reference_id':'reference','amount':'25.00','status':'processed','status_detail':'accredited'}],
                    'payments':[{
                        'confirmed_amount':'50.00','authorization_code':'123','tip_amount':'5.00','taxes_amount':'10.00',
                        'payment_method':{'installment_amount':'25.00'},
                        'card':{
                            'id':'card','first_six_digits':'123456','last_four_digits':'7890',
                            'expiration_month':11,'expiration_year':2030,
                            'cardholder':{'name':'Test','identification':{'type':'DNI','number':'12345678'}}
                        }
                    }]
                }
            }");
            var client = new OrderClient(transport, new DefaultSerializer());

            var order = await client.GetAsync("order", Options());

            var split = Assert.Single(order.Splits);
            Assert.Equal("owner", split.ReceiverId);
            Assert.Equal("owner", split.ReceiverType);
            Assert.Equal("50.00", split.Amount);
            Assert.Equal("Owner", split.Description);
            Assert.Equal("fixed", order.Config.SplitRules.AmountType);
            Assert.Equal("terminal", order.Config.Point.TerminalId);
            Assert.Equal("no_ticket", order.Config.Point.PrintOnTerminal);
            Assert.Equal("pos", order.Config.Qr.ExternalPosId);
            Assert.Equal("dynamic", order.Config.Qr.Mode);
            Assert.Equal("AR-B", order.Config.Location.StateId);
            Assert.Equal("on_fraud_risk", order.Config.Online.TransactionSecurity.Validation);
            Assert.Equal("required", order.Config.Online.TransactionSecurity.LiabilityShift);
            Assert.Equal("AR", order.Shipment.Address.Country);
            Assert.Equal("item", Assert.Single(order.Items).ExternalCode);
            var payment = Assert.Single(order.Transactions.Payments);
            Assert.Equal("50.00", payment.ConfirmedAmount);
            Assert.Equal("123", payment.AuthorizationCode);
            Assert.Equal("5.00", payment.TipAmount);
            Assert.Equal("10.00", payment.TaxesAmount);
            Assert.Equal("25.00", payment.PaymentMethod.InstallmentAmount);
            Assert.Equal("card", payment.Card.Id);
            Assert.Equal("123456", payment.Card.FirstSixDigits);
            Assert.Equal("7890", payment.Card.LastFourDigits);
            Assert.Equal(11, payment.Card.ExpirationMonth);
            Assert.Equal(2030, payment.Card.ExpirationYear);
            Assert.Equal("Test", payment.Card.Cardholder.Name);
            Assert.Equal("DNI", payment.Card.Cardholder.Identification.Type);
            Assert.Equal("12345678", payment.Card.Cardholder.Identification.Number);
            var cash = Assert.Single(order.Transactions.CashOuts);
            Assert.Equal("cash", cash.Id);
            Assert.Equal("reference", cash.ReferenceId);
            Assert.Equal("processed", cash.Status);
            Assert.Equal("accredited", cash.StatusDetail);
        }

        [Fact]
        public async Task Refund_OmittingRequestSendsNoBody()
        {
            var transport = new RecordingClient("{\"id\":\"order\"}");
            var client = new OrderClient(transport, new DefaultSerializer());

            await client.RefundAsync("order", requestOptions: Options());

            Assert.Null(transport.Request.Content);
            Assert.EndsWith("/v1/orders/order/refund", transport.Request.Url);
        }

        [Fact]
        public async Task CreateEvent_CancellationReachesPendingHttpRequest()
        {
            using (var handler = new PendingHandler())
            using (var http = new HttpClient(handler))
            using (var source = new CancellationTokenSource())
            {
                var client = new OrderClient(new DefaultHttpClient(http), new DefaultSerializer());
                var task = client.CreateEventAsync("order", new OrderEventRequest { Status = "canceled" }, Options(), source.Token);
                await handler.Started.Task;

                source.Cancel();

                var error = await Assert.ThrowsAsync<MercadoPago.Error.MercadoPagoException>(() => task);
                Assert.IsAssignableFrom<OperationCanceledException>(error.InnerException);
                Assert.True(handler.Token.IsCancellationRequested);
            }
        }

        private static RequestOptions Options()
        {
            var options = new RequestOptions { AccessToken = "offline-token", RetryStrategy = new DefaultRetryStrategy(0) };
            options.CustomHeaders.Add("X-Idempotency-Key", "contract-test");
            return options;
        }

        private sealed class RecordingClient : IHttpClient
        {
            private readonly string response;
            public RecordingClient(string response) { this.response = response; }
            public MercadoPagoRequest Request { get; private set; }
            public Task<MercadoPagoResponse> SendAsync(MercadoPagoRequest request, IRetryStrategy retryStrategy, CancellationToken cancellationToken)
            {
                Request = request;
                return Task.FromResult(new MercadoPagoResponse(200, new Dictionary<string, string>(), response));
            }
        }

        private sealed class PendingHandler : HttpMessageHandler
        {
            public TaskCompletionSource<bool> Started { get; } = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            public CancellationToken Token { get; private set; }
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Token = cancellationToken;
                Started.TrySetResult(true);
                await Task.Delay(Timeout.Infinite, cancellationToken);
                return new HttpResponseMessage(System.Net.HttpStatusCode.NoContent);
            }
        }
    }
}
