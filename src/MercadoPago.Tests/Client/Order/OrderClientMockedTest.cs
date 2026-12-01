using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using HttpMethodNet = System.Net.Http.HttpMethod;
using MercadoPago.Client;
using MercadoPago.Client.Order;
using MercadoPago.Config;
using MercadoPago.Http;
using MercadoPago.Resource.Order;
using MercadoPago.Serialization;
using MercadoPago.Tests.Http;
using Newtonsoft.Json.Linq;
using Xunit;

namespace MercadoPago.Tests.Client.Order
{
    public class OrderClientMockedTest
    {
        [Fact]
        public void Serialize_CheckoutProOrderRequest_Success()
        {
            var serializer = new DefaultSerializer();
            var request = new OrderCreateRequest
            {
                Type = "online",
                TotalAmount = "500.00",
                ExternalReference = "ext_ref_manual_full_test",
                ProcessingMode = "manual",
                CaptureMode = "automatic",
                MarketplaceFee = "5.00",
                Description = "Travel package SAO-RIO with insurance",
                ExpirationTime = "P1D",
                Payer = new OrderPayerRequest
                {
                    Email = "buyer@mercadopago.com",
                    FirstName = "John",
                    LastName = "Smith",
                    Phone = new OrderPhoneRequest
                    {
                        AreaCode = "11",
                        Number = "999998888"
                    },
                    Identification = new OrderIdentificationRequest
                    {
                        Type = "CPF",
                        Number = "12345678909"
                    },
                    Address = new OrderAddressRequest
                    {
                        ZipCode = "01310-100",
                        StreetName = "Av. Paulista",
                        StreetNumber = "1000",
                        Neighborhood = "Bela Vista",
                        City = "São Paulo"
                    }
                },
                Shipment = new OrderShipmentRequest
                {
                    Mode = "custom",
                    LocalPickup = false,
                    Cost = "15.00",
                    FreeShipping = false,
                    FreeMethods = new List<OrderFreeMethodRequest>
                    {
                        new OrderFreeMethodRequest { Id = 73328 }
                    },
                    Address = new OrderAddressRequest
                    {
                        ZipCode = "01310-100",
                        StreetName = "Av. Paulista",
                        StreetNumber = "1000",
                        Floor = "3",
                        Apartment = "B",
                        Neighborhood = "Bela Vista",
                        City = "São Paulo"
                    }
                },
                Config = new OrderConfigRequest
                {
                    StatementDescriptor = "MYSTORE",
                    DefaultPaymentDueDate = "P1D",
                    Online = new OrderOnlineConfigRequest
                    {
                        AvailableFrom = "2026-01-01T00:00:00Z",
                        AllowedUserType = "account_only",
                        SuccessUrl = "https://example.com/success",
                        FailureUrl = "https://example.com/failure",
                        PendingUrl = "https://example.com/pending",
                        AutoReturn = "approved",
                        Tracks = new List<OrderTrackRequest>
                        {
                            new OrderTrackRequest
                            {
                                Type = "google_ad",
                                Values = new Dictionary<string, string>
                                {
                                    ["conversion_id"] = "21312312312123",
                                    ["conversion_label"] = "TEST"
                                }
                            }
                        }
                    },
                    PaymentMethod = new OrderPaymentMethodConfigRequest
                    {
                        MaxInstallments = 12,
                        NotAllowedIds = new List<string> { "amex" },
                        NotAllowedTypes = new List<string> { "ticket" },
                        Installments = new OrderInstallmentsRequest
                        {
                            InterestFree = new OrderInstallmentsInterestFreeRequest
                            {
                                Type = "range",
                                Values = new List<int> { 2, 6 }
                            }
                        }
                    }
                },
                Items = new List<OrderItemsRequest>
                {
                    new OrderItemsRequest
                    {
                        ExternalCode = "ITEM-001",
                        Title = "Flight SAO-RIO",
                        Description = "Round trip, economy class",
                        CategoryId = "travels",
                        PictureUrl = "https://example.com/img.jpg",
                        Quantity = 1,
                        UnitPrice = "450.00",
                        Type = "travel",
                        EventDate = "2027-01-15T00:00:00.000-03:00"
                    }
                },
                AdditionalInfo = new OrderAdditionalInfoRequest
                {
                    RegistrationDate = "2020-01-15T00:00:00.000-03:00",
                    IsPrimeUser = true
                }
            };

            string rawJson = serializer.SerializeToJson(request);
            JObject json;
            using (var reader = new Newtonsoft.Json.JsonTextReader(new System.IO.StringReader(rawJson)))
            {
                reader.DateParseHandling = Newtonsoft.Json.DateParseHandling.None;
                json = JObject.Load(reader);
            }

            Assert.Equal("online", (string)json["type"]);
            Assert.Equal("manual", (string)json["processing_mode"]);
            Assert.Equal("automatic", (string)json["capture_mode"]);
            Assert.Equal("MYSTORE", (string)json["config"]["statement_descriptor"]);
            Assert.Equal("account_only", (string)json["config"]["online"]["allowed_user_type"]);
            Assert.Equal("approved", (string)json["config"]["online"]["auto_return"]);
            Assert.Equal("21312312312123", (string)json["config"]["online"]["tracks"][0]["values"]["conversion_id"]);
            Assert.Equal(12, (int)json["config"]["payment_method"]["max_installments"]);
            Assert.Equal("range", (string)json["config"]["payment_method"]["installments"]["interest_free"]["type"]);
            Assert.Equal("custom", (string)json["shipment"]["mode"]);
            Assert.Equal(73328, (int)json["shipment"]["free_methods"][0]["id"]);
            Assert.Equal("B", (string)json["shipment"]["address"]["apartment"]);
            Assert.Equal("2027-01-15T00:00:00.000-03:00", (string)json["items"][0]["event_date"]);
            Assert.True((bool)json["additional_info"]["payer.is_prime_user"]);
        }

