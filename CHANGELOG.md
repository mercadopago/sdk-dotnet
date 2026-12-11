# Releases

## VERSION 3.9.0 - 2026-12-07
- feat(payment): map `network_transaction_link_id` in `expanded.gateway.reference` through the new response type `PaymentGatewayReference` (`PaymentGatewayData.Reference`), so the Mastercard Transaction Link ID can be resent as `network_data.transaction_link_id` in the next credential-on-file charge. `forward_data` models are unchanged.
- feat(http): add `Headers.EXPAND_RESPONSE_NODES` (`X-Expand-Response-Nodes`); `Headers.EXPAND_RESPONDE_NODES` keeps its value and is marked obsolete. The API accepts both spellings.
- feat(payment): add optional `PaymentPointOfInteractionRequest.Location` (`PaymentLocationRequest` with `StateId` and `Source`) and `PaymentPointOfInteraction.Location` (`PaymentLocation`), mapping `point_of_interaction.location` for sellers whose tax classification depends on the payment's state or province. When `null`, the field is not sent.
- docs: add credential-on-file payment examples (CIT, recurring MIT, unscheduled MIT).
- breaking: `PaymentGatewayData.Reference` is now typed `PaymentGatewayReference` and no longer exposes `NetworkData`: the API never returns `network_data` in `expanded.gateway.reference` (it was always `null`). Code reading `Reference.NetworkData` must remove that read; `NetworkTransactionId` is unchanged. `network_data` in `point_of_interaction` and all `forward_data` models are unchanged.
- compatibility: references to `Headers.EXPAND_RESPONDE_NODES` now raise warning CS0618; builds with `TreatWarningsAsErrors` fail until they switch to `Headers.EXPAND_RESPONSE_NODES`. Compiled binaries are unaffected because the value is a constant.

## VERSION 3.8.0 - 2026-12-01
- feat(order): add Split Payments 1:N allocations and rules, participant refunds, Point test events, QR discounts and cash-out fields.
- feat(order): complete typed request and response fields for Point, QR, location, taxes, shipment addresses, card details and payment amounts.
- fix(order): serialize participant refunds through root-level `splits` and support QR item units and external categories.
- fix(order): omit `capture_mode` unless explicitly configured so Point and QR orders do not receive an unsupported default; online orders use the API default when omitted.
- test: fix Orders contract tests and portable fixtures; include Split tests and run the full configured suite on .NET 8 and .NET 10.

## VERSION 3.7.1 - 2026-10-13
- fix(payment): make request `FirstTimeUse` and `FirstTransaction` nullable so unset fields are omitted from COF and legacy payment payloads while explicit `false` values are preserved.
- compatibility: the two request properties now return `bool?` instead of `bool`; consumers must recompile and handle nullable values when reading them. Set the applicable field explicitly when required by the API.

## VERSION 3.7.0 - 2026-08-27
- feat: add nested credential-on-file network data, expanded gateway network data, and automatic payment subscription support
- ci: publish to NuGet through GitHub OIDC trusted publishing

## VERSION 3.6.0 - 2026-08-25
- feat: add COF network data support — new fields on `PaymentNetworkDataRequest`/`PaymentNetworkData`, `PaymentPointOfInteractionRequest`/`PaymentPointOfInteraction`, and `OrderStoredCredential`

## VERSION 3.5.0 - 2026-08-11
- feat(order): add Automatic Payments example — two-step recurring flow ([#262](https://github.com/mercadopago/sdk-dotnet/pull/262))
- feat: add `Update` to `PaymentClient` ([#262](https://github.com/mercadopago/sdk-dotnet/pull/262))
- feat: add `CustomerCard.Update` and `CardToken` raw card fields ([#262](https://github.com/mercadopago/sdk-dotnet/pull/262))
- feat: add `GetDevices`, `ChangeDeviceOperatingMode`, `GetPaymentIntentList`, `GetPaymentIntentStatus` to `PointClient`; `Search` to `PreferenceClient`; `Update` to `AdvancedPaymentClient` ([#262](https://github.com/mercadopago/sdk-dotnet/pull/262))
- fix(order): add `JsonProperty` for `previous_transaction_reference` serialization ([#262](https://github.com/mercadopago/sdk-dotnet/pull/262))
- ci: standardize CI/CD workflows ([#268](https://github.com/mercadopago/sdk-dotnet/pull/268))
- ci: add mock-based unit tests ([#268](https://github.com/mercadopago/sdk-dotnet/pull/268))

## VERSION 3.4.0 - 2026-08-04
- feat: SDK ergonomics — typed exceptions, configurable retry and auto-pagination ([#265](https://github.com/mercadopago/sdk-dotnet/pull/265)). `MercadoPagoApiException` now has 12 specific subtypes per HTTP status code. Request options gain optional `MaxRetries`, `RetryOn`, `InitialDelayMs`, `MaxDelayMs` and `OnRetry` callback. New auto-pagination support on search endpoints.
- feat: add missing API methods — `DisbursementRefundClient.List()`, `AdvancedPaymentClient.Update()`, `CustomerCardClient.Update()`, `PaymentClient.Update()` ([#264](https://github.com/mercadopago/sdk-dotnet/pull/264))
- feat: add CREDENTIAL_ON_FILE messaging fields to Payment types ([#261](https://github.com/mercadopago/sdk-dotnet/pull/261)): `FirstTransaction`, `Storage`, `TransactionInitiator`, `Reference`
- fix: webhook `ToleranceSeconds` unit mismatch — `ts` header value compared in seconds against a millisecond clock ([#266](https://github.com/mercadopago/sdk-dotnet/pull/266))
- fix: `ConstantTimeEquals` error on multibyte v1 hash ([#266](https://github.com/mercadopago/sdk-dotnet/pull/266))
- fix(order): make `OrderPaymentMethod.Installments` nullable to prevent serialization errors for non-card payments (Pix, bank_transfer) ([#259](https://github.com/mercadopago/sdk-dotnet/pull/259))
- Bump `actions/checkout` to `v7.0.1` ([#263](https://github.com/mercadopago/sdk-dotnet/pull/263))
- Bump `actions/setup-dotnet` to `v6.0.0` ([#260](https://github.com/mercadopago/sdk-dotnet/pull/260))

## VERSION 3.3.0 - 2026-06-30
- PreApprovalPlan: subscription plan template management — Create, Get, Update, Search (`POST/GET/PUT /preapproval_plan`).
- Point: in-person payment intent management for Point devices — Create, Get, Cancel (`POST/GET/DELETE /point/integration-api/...`).
- Chargeback: read-only access to payment dispute records — Get, Search (`GET /v1/chargebacks`).
- DisbursementRefund: refund management for advanced (split) payments — ListAll, CreateAll, Create (`GET/POST /v1/advanced_payments/{id}/refunds`).

## VERSION 2.9.0
- Order: set default `capture_mode = "automatic_async"` and update fields/tests.
- Examples: fix `examples/Order/Create.cs` example.
- Examples: improve `examples/Order/Get.cs` (env vars, boleto, additional_info).
- Chore: remove `.idea` project files.
- Refactor: standardize messages to English and align .NET target version.
- Fix: null-safety when building error message in `MercadoPagoApiException`.

## VERSION 2.4.0
- Require .NET Framework 6.0 as minimum version.
- Avoid rethrowing exception that changes stack trace information.
- Add pre-commit.
- Add CHANGELOG file.