        [Fact]
        public void Deserialize_CheckoutProOrderResponse_Success()
        {
            var serializer = new DefaultSerializer();
            const string response = @"{
                ""id"": ""ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9"",
                ""type"": ""online"",
                ""processing_mode"": ""manual"",
                ""external_reference"": ""parity-PREF-PM-01"",
                ""marketplace_fee"": ""10.00"",
                ""total_amount"": ""100.00"",
                ""checkout_url"": ""https://www.mercadopago.cl/checkout/v1/redirect?order_id=ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9"",
                ""expiration_time"": ""P1D"",
                ""country_code"": ""ARG"",
                ""user_id"": ""1858095454"",
                ""status"": ""created"",
                ""capture_mode"": ""automatic_async"",
                ""client_token"": ""eyJhbGciOiJSUzI1NiIs"",
                ""currency"": ""ARS"",
                ""created_date"": ""2026-05-21T13:10:56.845Z"",
                ""last_updated_date"": ""2026-05-21T13:10:56.845Z"",
                ""config"": {
                    ""online"": {
                        ""callback_url"": ""https://www.mercadopago.com.ar/"",
                        ""success_url"": ""https://www.mercadopago.com.ar/"",
                        ""pending_url"": ""https://www.mercadopago.com.ar/"",
                        ""failure_url"": ""https://www.mercadopago.com.ar/"",
                        ""available_from"": ""2026-05-16T18:32:00Z"",
                        ""auto_return"": ""approved"",
                        ""retries"": { ""allowed"": false }
                    },
                    ""payment_method"": {
                        ""max_installments"": 12,
                        ""not_allowed_ids"": [""amex""],
                        ""not_allowed_types"": [""ticket""],
                        ""installments"": {
                            ""interest_free"": { ""type"": ""range"", ""values"": [2, 6] }
                        }
                    }
                },
                ""shipment"": {
                    ""mode"": ""custom"",
                    ""local_pickup"": false,
                    ""cost"": ""15.00"",
                    ""free_shipping"": false,
                    ""free_methods"": [{ ""id"": 73328 }],
                    ""address"": { ""floor"": ""3"", ""apartment"": ""B"" }
                }
            }";

            MercadoPago.Resource.Order.Order order = serializer.DeserializeFromJson<MercadoPago.Resource.Order.Order>(response);

            Assert.Equal("ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9", order.Id);
            Assert.Equal("https://www.mercadopago.cl/checkout/v1/redirect?order_id=ORDTST01KS5AJ6HTK2HRQ3XJ3C2JCKP9", order.CheckoutUrl);
            Assert.Equal("eyJhbGciOiJSUzI1NiIs", order.ClientToken);
            Assert.Equal("approved", order.Config.Online.AutoReturn);
            Assert.False(order.Config.Online.Retries.Allowed.Value);
            Assert.Equal(12, order.Config.PaymentMethod.MaxInstallments.Value);
            Assert.Equal("amex", order.Config.PaymentMethod.NotAllowedIds[0]);
            Assert.Equal("range", order.Config.PaymentMethod.Installments.InterestFree.Type);
            Assert.Equal("custom", order.Shipment.Mode);
            Assert.Equal(73328, order.Shipment.FreeMethods[0].Id.Value);
            Assert.Equal("B", order.Shipment.Address.Apartment);
        }

        [Fact(Skip = "Not running in CI.")]
        public void Create_WithBoletoAndAdditionalInfo_PureMock_Success()
        {
            // Arrange
            var httpMock = new HttpClientMock();
            var serializer = new DefaultSerializer();
            var httpClient = new DefaultHttpClient(httpMock.HttpClient);
            var client = new OrderClient(httpClient, serializer);

            var createUrl = $"{MercadoPagoConfig.BaseUrl}/v1/orders";
            var httpResponse = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent("{\"id\":\"ord_123\",\"status\":\"processed\"}")
            };
            httpMock.MockRequest(createUrl, HttpMethodNet.Post, httpResponse);

            var request = new OrderCreateRequest
            {
                Type = "online",
                TotalAmount = "1000.00",
                ExternalReference = "ext_ref_1234",
                CaptureMode = "automatic_async",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest>
                    {
                        new OrderPaymentRequest
                        {
                            Amount = "1000.00",
                            PaymentMethod = new OrderPaymentMethodRequest { Id = "boleto", Type = "ticket" }
                        }
                    }
                },
                Payer = new OrderPayerRequest { Email = "test_user@example.com" },
                AdditionalInfo = new OrderAdditionalInfoRequest
                {
                    AuthenticationType = "senha",
                    Express = true
                }
            };

            // Act
            MercadoPago.Resource.Order.Order order = client.Create(request);

            // Assert
            Assert.NotNull(order);
            Assert.Equal("ord_123", order.Id);
            httpMock.VerifySended(HttpMethodNet.Post, new System.Uri(createUrl), Moq.Times.Once());
        }

        [Fact]
        public void SplitCreateSync_PostsReceiverItemsAndPreservesIdempotency()
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "split-sync-key");
            var request = SplitCreateRequest();

            var order = client.Create(request, options);

            Assert.Equal("split-order", order.Id);
            AssertSplitCreateTransport(transport, "split-sync-key");
        }

        [Fact]
        public async System.Threading.Tasks.Task SplitCreateAsync_PostsReceiverItemsAndPreservesIdempotency()
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "split-async-key");
            var request = SplitCreateRequest();

            var order = await client.CreateAsync(request, options, System.Threading.CancellationToken.None);

            Assert.Equal("split-order", order.Id);
            AssertSplitCreateTransport(transport, "split-async-key");
        }

        [Fact]
        public void CheckoutProSearchSync()
        {
            var transport = new CheckoutProSearchCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "search-test-token" };
            options.CustomHeaders.Add("X-Search-Test", "sync");
            var request = new OrderSearchRequest
            {
                BeginDate = "2026-06-01T00:00:00Z",
                EndDate = "2026-06-03T00:00:00Z",
                ExternalReference = "ORDER-1234",
                Status = "processed",
                Offset = 7,
                Limit = 20
            };

            var result = client.Search(request, options);

            AssertCheckoutProSearch(transport, "sync");
            Assert.Equal("search-order", result.Data[0].Id);
            Assert.Equal("7", System.Convert.ToString(result.Paging.Offset, System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal("20", System.Convert.ToString(result.Paging.Limit, System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal("54", System.Convert.ToString(result.Paging.Total, System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public async System.Threading.Tasks.Task CheckoutProSearchAsync()
        {
            var transport = new CheckoutProSearchCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "search-test-token" };
            options.CustomHeaders.Add("X-Search-Test", "async");
            var request = new OrderSearchRequest
            {
                BeginDate = "2026-06-01T00:00:00Z",
                EndDate = "2026-06-03T00:00:00Z",
                ExternalReference = "ORDER-1234",
                Status = "processed",
                Offset = 7,
                Limit = 20
            };

            var result = await client.SearchAsync(request, options, System.Threading.CancellationToken.None);

            AssertCheckoutProSearch(transport, "async");
            Assert.Equal("search-order", result.Data[0].Id);
            Assert.Equal("7", System.Convert.ToString(result.Paging.Offset, System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal("20", System.Convert.ToString(result.Paging.Limit, System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal("54", System.Convert.ToString(result.Paging.Total, System.Globalization.CultureInfo.InvariantCulture));
        }

        private static void AssertCheckoutProSearch(CheckoutProSearchCaptureHandler transport, string marker)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Get, transport.Method);
            Assert.Equal("/v1/orders", transport.Uri.AbsolutePath);
            Assert.Equal(MercadoPagoConfig.BaseUrl.TrimEnd('/'), transport.Uri.GetLeftPart(System.UriPartial.Authority));
            Assert.Null(transport.Body);
            Assert.Equal("Bearer search-test-token", transport.Authorization);
            Assert.Equal(marker, transport.Marker);
            var parameters = new Dictionary<string, string>();
            foreach (var part in transport.Uri.Query.TrimStart('?').Split('&'))
            {
                var pair = part.Split(new[] { '=' }, 2);
                parameters.Add(System.Uri.UnescapeDataString(pair[0].Replace("+", " ")),
                    System.Uri.UnescapeDataString(pair[1].Replace("+", " ")));
            }

            Assert.Equal("7", parameters["offset"]);
            Assert.Equal("20", parameters["limit"]);
            Assert.Equal("2026-06-01T00:00:00Z", parameters["begin_date"]);
            Assert.Equal("2026-06-03T00:00:00Z", parameters["end_date"]);
            Assert.Equal("ORDER-1234", parameters["external_reference"]);
            Assert.Equal("processed", parameters["status"]);
        }

        private sealed class CheckoutProSearchCaptureHandler : HttpMessageHandler
        {
            public int CallCount { get; private set; }

            public HttpMethodNet Method { get; private set; }

            public System.Uri Uri { get; private set; }

            public string Body { get; private set; }

            public string Authorization { get; private set; }

            public string Marker { get; private set; }

            protected override async System.Threading.Tasks.Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                CallCount++;
                Method = request.Method;
                Uri = request.RequestUri;
                Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
                Authorization = request.Headers.Authorization?.ToString();
                Marker = string.Join(",", request.Headers.GetValues("X-Search-Test"));
                return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"data\":[{\"id\":\"search-order\",\"status\":\"processed\"}],\"paging\":{\"offset\":\"7\",\"limit\":\"20\",\"total\":\"54\"}}")
                };
            }
        }

        [Fact]
        public void SplitRefundPro_PostsNumericUserIdWithSplitAmount()
        {
            var transport = new SplitRefundCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "refund-test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "pro-refund-key");
            var request = new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest
                    {
                        Id = "payment-pro",
                        Amount = "50.00",
                        Splits = new List<OrderRefundSplitRequest>
                        {
                            new OrderRefundSplitRequest { UserId = 12345, Amount = "20.00" }
                        }
                    }
                }
            };

            var order = client.Refund("order-pro", request, options);

            Assert.Equal("order-pro", order.Id);
            Assert.Equal("partially_refunded", order.StatusDetail);
            AssertSplitRefundTransport(transport, "order-pro", "pro-refund-key");
            var json = JObject.Parse(transport.Body);
            Assert.Null(json["user_id"]);
            Assert.Null(json["receiver_id"]);
            var transaction = Assert.IsType<JObject>(json["transactions"][0]);
            Assert.Null(transaction["receiver_id"]);
            Assert.Equal("payment-pro", (string)transaction["id"]);
            Assert.Equal("50.00", (string)transaction["amount"]);
            var split = Assert.IsType<JObject>(transaction["splits"][0]);
            Assert.Equal("20.00", (string)split["amount"]);
            Assert.Equal(JTokenType.Integer, split["user_id"].Type);
            Assert.Equal(12345L, (long)split["user_id"]);
            Assert.Null(split["receiver_id"]);
        }

        [Fact]
        public async System.Threading.Tasks.Task SplitRefundOneToN_PostsStringReceiverIdWithSplitAmountAsync()
        {
            var transport = new SplitRefundCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "refund-test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "one-to-n-refund-key");
            var request = new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest
                    {
                        Id = "payment-one-to-n",
                        Amount = "50.00",
                        Splits = new List<OrderRefundSplitRequest>
                        {
                            new OrderRefundSplitRequest { ReceiverId = "receiver-uuid", Amount = "25.00" }
                        }
                    }
                }
            };

            var order = await client.RefundAsync("order-one-to-n", request, options, System.Threading.CancellationToken.None);

            Assert.Equal("order-one-to-n", order.Id);
            Assert.Equal("partially_refunded", order.StatusDetail);
            AssertSplitRefundTransport(transport, "order-one-to-n", "one-to-n-refund-key");
            var json = JObject.Parse(transport.Body);
            Assert.Null(json["user_id"]);
            Assert.Null(json["receiver_id"]);
            var transaction = Assert.IsType<JObject>(json["transactions"][0]);
            Assert.Null(transaction["receiver_id"]);
            Assert.Equal("payment-one-to-n", (string)transaction["id"]);
            Assert.Equal("50.00", (string)transaction["amount"]);
            var split = Assert.IsType<JObject>(transaction["splits"][0]);
            Assert.Equal("25.00", (string)split["amount"]);
            Assert.Equal(JTokenType.String, split["receiver_id"].Type);
            Assert.Equal("receiver-uuid", (string)split["receiver_id"]);
            Assert.Null(split["user_id"]);
        }

        [Fact]
        public void RefundWithoutSplits_PreservesTransactionRefundJson()
        {
            var transport = new SplitRefundCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "refund-test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "ordinary-refund-key");
            var request = new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest { Id = "payment-ordinary", Amount = "10.00" }
                }
            };

            var order = client.Refund("order-ordinary", request, options);

            Assert.Equal("order-ordinary", order.Id);
            AssertSplitRefundTransport(transport, "order-ordinary", "ordinary-refund-key");
            var json = JObject.Parse(transport.Body);
            Assert.Null(json["splits"]);
            Assert.Null(json["user_id"]);
            Assert.Null(json["receiver_id"]);
            var transaction = Assert.IsType<JObject>(json["transactions"][0]);
            Assert.Equal("payment-ordinary", (string)transaction["id"]);
            Assert.Equal("10.00", (string)transaction["amount"]);
            Assert.Null(transaction["splits"]);
            Assert.Null(transaction["receiver_id"]);
        }

        [Theory]
        [InlineData("point")]
        [InlineData("qr")]
        [InlineData("qr_cash_out")]
        [InlineData("wallet_connect")]
        public void PartialRefundCheckoutApi_PostsTransactionIdAndAmount(string orderType)
        {
            var transport = new SplitRefundCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "refund-test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "partial-" + orderType);
            var request = new OrderRefundPaymentRequest
            {
                Transactions = new List<OrderRefundTransactionRequest>
                {
                    new OrderRefundTransactionRequest { Id = "payment-" + orderType, Amount = "12.50" }
                }
            };

            var order = client.Refund("order-" + orderType, request, options);

            Assert.Equal("order-" + orderType, order.Id);
            Assert.Equal("partially_refunded", order.StatusDetail);
            AssertSplitRefundTransport(transport, "order-" + orderType, "partial-" + orderType);
            var json = JObject.Parse(transport.Body);
            Assert.Single(Assert.IsType<Newtonsoft.Json.Linq.JArray>(json["transactions"]));
            Assert.Single(Assert.IsType<JObject>(json["transactions"][0]).Properties().Where(p => p.Name == "id"));
            var transaction = Assert.IsType<JObject>(json["transactions"][0]);
            Assert.Equal(2, transaction.Count);
            Assert.Equal("payment-" + orderType, (string)transaction["id"]);
            Assert.Equal("12.50", (string)transaction["amount"]);
            Assert.Null(transaction["receiver_id"]);
            Assert.Null(transaction["splits"]);
            Assert.Null(json["receiver_id"]);
        }

        [Fact]
        public void SplitRefundPro_RootSplits_PostsNumericUserId()
        {
            var transport = new SplitRefundCaptureHandler();
            var client = new OrderRefundClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "refund-test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "pro-root-refund-key");
            var request = new OrderRefundPaymentRequest();
            var splitsProperty = typeof(OrderRefundPaymentRequest).GetProperty("Splits");
            Assert.NotNull(splitsProperty);
            splitsProperty.SetValue(request, new List<OrderRefundSplitRequest>
            {
                new OrderRefundSplitRequest { UserId = 12345, Amount = "20.00" }
            });

            var order = client.Refund("order-pro-root", request, options);

            Assert.Equal("order-pro-root", order.Id);
            Assert.Equal("partially_refunded", order.StatusDetail);
            AssertSplitRefundTransport(transport, "order-pro-root", "pro-root-refund-key");
            var json = JObject.Parse(transport.Body);
            Assert.Null(json["transactions"]);
            Assert.Null(json["user_id"]);
            Assert.Null(json["receiver_id"]);
            var split = Assert.IsType<JObject>(Assert.Single(Assert.IsType<JArray>(json["splits"])));
            Assert.Equal(2, split.Count);
            Assert.Equal(JTokenType.Integer, split["user_id"].Type);
            Assert.Equal(12345L, (long)split["user_id"]);
            Assert.Equal("20.00", (string)split["amount"]);
            Assert.Null(split["receiver_id"]);
        }

        [Fact]
        public async System.Threading.Tasks.Task SplitRefundOneToN_RootSplits_PostsStringReceiverIdAsync()
        {
            var transport = new SplitRefundCaptureHandler();
            var client = new OrderRefundClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "refund-test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "one-to-n-root-refund-key");
            var request = new OrderRefundPaymentRequest();
            var splitsProperty = typeof(OrderRefundPaymentRequest).GetProperty("Splits");
            Assert.NotNull(splitsProperty);
            splitsProperty.SetValue(request, new List<OrderRefundSplitRequest>
            {
                new OrderRefundSplitRequest { ReceiverId = "receiver-uuid", Amount = "25.00" }
            });

            var order = await client.RefundAsync("order-one-to-n-root", request, options, System.Threading.CancellationToken.None);

            Assert.Equal("order-one-to-n-root", order.Id);
            Assert.Equal("partially_refunded", order.StatusDetail);
            AssertSplitRefundTransport(transport, "order-one-to-n-root", "one-to-n-root-refund-key");
            var json = JObject.Parse(transport.Body);
            Assert.Null(json["transactions"]);
            Assert.Null(json["user_id"]);
            Assert.Null(json["receiver_id"]);
            var split = Assert.IsType<JObject>(Assert.Single(Assert.IsType<JArray>(json["splits"])));
            Assert.Equal(2, split.Count);
            Assert.Equal(JTokenType.String, split["receiver_id"].Type);
            Assert.Equal("receiver-uuid", (string)split["receiver_id"]);
            Assert.Equal("25.00", (string)split["amount"]);
            Assert.Null(split["user_id"]);
        }

        private static void AssertSplitRefundTransport(SplitRefundCaptureHandler transport, string id, string key)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/{id}/refund"), transport.Uri);
            Assert.Equal("Bearer refund-test-token", transport.Authorization);
            Assert.Equal(key, transport.IdempotencyKey);
            Assert.NotNull(transport.Body);
        }

        private sealed class SplitRefundCaptureHandler : HttpMessageHandler
        {
            public int CallCount { get; private set; }

            public HttpMethodNet Method { get; private set; }

            public System.Uri Uri { get; private set; }

            public string Authorization { get; private set; }

            public string IdempotencyKey { get; private set; }

            public string Body { get; private set; }

            protected override async System.Threading.Tasks.Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                CallCount++;
                Method = request.Method;
                Uri = request.RequestUri;
                Authorization = request.Headers.Authorization?.ToString();
                IdempotencyKey = string.Join(",", request.Headers.GetValues(Headers.IDEMPOTENCY_KEY));
                Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
                var id = Uri.Segments[3].TrimEnd('/');
                return new HttpResponseMessage(System.Net.HttpStatusCode.Created)
                {
                    Content = new StringContent($"{{\"id\":\"{id}\",\"status_detail\":\"partially_refunded\"}}")
                };
            }
        }

        [Fact]
        public void PointEventSync_PostsAndAcceptsEmpty204()
        {
            var transport = new PointEventCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "event-sync-token" };
            options.CustomHeaders.Add("X-Event-Test", "sync");

            client.CreateEvent("order/with space", PointEventRequest(), options);

            AssertPointEventTransport(transport, "sync", "event-sync-token");
        }

        [Fact]
        public async System.Threading.Tasks.Task PointEventAsync_PostsAndAcceptsEmpty204()
        {
            var transport = new PointEventCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "event-async-token" };
            options.CustomHeaders.Add("X-Event-Test", "async");
            using (var source = new System.Threading.CancellationTokenSource())
            {
                await client.CreateEventAsync("order/with space", PointEventRequest(), options, source.Token);
                Assert.True(transport.CancellationToken.CanBeCanceled);
                Assert.Equal(source.Token, transport.CancellationToken);
            }

            AssertPointEventTransport(transport, "async", "event-async-token");
        }

        [Fact]
        public void PointEventSync_NullRequestDoesNotSend()
        {
            var transport = new PointEventCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());

            var error = Assert.Throws<System.ArgumentNullException>(() => client.CreateEvent("order", null));

            Assert.Equal("request", error.ParamName);
            Assert.Equal(0, transport.CallCount);
        }

        [Fact]
        public async System.Threading.Tasks.Task PointEventAsync_NullRequestDoesNotSend()
        {
            var transport = new PointEventCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());

            var error = await Assert.ThrowsAsync<System.ArgumentNullException>(
                () => client.CreateEventAsync("order", null));

            Assert.Equal("request", error.ParamName);
            Assert.Equal(0, transport.CallCount);
        }

        [Fact]
        public void PointEventSync_ErrorPreservesStatus()
        {
            var transport = new PointEventCaptureHandler { Fail = true };
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "event-error-token" };
            options.CustomHeaders.Add("X-Event-Test", "error-sync");

            var error = Assert.Throws<MercadoPago.Error.MercadoPagoApiException>(
                () => client.CreateEvent("order/with space", PointEventRequest(), options));

            Assert.Equal(400, error.ApiResponse.StatusCode);
            AssertPointEventTransport(transport, "error-sync", "event-error-token");
        }

        [Fact]
        public async System.Threading.Tasks.Task PointEventAsync_ErrorPreservesStatus()
        {
            var transport = new PointEventCaptureHandler { Fail = true };
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "event-error-token" };
            options.CustomHeaders.Add("X-Event-Test", "error-async");

            var error = await Assert.ThrowsAsync<MercadoPago.Error.MercadoPagoApiException>(
                () => client.CreateEventAsync("order/with space", PointEventRequest(), options));

            Assert.Equal(400, error.ApiResponse.StatusCode);
            AssertPointEventTransport(transport, "error-async", "event-error-token");
        }

        private static OrderEventRequest PointEventRequest()
        {
            return new OrderEventRequest
            {
                Status = "processed",
                StatusDetail = "accredited",
                PaymentMethodId = "visa",
                PaymentMethodType = "credit_card",
                Installments = 1
            };
        }

        private static void AssertPointEventTransport(PointEventCaptureHandler transport, string marker, string token)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal("/v1/orders/order%2Fwith%20space/events", transport.Uri.AbsolutePath);
            Assert.Equal(MercadoPagoConfig.BaseUrl.TrimEnd('/'), transport.Uri.GetLeftPart(System.UriPartial.Authority));
            Assert.Equal("Bearer " + token, transport.Authorization);
            Assert.Equal(marker, transport.Marker);
            var json = JObject.Parse(transport.Body);
            Assert.Equal(5, json.Count);
            Assert.Equal("processed", (string)json["status"]);
            Assert.Equal("accredited", (string)json["status_detail"]);
            Assert.Equal("visa", (string)json["payment_method_id"]);
            Assert.Equal("credit_card", (string)json["payment_method_type"]);
            Assert.Equal(1, (int)json["installments"]);
        }

        private sealed class PointEventCaptureHandler : HttpMessageHandler
        {
            public bool Fail { get; set; }

            public int CallCount { get; private set; }

            public HttpMethodNet Method { get; private set; }

            public System.Uri Uri { get; private set; }

            public string Body { get; private set; }

            public string Authorization { get; private set; }

            public string Marker { get; private set; }

            public System.Threading.CancellationToken CancellationToken { get; private set; }

            protected override async System.Threading.Tasks.Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                CallCount++;
                Method = request.Method;
                Uri = request.RequestUri;
                Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
                Authorization = request.Headers.Authorization?.ToString();
                Marker = string.Join(",", request.Headers.GetValues("X-Event-Test"));
                CancellationToken = cancellationToken;
                return Fail
                    ? new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("{\"errorKey\":\"bad_request\"}")
                    }
                    : new HttpResponseMessage(System.Net.HttpStatusCode.NoContent);
            }
        }

        [Theory]
        [InlineData("qr", "dynamic", "EXTERNALPOS019285", "account_money", "90.00")]
        [InlineData("qr", "hybrid", "CA-POS-42", "debit_card", "125.50")]
        [InlineData("qr_cash_out", "hybrid", "CA-POS-SYNC", "account_money", "125.50")]
        public void QrCreateSync_SerializesConfigurationAndDiscounts(
            string type, string mode, string posId, string paymentType, string discountedTotal)
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "qr-sync-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "qr-sync-key");
            var request = QrCreateRequest(type, mode, posId, paymentType, discountedTotal);

            var order = client.Create(request, options);

            Assert.Equal("split-order", order.Id);
            AssertQrCreateTransport(transport, "qr-sync-key", type, mode, posId, paymentType, discountedTotal);
        }

        [Theory]
        [InlineData("qr", "static", "QR-POS-15", "credit_card", "80.00")]
        [InlineData("qr", "dynamic", "CA-POS-99", "prepaid_card", "130.00")]
        public async System.Threading.Tasks.Task QrCreateAsync_SerializesConfigurationAndDiscounts(
            string type, string mode, string posId, string paymentType, string discountedTotal)
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "qr-async-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "qr-async-key");
            var request = QrCreateRequest(type, mode, posId, paymentType, discountedTotal);

            var order = await client.CreateAsync(request, options, System.Threading.CancellationToken.None);

            Assert.Equal("split-order", order.Id);
            AssertQrCreateTransport(transport, "qr-async-key", type, mode, posId, paymentType, discountedTotal);
        }

        [Fact]
        public void OnlineCreateWithoutQrFields_PreservesLegacyJson()
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "online-test-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "online-key");

            var order = client.Create(new OrderCreateRequest
            {
                Type = "online",
                TotalAmount = "500.00",
                Config = new OrderConfigRequest { StatementDescriptor = "MYSTORE" }
            }, options);

            Assert.Equal("split-order", order.Id);
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), transport.Uri);
            Assert.Equal("online-key", transport.IdempotencyKey);
            Assert.True(JToken.DeepEquals(
                JObject.Parse(@"{""type"":""online"",""total_amount"":""500.00"",""capture_mode"":""automatic_async"",""config"":{""statement_descriptor"":""MYSTORE""}}"),
                JObject.Parse(transport.Body)));
        }

        private static OrderCreateRequest QrCreateRequest(
            string type, string mode, string posId, string paymentType, string discountedTotal)
        {
            return new OrderCreateRequest
            {
                Type = type,
                TotalAmount = "150.00",
                Config = new OrderConfigRequest
                {
                    Qr = new OrderQrConfigRequest { ExternalPosId = posId, Mode = mode }
                },
                Discounts = new OrderDiscountsRequest
                {
                    PaymentMethods = new List<OrderDiscountPaymentMethodRequest>
                    {
                        new OrderDiscountPaymentMethodRequest
                        {
                            Type = paymentType,
                            NewTotalAmount = discountedTotal
                        }
                    }
                }
            };
        }

        private static void AssertQrCreateTransport(
            SplitCreateCaptureHandler transport, string key, string type, string mode,
            string posId, string paymentType, string discountedTotal)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), transport.Uri);
            Assert.Equal(key, transport.IdempotencyKey);
            var json = JObject.Parse(transport.Body);
            Assert.Equal(4, json.Count);
            Assert.Equal(type, (string)json["type"]);
            Assert.Equal("150.00", (string)json["total_amount"]);
            Assert.Equal("automatic_async", (string)json["capture_mode"]);
            var config = Assert.IsType<JObject>(json["config"]);
            Assert.Equal(1, config.Count);
            var qr = Assert.IsType<JObject>(config["qr"]);
            Assert.Equal(2, qr.Count);
            Assert.Equal(posId, (string)qr["external_pos_id"]);
            Assert.Equal(mode, (string)qr["mode"]);
            var discounts = Assert.IsType<JObject>(json["discounts"]);
            Assert.Equal(1, discounts.Count);
            var methods = Assert.IsType<JArray>(discounts["payment_methods"]);
            Assert.Single(methods);
            var method = Assert.IsType<JObject>(methods[0]);
            Assert.Equal(2, method.Count);
            Assert.Equal(paymentType, (string)method["type"]);
            Assert.Equal(discountedTotal, (string)method["new_total_amount"]);
        }

        [Theory]
        [InlineData("qr", "visa")]
        [InlineData("qr_cash_out", "account_money")]
        public void QrGetSync_DeserializesPaymentMethodId(string orderType, string methodId)
        {
            var transport = new QrGetCaptureHandler(orderType, methodId);
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "qr-get-token" };
            options.CustomHeaders.Add("X-Get-Test", "sync");

            var order = client.Get("qr-order", options);

            AssertQrGetResponse(order, orderType, methodId);
            AssertQrGetTransport(transport, "sync");
        }

        [Theory]
        [InlineData("qr", "visa")]
        [InlineData("qr_cash_out", "account_money")]
        public async System.Threading.Tasks.Task QrGetAsync_DeserializesPaymentMethodId(string orderType, string methodId)
        {
            var transport = new QrGetCaptureHandler(orderType, methodId);
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "qr-get-token" };
            options.CustomHeaders.Add("X-Get-Test", "async");
            using (var source = new System.Threading.CancellationTokenSource())
            {
                var order = await client.GetAsync("qr-order", options, source.Token);
                AssertQrGetResponse(order, orderType, methodId);
                Assert.Equal(source.Token, transport.CancellationToken);
            }

            AssertQrGetTransport(transport, "async");
        }

        private static void AssertQrGetResponse(MercadoPago.Resource.Order.Order order, string orderType, string methodId)
        {
            Assert.Equal("qr-order", order.Id);
            Assert.Equal(orderType, order.Type);
            var payment = Assert.Single(order.Transactions.Payments);
            Assert.Equal("payment-1", payment.Id);
            Assert.Equal(methodId, payment.PaymentMethod.Id);
            Assert.Equal("credit_card", payment.PaymentMethod.Type);
            Assert.Equal("saved-card", payment.PaymentMethod.CardId);
            Assert.Equal(2, payment.PaymentMethod.Installments);
        }

        private static void AssertQrGetTransport(QrGetCaptureHandler transport, string marker)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Get, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/qr-order"), transport.Uri);
            Assert.Null(transport.Body);
            Assert.Equal("Bearer qr-get-token", transport.Authorization);
            Assert.Equal(marker, transport.Marker);
        }

        private sealed class QrGetCaptureHandler : HttpMessageHandler
        {
            private readonly string response;

            public QrGetCaptureHandler(string orderType, string methodId)
            {
                response = $"{{\"id\":\"qr-order\",\"type\":\"{orderType}\",\"transactions\":{{\"payments\":[{{\"id\":\"payment-1\",\"payment_method\":{{\"id\":\"{methodId}\",\"type\":\"credit_card\",\"card_id\":\"saved-card\",\"installments\":2}}}}]}}}}";
            }

            public int CallCount { get; private set; }

            public HttpMethodNet Method { get; private set; }

            public System.Uri Uri { get; private set; }

            public string Body { get; private set; }

            public string Authorization { get; private set; }

            public string Marker { get; private set; }

            public System.Threading.CancellationToken CancellationToken { get; private set; }

            protected override async System.Threading.Tasks.Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                CallCount++;
                Method = request.Method;
                Uri = request.RequestUri;
                Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
                Authorization = request.Headers.Authorization?.ToString();
                Marker = string.Join(",", request.Headers.GetValues("X-Get-Test"));
                CancellationToken = cancellationToken;
                return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent(response)
                };
            }
        }

        [Fact]
        public void QrCashOutCreateSync_SerializesCashOutsAlongsidePayments()
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "cash-sync-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "cash-sync-key");

            var order = client.Create(QrCashOutCreateRequest(), options);

            Assert.Equal("split-order", order.Id);
            AssertQrCashOutCreateTransport(transport, "cash-sync-key");
        }

        [Fact]
        public async System.Threading.Tasks.Task QrCashOutCreateAsync_SerializesCashOutsAlongsidePayments()
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "cash-async-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "cash-async-key");

            var order = await client.CreateAsync(QrCashOutCreateRequest(), options, System.Threading.CancellationToken.None);

            Assert.Equal("split-order", order.Id);
            AssertQrCashOutCreateTransport(transport, "cash-async-key");
        }

        private static OrderCreateRequest QrCashOutCreateRequest()
        {
            return new OrderCreateRequest
            {
                Type = "qr_cash_out",
                TotalAmount = "150.00",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest>
                    {
                        new OrderPaymentRequest { Amount = "100.00" }
                    },
                    CashOuts = new List<OrderCashOutRequest>
                    {
                        new OrderCashOutRequest { Amount = "50.00" }
                    }
                }
            };
        }

        private static void AssertQrCashOutCreateTransport(SplitCreateCaptureHandler transport, string key)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), transport.Uri);
            Assert.Equal(key, transport.IdempotencyKey);
            var settings = new Newtonsoft.Json.JsonLoadSettings
            {
                DuplicatePropertyNameHandling = Newtonsoft.Json.Linq.DuplicatePropertyNameHandling.Error
            };
            var json = JObject.Parse(transport.Body, settings);
            Assert.Equal("qr_cash_out", (string)json["type"]);
            Assert.Equal("150.00", (string)json["total_amount"]);
            var transactions = Assert.IsType<JObject>(json["transactions"]);
            Assert.Single(transactions.Properties(), p => p.Name == "cash_outs");
            var payments = Assert.IsType<JArray>(transactions["payments"]);
            Assert.Equal("100.00", (string)Assert.IsType<JObject>(Assert.Single(payments))["amount"]);
            var cashOuts = Assert.IsType<JArray>(transactions["cash_outs"]);
            var cashOut = Assert.IsType<JObject>(Assert.Single(cashOuts));
            Assert.Equal(1, cashOut.Count);
            Assert.Equal("50.00", (string)cashOut["amount"]);
        }

        [Fact]
        public void QrCashOutGetSync_MapsCashOutsSeparatelyFromPayments()
        {
            var transport = new QrCashOutGetCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "cash-get-token" };
            options.CustomHeaders.Add("X-Cash-Get-Test", "sync");

            var order = client.Get("cash-order", options);

            AssertQrCashOutGetResponse(order);
            AssertQrCashOutGetTransport(transport, "sync");
        }

        [Fact]
        public async System.Threading.Tasks.Task QrCashOutGetAsync_MapsCashOutsSeparatelyFromPayments()
        {
            var transport = new QrCashOutGetCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "cash-get-token" };
            options.CustomHeaders.Add("X-Cash-Get-Test", "async");
            using (var source = new System.Threading.CancellationTokenSource())
            {
                var order = await client.GetAsync("cash-order", options, source.Token);
                AssertQrCashOutGetResponse(order);
                Assert.Equal(source.Token, transport.CancellationToken);
            }

            AssertQrCashOutGetTransport(transport, "async");
        }

        private static void AssertQrCashOutGetResponse(MercadoPago.Resource.Order.Order order)
        {
            Assert.Equal("cash-order", order.Id);
            Assert.Equal("qr_cash_out", order.Type);
            var payment = Assert.Single(order.Transactions.Payments);
            Assert.Equal("payment-1", payment.Id);
            Assert.Equal("visa", payment.PaymentMethod.Id);
            var cashOut = Assert.Single(order.Transactions.CashOuts);
            Assert.Equal("cash-1", cashOut.Id);
            Assert.Equal("50.00", cashOut.Amount);
            Assert.Equal("reference-1", cashOut.ReferenceId);
            Assert.Equal("processed", cashOut.Status);
            Assert.Equal("accredited", cashOut.StatusDetail);
        }

        private static void AssertQrCashOutGetTransport(QrCashOutGetCaptureHandler transport, string marker)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Get, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders/cash-order"), transport.Uri);
            Assert.Null(transport.Body);
            Assert.Equal("Bearer cash-get-token", transport.Authorization);
            Assert.Equal(marker, transport.Marker);
        }

        private sealed class QrCashOutGetCaptureHandler : HttpMessageHandler
        {
            public int CallCount { get; private set; }

            public HttpMethodNet Method { get; private set; }

            public System.Uri Uri { get; private set; }

            public string Body { get; private set; }

            public string Authorization { get; private set; }

            public string Marker { get; private set; }

            public System.Threading.CancellationToken CancellationToken { get; private set; }

            protected override async System.Threading.Tasks.Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                CallCount++;
                Method = request.Method;
                Uri = request.RequestUri;
                Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
                Authorization = request.Headers.Authorization?.ToString();
                Marker = string.Join(",", request.Headers.GetValues("X-Cash-Get-Test"));
                CancellationToken = cancellationToken;
                return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"id\":\"cash-order\",\"type\":\"qr_cash_out\",\"transactions\":{\"payments\":[{\"id\":\"payment-1\",\"payment_method\":{\"id\":\"visa\"}}],\"cash_outs\":[{\"id\":\"cash-1\",\"amount\":\"50.00\",\"reference_id\":\"reference-1\",\"status\":\"processed\",\"status_detail\":\"accredited\"}]}}")
                };
            }
        }

        [Fact]
        public void QrCashOutCreateSync_SerializesDocumentedAdditionalInfo()
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "cash-info-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "cash-info-key");
            var request = QrCashOutCreateRequest();
            request.Transactions.CashOuts[0].AdditionalInfo = new OrderCashOutAdditionalInfoRequest
            {
                AgencyType = "AGTEC",
                BankServiceCode = "abc123",
                ExternalCashierId = 123445,
                FixedAmount = true
            };

            var order = client.Create(request, options);

            Assert.Equal("split-order", order.Id);
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), transport.Uri);
            Assert.Equal("cash-info-key", transport.IdempotencyKey);
            var json = JObject.Parse(transport.Body, new Newtonsoft.Json.JsonLoadSettings
            {
                DuplicatePropertyNameHandling = Newtonsoft.Json.Linq.DuplicatePropertyNameHandling.Error
            });
            var transactions = Assert.IsType<JObject>(json["transactions"]);
            Assert.Single(transactions.Properties(), property => property.Name == "cash_outs");
            Assert.Equal("100.00", (string)Assert.IsType<JObject>(Assert.Single(Assert.IsType<JArray>(transactions["payments"])))["amount"]);
            var cashOut = Assert.IsType<JObject>(Assert.Single(Assert.IsType<JArray>(transactions["cash_outs"])));
            Assert.Equal(2, cashOut.Count);
            Assert.Equal("50.00", (string)cashOut["amount"]);
            var info = Assert.IsType<JObject>(cashOut["additional_info"]);
            Assert.Equal(4, info.Count);
            Assert.Equal("AGTEC", (string)info["agency_type"]);
            Assert.Equal("abc123", (string)info["bank_service_code"]);
            Assert.Equal(123445L, (long)info["external_cashier_id"]);
            Assert.True((bool)info["fixed_amount"]);
        }

        [Fact]
        public void OnlineCreateWithPayments_OmitsCashOuts()
        {
            var transport = new SplitCreateCaptureHandler();
            var client = new OrderClient(new DefaultHttpClient(new HttpClient(transport)), new DefaultSerializer());
            var options = new RequestOptions { AccessToken = "online-payments-token" };
            options.CustomHeaders.Add(Headers.IDEMPOTENCY_KEY, "online-payments-key");
            var request = new OrderCreateRequest
            {
                Type = "online",
                TotalAmount = "100.00",
                Transactions = new OrderTransactionRequest
                {
                    Payments = new List<OrderPaymentRequest> { new OrderPaymentRequest { Amount = "100.00" } }
                }
            };

            var order = client.Create(request, options);

            Assert.Equal("split-order", order.Id);
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), transport.Uri);
            Assert.Equal("online-payments-key", transport.IdempotencyKey);
            var json = JObject.Parse(transport.Body, new Newtonsoft.Json.JsonLoadSettings
            {
                DuplicatePropertyNameHandling = Newtonsoft.Json.Linq.DuplicatePropertyNameHandling.Error
            });
            var transactions = Assert.IsType<JObject>(json["transactions"]);
            Assert.Single(transactions.Properties());
            Assert.Null(transactions["cash_outs"]);
            var payment = Assert.IsType<JObject>(Assert.Single(Assert.IsType<JArray>(transactions["payments"])));
            Assert.Equal("100.00", (string)payment["amount"]);
        }

        private static OrderCreateRequest SplitCreateRequest()
        {
            return new OrderCreateRequest
            {
                Type = "online",
                TotalAmount = "500.00",
                ExternalReference = "split-test",
                Splits = new List<OrderSplitRequest>
                {
                    new OrderSplitRequest
                    {
                        ReceiverId = "3085796294",
                        ReceiverType = "owner",
                        Amount = "250.00",
                        Description = "Primary receiver"
                    },
                    new OrderSplitRequest
                    {
                        ReceiverId = "consent-uuid",
                        ReceiverType = "partner",
                        Amount = "250.00",
                        Description = "Secondary receiver"
                    }
                }
            };
        }

        private static void AssertSplitCreateTransport(SplitCreateCaptureHandler transport, string key)
        {
            Assert.Equal(1, transport.CallCount);
            Assert.Equal(HttpMethodNet.Post, transport.Method);
            Assert.Equal(new System.Uri($"{MercadoPagoConfig.BaseUrl}/v1/orders"), transport.Uri);
            Assert.Equal(key, transport.IdempotencyKey);
            var json = JObject.Parse(transport.Body);
            Assert.Equal("online", (string)json["type"]);
            Assert.Equal("500.00", (string)json["total_amount"]);
            Assert.Equal("split-test", (string)json["external_reference"]);
            var splits = Assert.IsType<Newtonsoft.Json.Linq.JArray>(json["splits"]);
            Assert.Equal(2, splits.Count);
            Assert.Equal(4, Assert.IsType<JObject>(splits[0]).Count);
            Assert.Equal(JTokenType.String, splits[0]["receiver_id"].Type);
            Assert.Equal("3085796294", (string)splits[0]["receiver_id"]);
            Assert.Equal("owner", (string)splits[0]["receiver_type"]);
            Assert.Equal("250.00", (string)splits[0]["amount"]);
            Assert.Equal("Primary receiver", (string)splits[0]["description"]);
            Assert.Equal(4, Assert.IsType<JObject>(splits[1]).Count);
            Assert.Equal(JTokenType.String, splits[1]["receiver_id"].Type);
            Assert.Equal("consent-uuid", (string)splits[1]["receiver_id"]);
            Assert.Equal("partner", (string)splits[1]["receiver_type"]);
            Assert.Equal("250.00", (string)splits[1]["amount"]);
            Assert.Equal("Secondary receiver", (string)splits[1]["description"]);
        }

        private sealed class SplitCreateCaptureHandler : HttpMessageHandler
        {
            public int CallCount { get; private set; }

            public HttpMethodNet Method { get; private set; }

            public System.Uri Uri { get; private set; }

            public string IdempotencyKey { get; private set; }

            public string Body { get; private set; }

            protected override async System.Threading.Tasks.Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                CallCount++;
                Method = request.Method;
                Uri = request.RequestUri;
                IdempotencyKey = string.Join(",", request.Headers.GetValues(Headers.IDEMPOTENCY_KEY));
                Body = await request.Content.ReadAsStringAsync();
                return new HttpResponseMessage(System.Net.HttpStatusCode.Created)
                {
                    Content = new StringContent("{\"id\":\"split-order\"}")
                };
            }
        }
    }
}
