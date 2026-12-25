// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Market;

public static class PaymentsApiTypes
{
	public sealed record PaymentsInvoiceGetParams
	{
		/// <summary>
		/// Invoice ID.
		/// </summary>
		[JsonPropertyName("invoice_id")]
		public long? InvoiceId { get; init; }
		/// <summary>
		/// Payment ID.
		/// </summary>
		[JsonPropertyName("payment_id")]
		public string? PaymentId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (InvoiceId is not null)
			{
				writer.WritePropertyName("invoice_id"u8);
				writer.WriteNumberValue(InvoiceId.Value);
			}
			if (PaymentId is not null)
			{
				writer.WritePropertyName("payment_id"u8);
				writer.WriteStringValue(PaymentId);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsInvoiceGetResponse(
		[property: JsonPropertyName("invoice")] InvoiceModel Invoice,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsInvoiceGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsInvoiceGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			InvoiceModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("invoice"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = InvoiceModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsInvoiceGetResponse(v0, v1);
		}
	}

	public sealed record PaymentsInvoiceCreateBody
	{
		[JsonPropertyName("currency")]
		public required Currency Currency { get; init; }
		/// <summary>
		/// Invoice amount.
		/// </summary>
		[JsonPropertyName("amount")]
		public required double? Amount { get; init; }
		/// <summary>
		/// Payment ID in your system (must be unique within the merchant / invoices).
		/// </summary>
		[JsonPropertyName("payment_id")]
		public required string PaymentId { get; init; }
		/// <summary>
		/// Comment to the invoice.
		/// </summary>
		[JsonPropertyName("comment")]
		public required string Comment { get; init; }
		/// <summary>
		/// URL to redirect to after successful payment.
		/// </summary>
		[JsonPropertyName("url_success")]
		public required string UrlSuccess { get; init; }
		/// <summary>
		/// Callback url.
		/// </summary>
		[JsonPropertyName("url_callback")]
		public string? UrlCallback { get; init; }
		/// <summary>
		/// Merchant ID.
		/// </summary>
		[JsonPropertyName("merchant_id")]
		public required long? MerchantId { get; init; }
		/// <summary>
		/// Telegram User ID for which the invoice was created.
		/// </summary>
		[JsonPropertyName("required_telegram_id")]
		public long? RequiredTelegramId { get; init; }
		/// <summary>
		/// Telegram Username (including @) for which the invoice was created (if any).
		/// </summary>
		[JsonPropertyName("required_telegram_username")]
		public string? RequiredTelegramUsername { get; init; }
		/// <summary>
		/// Invoice lifetime.
		/// <para/>
		/// Default: <c>3600</c>
		/// </summary>
		[JsonPropertyName("lifetime")]
		public double? Lifetime { get; init; } = 3600;
		/// <summary>
		/// Additional information for you.
		/// </summary>
		[JsonPropertyName("additional_data")]
		public string? AdditionalData { get; init; }
		/// <summary>
		/// Create a test invoice.
		/// </summary>
		[JsonPropertyName("is_test")]
		public bool? IsTest { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("currency"u8);
			writer.WriteStringValue(Currency.ToJsonValue());
			if (Amount is not null)
			{
				writer.WritePropertyName("amount"u8);
				writer.WriteNumberValue(Amount.Value);
			}
			writer.WritePropertyName("payment_id"u8);
			writer.WriteStringValue(PaymentId);
			writer.WritePropertyName("comment"u8);
			writer.WriteStringValue(Comment);
			writer.WritePropertyName("url_success"u8);
			writer.WriteStringValue(UrlSuccess);
			if (UrlCallback is not null)
			{
				writer.WritePropertyName("url_callback"u8);
				writer.WriteStringValue(UrlCallback);
			}
			if (MerchantId is not null)
			{
				writer.WritePropertyName("merchant_id"u8);
				writer.WriteNumberValue(MerchantId.Value);
			}
			if (RequiredTelegramId is not null)
			{
				writer.WritePropertyName("required_telegram_id"u8);
				writer.WriteNumberValue(RequiredTelegramId.Value);
			}
			if (RequiredTelegramUsername is not null)
			{
				writer.WritePropertyName("required_telegram_username"u8);
				writer.WriteStringValue(RequiredTelegramUsername);
			}
			if (Lifetime is not null)
			{
				writer.WritePropertyName("lifetime"u8);
				writer.WriteNumberValue(Lifetime.Value);
			}
			if (AdditionalData is not null)
			{
				writer.WritePropertyName("additional_data"u8);
				writer.WriteStringValue(AdditionalData);
			}
			if (IsTest is not null)
			{
				writer.WritePropertyName("is_test"u8);
				writer.WriteBooleanValue(IsTest.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsInvoiceCreateResponse(
		[property: JsonPropertyName("invoice")] InvoiceModel Invoice,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsInvoiceCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsInvoiceCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			InvoiceModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("invoice"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = InvoiceModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsInvoiceCreateResponse(v0, v1);
		}
	}

	public sealed record PaymentsInvoiceListParams
	{
		/// <summary>
		/// The number of the page to display results from.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Currency of the created invoice.
		/// </summary>
		[JsonPropertyName("currency")]
		public Currency? Currency { get; init; }
		/// <summary>
		/// Status of the invoice.
		/// </summary>
		[JsonPropertyName("status")]
		public Status? Status { get; init; }
		/// <summary>
		/// Invoice amount.
		/// </summary>
		[JsonPropertyName("amount")]
		public double? Amount { get; init; }
		/// <summary>
		/// Merchant ID.
		/// </summary>
		[JsonPropertyName("merchant_id")]
		public long? MerchantId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Page is not null)
			{
				writer.WritePropertyName("page"u8);
				writer.WriteNumberValue(Page.Value);
			}
			if (Currency is not null)
			{
				writer.WritePropertyName("currency"u8);
				writer.WriteStringValue(Currency.Value.ToJsonValue());
			}
			if (Status is not null)
			{
				writer.WritePropertyName("status"u8);
				writer.WriteStringValue(Status.Value.ToJsonValue());
			}
			if (Amount is not null)
			{
				writer.WritePropertyName("amount"u8);
				writer.WriteNumberValue(Amount.Value);
			}
			if (MerchantId is not null)
			{
				writer.WritePropertyName("merchant_id"u8);
				writer.WriteNumberValue(MerchantId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsInvoiceListResponse(
		[property: JsonPropertyName("invoices")] List<InvoiceModel> Invoices,
		[property: JsonPropertyName("count")] long Count,
		[property: JsonPropertyName("page")] long Page,
		[property: JsonPropertyName("perPage")] long PerPage,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsInvoiceListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsInvoiceListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<InvoiceModel> v0 = null!;
			long v1 = default;
			long v2 = default;
			long v3 = default;
			Resp_SystemInfo v4 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("invoices"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<InvoiceModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							InvoiceModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = InvoiceModel.ReadFromReader(ref reader);
							}
							else
							{
								reader.Skip();
							}
							__lst.Add(__item);
						}
						v0 = __lst;
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("count"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("page"u8))
				{
					reader.Read();
					v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("perPage"u8))
				{
					reader.Read();
					v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v4 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsInvoiceListResponse(v0, v1, v2, v3, v4);
		}
	}

	public sealed record PaymentsInvoiceRefundBody
	{
		/// <summary>
		/// Invoice ID.
		/// </summary>
		[JsonPropertyName("invoice_id")]
		public required long? InvoiceId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (InvoiceId is not null)
			{
				writer.WritePropertyName("invoice_id"u8);
				writer.WriteNumberValue(InvoiceId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsInvoiceRefundResponse(
		[property: JsonPropertyName("invoice")] InvoiceModel Invoice,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsInvoiceRefundResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsInvoiceRefundResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			InvoiceModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("invoice"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = InvoiceModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsInvoiceRefundResponse(v0, v1);
		}
	}

	public sealed record PaymentsCurrencyResponse(
		[property: JsonPropertyName("currencyList")] PaymentsCurrencyResponseCurrencyList CurrencyList,
		[property: JsonPropertyName("lastUpdate")] long LastUpdate,
		[property: JsonPropertyName("visitorCurrency")] string VisitorCurrency,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsCurrencyResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsCurrencyResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			PaymentsCurrencyResponseCurrencyList v0 = null!;
			long v1 = default;
			string v2 = null!;
			Resp_SystemInfo v3 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("currencyList"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = PaymentsCurrencyResponseCurrencyList.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("lastUpdate"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("visitorCurrency"u8))
				{
					reader.Read();
					v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v3 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsCurrencyResponse(v0, v1, v2, v3);
		}
	}

public sealed record PaymentsCurrencyResponseCurrencyListBTC(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListBTC ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListBTC ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListBTC(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListETH(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListETH ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListETH ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListETH(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListBNB(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListBNB ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListBNB ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListBNB(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListBCH(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListBCH ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListBCH ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListBCH(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListXMR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListXMR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListXMR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListXMR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListSOL(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListSOL ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListSOL ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListSOL(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListLTC(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListLTC ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListLTC ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListLTC(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListDASH(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListDASH ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListDASH ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListDASH(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListTON(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListTON ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListTON ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListTON(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListUSDT(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListUSDT ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListUSDT ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListUSDT(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListMATIC(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListMATIC ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListMATIC ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListMATIC(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListTRX(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListTRX ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListTRX ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListTRX(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListDOGE(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListDOGE ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListDOGE ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListDOGE(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListKWD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListKWD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListKWD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListKWD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListGBP(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListGBP ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListGBP ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListGBP(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListCHF(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListCHF ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListCHF ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListCHF(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListEUR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListEUR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListEUR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListEUR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListUSD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListUSD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListUSD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListUSD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListSGD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListSGD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListSGD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListSGD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListCAD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListCAD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListCAD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListCAD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListAUD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListAUD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListAUD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListAUD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListNZD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListNZD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListNZD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListNZD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListBGN(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListBGN ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListBGN ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListBGN(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListGEL(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListGEL ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListGEL ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListGEL(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListILS(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListILS ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListILS ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListILS(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListQAR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListQAR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListQAR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListQAR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListPEN(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListPEN ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListPEN ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListPEN(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListAED(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListAED ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListAED ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListAED(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListSAR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListSAR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListSAR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListSAR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListPLN(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListPLN ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListPLN ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListPLN(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListMYR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListMYR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListMYR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListMYR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListRON(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListRON ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListRON ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListRON(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListBRL(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListBRL ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListBRL ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListBRL(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListDKK(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListDKK ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListDKK ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListDKK(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListCNY(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListCNY ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListCNY ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListCNY(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListHKD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListHKD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListHKD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListHKD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListSEK(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListSEK ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListSEK ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListSEK(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListNOK(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListNOK ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListNOK ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListNOK(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListZAR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListZAR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListZAR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListZAR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListMXN(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListMXN ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListMXN ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListMXN(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListCZK(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListCZK ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListCZK ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListCZK(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListTWD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListTWD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListTWD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListTWD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListTHB(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListTHB ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListTHB ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListTHB(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListTRY(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListTRY ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListTRY ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListTRY(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListUAH(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListUAH ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListUAH ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListUAH(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListUYU(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListUYU ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListUYU ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListUYU(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListPHP(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListPHP ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListPHP ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListPHP(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListINR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListINR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListINR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListINR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListRUB(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] long Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListRUB ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListRUB ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListRUB(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListRSD(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListRSD ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListRSD ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListRSD(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListJPY(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListJPY ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListJPY ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListJPY(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListHUF(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListHUF ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListHUF ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListHUF(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListKZT(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListKZT ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListKZT ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListKZT(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListCRC(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListCRC ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListCRC ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListCRC(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListCLP(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListCLP ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListCLP ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListCLP(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListARS(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListARS ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListARS ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListARS(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListKRW(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListKRW ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListKRW ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListKRW(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListCOP(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListCOP ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListCOP ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListCOP(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListIDR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListIDR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListIDR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListIDR(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyListVND(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("rate")] double Rate,
	[property: JsonPropertyName("formattedRate")] string FormattedRate,
	[property: JsonPropertyName("symbol")] string Symbol
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyListVND ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyListVND ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		double v1 = default;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("rate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("formattedRate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("symbol"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyListVND(v0, v1, v2, v3);
	}
}

public sealed record PaymentsCurrencyResponseCurrencyList(
	[property: JsonPropertyName("BTC")] PaymentsCurrencyResponseCurrencyListBTC BTC,
	[property: JsonPropertyName("ETH")] PaymentsCurrencyResponseCurrencyListETH ETH,
	[property: JsonPropertyName("BNB")] PaymentsCurrencyResponseCurrencyListBNB BNB,
	[property: JsonPropertyName("BCH")] PaymentsCurrencyResponseCurrencyListBCH BCH,
	[property: JsonPropertyName("XMR")] PaymentsCurrencyResponseCurrencyListXMR XMR,
	[property: JsonPropertyName("SOL")] PaymentsCurrencyResponseCurrencyListSOL SOL,
	[property: JsonPropertyName("LTC")] PaymentsCurrencyResponseCurrencyListLTC LTC,
	[property: JsonPropertyName("DASH")] PaymentsCurrencyResponseCurrencyListDASH DASH,
	[property: JsonPropertyName("TON")] PaymentsCurrencyResponseCurrencyListTON TON,
	[property: JsonPropertyName("USDT")] PaymentsCurrencyResponseCurrencyListUSDT USDT,
	[property: JsonPropertyName("MATIC")] PaymentsCurrencyResponseCurrencyListMATIC MATIC,
	[property: JsonPropertyName("TRX")] PaymentsCurrencyResponseCurrencyListTRX TRX,
	[property: JsonPropertyName("DOGE")] PaymentsCurrencyResponseCurrencyListDOGE DOGE,
	[property: JsonPropertyName("KWD")] PaymentsCurrencyResponseCurrencyListKWD KWD,
	[property: JsonPropertyName("GBP")] PaymentsCurrencyResponseCurrencyListGBP GBP,
	[property: JsonPropertyName("CHF")] PaymentsCurrencyResponseCurrencyListCHF CHF,
	[property: JsonPropertyName("EUR")] PaymentsCurrencyResponseCurrencyListEUR EUR,
	[property: JsonPropertyName("USD")] PaymentsCurrencyResponseCurrencyListUSD USD,
	[property: JsonPropertyName("SGD")] PaymentsCurrencyResponseCurrencyListSGD SGD,
	[property: JsonPropertyName("CAD")] PaymentsCurrencyResponseCurrencyListCAD CAD,
	[property: JsonPropertyName("AUD")] PaymentsCurrencyResponseCurrencyListAUD AUD,
	[property: JsonPropertyName("NZD")] PaymentsCurrencyResponseCurrencyListNZD NZD,
	[property: JsonPropertyName("BGN")] PaymentsCurrencyResponseCurrencyListBGN BGN,
	[property: JsonPropertyName("GEL")] PaymentsCurrencyResponseCurrencyListGEL GEL,
	[property: JsonPropertyName("ILS")] PaymentsCurrencyResponseCurrencyListILS ILS,
	[property: JsonPropertyName("QAR")] PaymentsCurrencyResponseCurrencyListQAR QAR,
	[property: JsonPropertyName("PEN")] PaymentsCurrencyResponseCurrencyListPEN PEN,
	[property: JsonPropertyName("AED")] PaymentsCurrencyResponseCurrencyListAED AED,
	[property: JsonPropertyName("SAR")] PaymentsCurrencyResponseCurrencyListSAR SAR,
	[property: JsonPropertyName("PLN")] PaymentsCurrencyResponseCurrencyListPLN PLN,
	[property: JsonPropertyName("MYR")] PaymentsCurrencyResponseCurrencyListMYR MYR,
	[property: JsonPropertyName("RON")] PaymentsCurrencyResponseCurrencyListRON RON,
	[property: JsonPropertyName("BRL")] PaymentsCurrencyResponseCurrencyListBRL BRL,
	[property: JsonPropertyName("DKK")] PaymentsCurrencyResponseCurrencyListDKK DKK,
	[property: JsonPropertyName("CNY")] PaymentsCurrencyResponseCurrencyListCNY CNY,
	[property: JsonPropertyName("HKD")] PaymentsCurrencyResponseCurrencyListHKD HKD,
	[property: JsonPropertyName("SEK")] PaymentsCurrencyResponseCurrencyListSEK SEK,
	[property: JsonPropertyName("NOK")] PaymentsCurrencyResponseCurrencyListNOK NOK,
	[property: JsonPropertyName("ZAR")] PaymentsCurrencyResponseCurrencyListZAR ZAR,
	[property: JsonPropertyName("MXN")] PaymentsCurrencyResponseCurrencyListMXN MXN,
	[property: JsonPropertyName("CZK")] PaymentsCurrencyResponseCurrencyListCZK CZK,
	[property: JsonPropertyName("TWD")] PaymentsCurrencyResponseCurrencyListTWD TWD,
	[property: JsonPropertyName("THB")] PaymentsCurrencyResponseCurrencyListTHB THB,
	[property: JsonPropertyName("TRY")] PaymentsCurrencyResponseCurrencyListTRY TRY,
	[property: JsonPropertyName("UAH")] PaymentsCurrencyResponseCurrencyListUAH UAH,
	[property: JsonPropertyName("UYU")] PaymentsCurrencyResponseCurrencyListUYU UYU,
	[property: JsonPropertyName("PHP")] PaymentsCurrencyResponseCurrencyListPHP PHP,
	[property: JsonPropertyName("INR")] PaymentsCurrencyResponseCurrencyListINR INR,
	[property: JsonPropertyName("RUB")] PaymentsCurrencyResponseCurrencyListRUB RUB,
	[property: JsonPropertyName("RSD")] PaymentsCurrencyResponseCurrencyListRSD RSD,
	[property: JsonPropertyName("JPY")] PaymentsCurrencyResponseCurrencyListJPY JPY,
	[property: JsonPropertyName("HUF")] PaymentsCurrencyResponseCurrencyListHUF HUF,
	[property: JsonPropertyName("KZT")] PaymentsCurrencyResponseCurrencyListKZT KZT,
	[property: JsonPropertyName("CRC")] PaymentsCurrencyResponseCurrencyListCRC CRC,
	[property: JsonPropertyName("CLP")] PaymentsCurrencyResponseCurrencyListCLP CLP,
	[property: JsonPropertyName("ARS")] PaymentsCurrencyResponseCurrencyListARS ARS,
	[property: JsonPropertyName("KRW")] PaymentsCurrencyResponseCurrencyListKRW KRW,
	[property: JsonPropertyName("COP")] PaymentsCurrencyResponseCurrencyListCOP COP,
	[property: JsonPropertyName("IDR")] PaymentsCurrencyResponseCurrencyListIDR IDR,
	[property: JsonPropertyName("VND")] PaymentsCurrencyResponseCurrencyListVND VND
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsCurrencyResponseCurrencyList ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsCurrencyResponseCurrencyList ReadFromReader(ref Utf8JsonReader reader)
	{
		PaymentsCurrencyResponseCurrencyListBTC v0 = null!;
		PaymentsCurrencyResponseCurrencyListETH v1 = null!;
		PaymentsCurrencyResponseCurrencyListBNB v2 = null!;
		PaymentsCurrencyResponseCurrencyListBCH v3 = null!;
		PaymentsCurrencyResponseCurrencyListXMR v4 = null!;
		PaymentsCurrencyResponseCurrencyListSOL v5 = null!;
		PaymentsCurrencyResponseCurrencyListLTC v6 = null!;
		PaymentsCurrencyResponseCurrencyListDASH v7 = null!;
		PaymentsCurrencyResponseCurrencyListTON v8 = null!;
		PaymentsCurrencyResponseCurrencyListUSDT v9 = null!;
		PaymentsCurrencyResponseCurrencyListMATIC v10 = null!;
		PaymentsCurrencyResponseCurrencyListTRX v11 = null!;
		PaymentsCurrencyResponseCurrencyListDOGE v12 = null!;
		PaymentsCurrencyResponseCurrencyListKWD v13 = null!;
		PaymentsCurrencyResponseCurrencyListGBP v14 = null!;
		PaymentsCurrencyResponseCurrencyListCHF v15 = null!;
		PaymentsCurrencyResponseCurrencyListEUR v16 = null!;
		PaymentsCurrencyResponseCurrencyListUSD v17 = null!;
		PaymentsCurrencyResponseCurrencyListSGD v18 = null!;
		PaymentsCurrencyResponseCurrencyListCAD v19 = null!;
		PaymentsCurrencyResponseCurrencyListAUD v20 = null!;
		PaymentsCurrencyResponseCurrencyListNZD v21 = null!;
		PaymentsCurrencyResponseCurrencyListBGN v22 = null!;
		PaymentsCurrencyResponseCurrencyListGEL v23 = null!;
		PaymentsCurrencyResponseCurrencyListILS v24 = null!;
		PaymentsCurrencyResponseCurrencyListQAR v25 = null!;
		PaymentsCurrencyResponseCurrencyListPEN v26 = null!;
		PaymentsCurrencyResponseCurrencyListAED v27 = null!;
		PaymentsCurrencyResponseCurrencyListSAR v28 = null!;
		PaymentsCurrencyResponseCurrencyListPLN v29 = null!;
		PaymentsCurrencyResponseCurrencyListMYR v30 = null!;
		PaymentsCurrencyResponseCurrencyListRON v31 = null!;
		PaymentsCurrencyResponseCurrencyListBRL v32 = null!;
		PaymentsCurrencyResponseCurrencyListDKK v33 = null!;
		PaymentsCurrencyResponseCurrencyListCNY v34 = null!;
		PaymentsCurrencyResponseCurrencyListHKD v35 = null!;
		PaymentsCurrencyResponseCurrencyListSEK v36 = null!;
		PaymentsCurrencyResponseCurrencyListNOK v37 = null!;
		PaymentsCurrencyResponseCurrencyListZAR v38 = null!;
		PaymentsCurrencyResponseCurrencyListMXN v39 = null!;
		PaymentsCurrencyResponseCurrencyListCZK v40 = null!;
		PaymentsCurrencyResponseCurrencyListTWD v41 = null!;
		PaymentsCurrencyResponseCurrencyListTHB v42 = null!;
		PaymentsCurrencyResponseCurrencyListTRY v43 = null!;
		PaymentsCurrencyResponseCurrencyListUAH v44 = null!;
		PaymentsCurrencyResponseCurrencyListUYU v45 = null!;
		PaymentsCurrencyResponseCurrencyListPHP v46 = null!;
		PaymentsCurrencyResponseCurrencyListINR v47 = null!;
		PaymentsCurrencyResponseCurrencyListRUB v48 = null!;
		PaymentsCurrencyResponseCurrencyListRSD v49 = null!;
		PaymentsCurrencyResponseCurrencyListJPY v50 = null!;
		PaymentsCurrencyResponseCurrencyListHUF v51 = null!;
		PaymentsCurrencyResponseCurrencyListKZT v52 = null!;
		PaymentsCurrencyResponseCurrencyListCRC v53 = null!;
		PaymentsCurrencyResponseCurrencyListCLP v54 = null!;
		PaymentsCurrencyResponseCurrencyListARS v55 = null!;
		PaymentsCurrencyResponseCurrencyListKRW v56 = null!;
		PaymentsCurrencyResponseCurrencyListCOP v57 = null!;
		PaymentsCurrencyResponseCurrencyListIDR v58 = null!;
		PaymentsCurrencyResponseCurrencyListVND v59 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("BTC"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v0 = PaymentsCurrencyResponseCurrencyListBTC.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("ETH"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v1 = PaymentsCurrencyResponseCurrencyListETH.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("BNB"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v2 = PaymentsCurrencyResponseCurrencyListBNB.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("BCH"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v3 = PaymentsCurrencyResponseCurrencyListBCH.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("XMR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v4 = PaymentsCurrencyResponseCurrencyListXMR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("SOL"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v5 = PaymentsCurrencyResponseCurrencyListSOL.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("LTC"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v6 = PaymentsCurrencyResponseCurrencyListLTC.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("DASH"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v7 = PaymentsCurrencyResponseCurrencyListDASH.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("TON"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v8 = PaymentsCurrencyResponseCurrencyListTON.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("USDT"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v9 = PaymentsCurrencyResponseCurrencyListUSDT.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("MATIC"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v10 = PaymentsCurrencyResponseCurrencyListMATIC.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("TRX"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v11 = PaymentsCurrencyResponseCurrencyListTRX.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("DOGE"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v12 = PaymentsCurrencyResponseCurrencyListDOGE.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("KWD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v13 = PaymentsCurrencyResponseCurrencyListKWD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("GBP"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v14 = PaymentsCurrencyResponseCurrencyListGBP.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("CHF"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v15 = PaymentsCurrencyResponseCurrencyListCHF.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("EUR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v16 = PaymentsCurrencyResponseCurrencyListEUR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("USD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v17 = PaymentsCurrencyResponseCurrencyListUSD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("SGD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v18 = PaymentsCurrencyResponseCurrencyListSGD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("CAD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v19 = PaymentsCurrencyResponseCurrencyListCAD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("AUD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v20 = PaymentsCurrencyResponseCurrencyListAUD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("NZD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v21 = PaymentsCurrencyResponseCurrencyListNZD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("BGN"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v22 = PaymentsCurrencyResponseCurrencyListBGN.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("GEL"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v23 = PaymentsCurrencyResponseCurrencyListGEL.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("ILS"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v24 = PaymentsCurrencyResponseCurrencyListILS.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("QAR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v25 = PaymentsCurrencyResponseCurrencyListQAR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("PEN"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v26 = PaymentsCurrencyResponseCurrencyListPEN.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("AED"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v27 = PaymentsCurrencyResponseCurrencyListAED.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("SAR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v28 = PaymentsCurrencyResponseCurrencyListSAR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("PLN"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v29 = PaymentsCurrencyResponseCurrencyListPLN.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("MYR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v30 = PaymentsCurrencyResponseCurrencyListMYR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("RON"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v31 = PaymentsCurrencyResponseCurrencyListRON.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("BRL"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v32 = PaymentsCurrencyResponseCurrencyListBRL.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("DKK"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v33 = PaymentsCurrencyResponseCurrencyListDKK.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("CNY"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v34 = PaymentsCurrencyResponseCurrencyListCNY.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("HKD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v35 = PaymentsCurrencyResponseCurrencyListHKD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("SEK"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v36 = PaymentsCurrencyResponseCurrencyListSEK.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("NOK"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v37 = PaymentsCurrencyResponseCurrencyListNOK.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("ZAR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v38 = PaymentsCurrencyResponseCurrencyListZAR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("MXN"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v39 = PaymentsCurrencyResponseCurrencyListMXN.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("CZK"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v40 = PaymentsCurrencyResponseCurrencyListCZK.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("TWD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v41 = PaymentsCurrencyResponseCurrencyListTWD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("THB"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v42 = PaymentsCurrencyResponseCurrencyListTHB.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("TRY"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v43 = PaymentsCurrencyResponseCurrencyListTRY.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("UAH"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v44 = PaymentsCurrencyResponseCurrencyListUAH.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("UYU"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v45 = PaymentsCurrencyResponseCurrencyListUYU.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("PHP"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v46 = PaymentsCurrencyResponseCurrencyListPHP.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("INR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v47 = PaymentsCurrencyResponseCurrencyListINR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("RUB"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v48 = PaymentsCurrencyResponseCurrencyListRUB.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("RSD"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v49 = PaymentsCurrencyResponseCurrencyListRSD.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("JPY"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v50 = PaymentsCurrencyResponseCurrencyListJPY.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("HUF"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v51 = PaymentsCurrencyResponseCurrencyListHUF.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("KZT"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v52 = PaymentsCurrencyResponseCurrencyListKZT.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("CRC"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v53 = PaymentsCurrencyResponseCurrencyListCRC.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("CLP"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v54 = PaymentsCurrencyResponseCurrencyListCLP.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("ARS"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v55 = PaymentsCurrencyResponseCurrencyListARS.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("KRW"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v56 = PaymentsCurrencyResponseCurrencyListKRW.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("COP"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v57 = PaymentsCurrencyResponseCurrencyListCOP.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("IDR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v58 = PaymentsCurrencyResponseCurrencyListIDR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("VND"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v59 = PaymentsCurrencyResponseCurrencyListVND.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsCurrencyResponseCurrencyList(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27, v28, v29, v30, v31, v32, v33, v34, v35, v36, v37, v38, v39, v40, v41, v42, v43, v44, v45, v46, v47, v48, v49, v50, v51, v52, v53, v54, v55, v56, v57, v58, v59);
	}
}

	public sealed record PaymentsBalanceListResponse(
		[property: JsonPropertyName("from")] PaymentsBalanceListResponseFrom From,
		[property: JsonPropertyName("to")] PaymentsBalanceListResponseTo To,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsBalanceListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsBalanceListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			PaymentsBalanceListResponseFrom v0 = null!;
			PaymentsBalanceListResponseTo v1 = null!;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("from"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = PaymentsBalanceListResponseFrom.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("to"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = PaymentsBalanceListResponseTo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsBalanceListResponse(v0, v1, v2);
		}
	}

public sealed record PaymentsBalanceListResponseFromBalance(
	[property: JsonPropertyName("balance")] string Balance,
	[property: JsonPropertyName("convertedBalance")] long ConvertedBalance,
	[property: JsonPropertyName("fullTitle")] string FullTitle,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("type")] string Type
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsBalanceListResponseFromBalance ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsBalanceListResponseFromBalance ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("convertedBalance"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("fullTitle"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("type"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsBalanceListResponseFromBalance(v0, v1, v2, v3, v4);
	}
}

public sealed record PaymentsBalanceListResponseFrom(
	[property: JsonPropertyName("balance")] PaymentsBalanceListResponseFromBalance Balance
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsBalanceListResponseFrom ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsBalanceListResponseFrom ReadFromReader(ref Utf8JsonReader reader)
	{
		PaymentsBalanceListResponseFromBalance v0 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v0 = PaymentsBalanceListResponseFromBalance.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsBalanceListResponseFrom(v0);
	}
}

public sealed record PaymentsBalanceListResponseTo(
	[property: JsonPropertyName("balance")] UserModel Balance
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsBalanceListResponseTo ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsBalanceListResponseTo ReadFromReader(ref Utf8JsonReader reader)
	{
		UserModel v0 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v0 = UserModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsBalanceListResponseTo(v0);
	}
}

	public sealed record PaymentsBalanceExchangeBody
	{
		/// <summary>
		/// Source balance type
		/// </summary>
		[JsonPropertyName("from_balance")]
		public required string FromBalance { get; init; }
		/// <summary>
		/// Target balance type
		/// </summary>
		[JsonPropertyName("to_balance")]
		public required string ToBalance { get; init; }
		/// <summary>
		/// Amount to exchange
		/// </summary>
		[JsonPropertyName("amount")]
		public required long? Amount { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("from_balance"u8);
			writer.WriteStringValue(FromBalance);
			writer.WritePropertyName("to_balance"u8);
			writer.WriteStringValue(ToBalance);
			if (Amount is not null)
			{
				writer.WritePropertyName("amount"u8);
				writer.WriteNumberValue(Amount.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsBalanceExchangeResponse(
		[property: JsonPropertyName("from")] PaymentsBalanceExchangeResponseFrom From,
		[property: JsonPropertyName("to")] PaymentsBalanceExchangeResponseTo To,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsBalanceExchangeResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsBalanceExchangeResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			PaymentsBalanceExchangeResponseFrom v0 = null!;
			PaymentsBalanceExchangeResponseTo v1 = null!;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("from"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = PaymentsBalanceExchangeResponseFrom.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("to"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = PaymentsBalanceExchangeResponseTo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsBalanceExchangeResponse(v0, v1, v2);
		}
	}

public sealed record PaymentsBalanceExchangeResponseFromBalance(
	[property: JsonPropertyName("balance")] string Balance,
	[property: JsonPropertyName("convertedBalance")] long ConvertedBalance,
	[property: JsonPropertyName("fullTitle")] string FullTitle,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("type")] string Type
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsBalanceExchangeResponseFromBalance ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsBalanceExchangeResponseFromBalance ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("convertedBalance"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("fullTitle"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("type"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsBalanceExchangeResponseFromBalance(v0, v1, v2, v3, v4);
	}
}

public sealed record PaymentsBalanceExchangeResponseFrom(
	[property: JsonPropertyName("balance")] PaymentsBalanceExchangeResponseFromBalance Balance
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsBalanceExchangeResponseFrom ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsBalanceExchangeResponseFrom ReadFromReader(ref Utf8JsonReader reader)
	{
		PaymentsBalanceExchangeResponseFromBalance v0 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v0 = PaymentsBalanceExchangeResponseFromBalance.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsBalanceExchangeResponseFrom(v0);
	}
}

public sealed record PaymentsBalanceExchangeResponseTo(
	[property: JsonPropertyName("balance")] UserModel Balance
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsBalanceExchangeResponseTo ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsBalanceExchangeResponseTo ReadFromReader(ref Utf8JsonReader reader)
	{
		UserModel v0 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v0 = UserModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsBalanceExchangeResponseTo(v0);
	}
}

	public sealed record PaymentsTransferBody
	{
		/// <summary>
		/// User id of receiver. If <b>user_id</b> specified, <b>username</b> is not required.
		/// </summary>
		[JsonPropertyName("user_id")]
		public long? UserId { get; init; }
		/// <summary>
		/// Username of receiver. If <b>username</b> specified, <b>user_id</b> is not required.
		/// </summary>
		[JsonPropertyName("username")]
		public string? Username { get; init; }
		/// <summary>
		/// Amount to send in your currency.
		/// </summary>
		[JsonPropertyName("amount")]
		public required long? Amount { get; init; }
		[JsonPropertyName("currency")]
		public required Currency Currency { get; init; }
		/// <summary>
		/// Transfer comment.
		/// </summary>
		[JsonPropertyName("comment")]
		public string? Comment { get; init; }
		/// <summary>
		/// Is the deal happening on Telegram? 
		/// </summary>
		[JsonPropertyName("telegram_deal")]
		public bool? TelegramDeal { get; init; }
		/// <summary>
		/// Telegram username of the user you are dialoguing with.
		/// </summary>
		[JsonPropertyName("telegram_username")]
		public string? TelegramUsername { get; init; }
		/// <summary>
		/// Hold transfer or not.
		/// </summary>
		[JsonPropertyName("transfer_hold")]
		public bool? TransferHold { get; init; }
		/// <summary>
		/// Hold length value.
		/// </summary>
		[JsonPropertyName("hold_length_value")]
		public long? HoldLengthValue { get; init; }
		/// <summary>
		/// Hold length option.
		/// </summary>
		[JsonPropertyName("hold_length_option")]
		public HoldLengthOption? HoldLengthOption { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (UserId is not null)
			{
				writer.WritePropertyName("user_id"u8);
				writer.WriteNumberValue(UserId.Value);
			}
			if (Username is not null)
			{
				writer.WritePropertyName("username"u8);
				writer.WriteStringValue(Username);
			}
			if (Amount is not null)
			{
				writer.WritePropertyName("amount"u8);
				writer.WriteNumberValue(Amount.Value);
			}
			writer.WritePropertyName("currency"u8);
			writer.WriteStringValue(Currency.ToJsonValue());
			if (Comment is not null)
			{
				writer.WritePropertyName("comment"u8);
				writer.WriteStringValue(Comment);
			}
			if (TelegramDeal is not null)
			{
				writer.WritePropertyName("telegram_deal"u8);
				writer.WriteBooleanValue(TelegramDeal.Value);
			}
			if (TelegramUsername is not null)
			{
				writer.WritePropertyName("telegram_username"u8);
				writer.WriteStringValue(TelegramUsername);
			}
			if (TransferHold is not null)
			{
				writer.WritePropertyName("transfer_hold"u8);
				writer.WriteBooleanValue(TransferHold.Value);
			}
			if (HoldLengthValue is not null)
			{
				writer.WritePropertyName("hold_length_value"u8);
				writer.WriteNumberValue(HoldLengthValue.Value);
			}
			if (HoldLengthOption is not null)
			{
				writer.WritePropertyName("hold_length_option"u8);
				writer.WriteStringValue(HoldLengthOption.Value.ToJsonValue());
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsTransferResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsTransferResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsTransferResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			string v1 = null!;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("status"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsTransferResponse(v0, v1, v2);
		}
	}

	public sealed record PaymentsFeeParams
	{
		/// <summary>
		/// Amount you want to send in your currency.
		/// </summary>
		[JsonPropertyName("amount")]
		public double? Amount { get; init; }
		/// <summary>
		/// Currencн.
		/// </summary>
		[JsonPropertyName("currency")]
		public required Currency Currency { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Amount is not null)
			{
				writer.WritePropertyName("amount"u8);
				writer.WriteNumberValue(Amount.Value);
			}
			writer.WritePropertyName("currency"u8);
			writer.WriteStringValue(Currency.ToJsonValue());
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsFeeResponse(
		[property: JsonPropertyName("commission_percentage")] long CommissionPercentage,
		[property: JsonPropertyName("spentCurrentMonth")] double SpentCurrentMonth,
		[property: JsonPropertyName("calculator")] PaymentsFeeResponseCalculator Calculator,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsFeeResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsFeeResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			long v0 = default;
			double v1 = default;
			PaymentsFeeResponseCalculator v2 = null!;
			Resp_SystemInfo v3 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("commission_percentage"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("spentCurrentMonth"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("calculator"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = PaymentsFeeResponseCalculator.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v3 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsFeeResponse(v0, v1, v2, v3);
		}
	}

public sealed record PaymentsFeeResponseCalculator(
	[property: JsonPropertyName("inputAmount")] long InputAmount,
	[property: JsonPropertyName("commissionAmount")] long CommissionAmount,
	[property: JsonPropertyName("totalOutputAmount")] long TotalOutputAmount
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsFeeResponseCalculator ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsFeeResponseCalculator ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("inputAmount"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("commissionAmount"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("totalOutputAmount"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsFeeResponseCalculator(v0, v1, v2);
	}
}

	public sealed record PaymentsCancelBody
	{
		/// <summary>
		/// Payment id.
		/// </summary>
		[JsonPropertyName("payment_id")]
		public required long? PaymentId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PaymentId is not null)
			{
				writer.WritePropertyName("payment_id"u8);
				writer.WriteNumberValue(PaymentId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsCancelResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsCancelResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsCancelResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			string v1 = null!;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("status"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsCancelResponse(v0, v1, v2);
		}
	}

	public sealed record PaymentsHistoryParams
	{
		/// <summary>
		/// Type of operation.
		/// </summary>
		[JsonPropertyName("type")]
		public PaymentsType? Type { get; init; }
		/// <summary>
		/// Minimal price of account (Inclusive).
		/// </summary>
		[JsonPropertyName("pmin")]
		public double? Pmin { get; init; }
		/// <summary>
		/// Maximum price of account (Inclusive).
		/// </summary>
		[JsonPropertyName("pmax")]
		public double? Pmax { get; init; }
		/// <summary>
		/// Currency.
		/// </summary>
		[JsonPropertyName("currency")]
		public Currency? Currency { get; init; }
		/// <summary>
		/// The number of the page to display results from.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Id of the operation from which the result begins.
		/// </summary>
		[JsonPropertyName("operation_id_lt")]
		public long? OperationIdLt { get; init; }
		/// <summary>
		/// Username of user, which receive money from you.
		/// </summary>
		[JsonPropertyName("receiver")]
		public string? Receiver { get; init; }
		/// <summary>
		/// Username of user, which sent money to you.
		/// </summary>
		[JsonPropertyName("sender")]
		public string? Sender { get; init; }
		/// <summary>
		/// Returns payments that are done via API.
		/// </summary>
		[JsonPropertyName("is_api")]
		public bool? IsApi { get; init; }
		/// <summary>
		/// Start date of operation (RFC 3339 date format).
		/// </summary>
		[JsonPropertyName("startDate")]
		public string? StartDate { get; init; }
		/// <summary>
		/// End date of operation (RFC 3339 date format).
		/// </summary>
		[JsonPropertyName("endDate")]
		public string? EndDate { get; init; }
		/// <summary>
		/// Wallet, which used for money payouts.
		/// </summary>
		[JsonPropertyName("wallet")]
		public string? Wallet { get; init; }
		/// <summary>
		/// Comment for money transfers.
		/// </summary>
		[JsonPropertyName("comment")]
		public string? Comment { get; init; }
		/// <summary>
		/// Display hold operations.
		/// </summary>
		[JsonPropertyName("is_hold")]
		public bool? IsHold { get; init; }
		/// <summary>
		/// Display payment stats for selected period (outgoing value, incoming value).
		/// </summary>
		[JsonPropertyName("show_payment_stats")]
		public bool? ShowPaymentStats { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Type is not null)
			{
				writer.WritePropertyName("type"u8);
				writer.WriteStringValue(Type.Value.ToJsonValue());
			}
			if (Pmin is not null)
			{
				writer.WritePropertyName("pmin"u8);
				writer.WriteNumberValue(Pmin.Value);
			}
			if (Pmax is not null)
			{
				writer.WritePropertyName("pmax"u8);
				writer.WriteNumberValue(Pmax.Value);
			}
			if (Currency is not null)
			{
				writer.WritePropertyName("currency"u8);
				writer.WriteStringValue(Currency.Value.ToJsonValue());
			}
			if (Page is not null)
			{
				writer.WritePropertyName("page"u8);
				writer.WriteNumberValue(Page.Value);
			}
			if (OperationIdLt is not null)
			{
				writer.WritePropertyName("operation_id_lt"u8);
				writer.WriteNumberValue(OperationIdLt.Value);
			}
			if (Receiver is not null)
			{
				writer.WritePropertyName("receiver"u8);
				writer.WriteStringValue(Receiver);
			}
			if (Sender is not null)
			{
				writer.WritePropertyName("sender"u8);
				writer.WriteStringValue(Sender);
			}
			if (IsApi is not null)
			{
				writer.WritePropertyName("is_api"u8);
				writer.WriteBooleanValue(IsApi.Value);
			}
			if (StartDate is not null)
			{
				writer.WritePropertyName("startDate"u8);
				writer.WriteStringValue(StartDate);
			}
			if (EndDate is not null)
			{
				writer.WritePropertyName("endDate"u8);
				writer.WriteStringValue(EndDate);
			}
			if (Wallet is not null)
			{
				writer.WritePropertyName("wallet"u8);
				writer.WriteStringValue(Wallet);
			}
			if (Comment is not null)
			{
				writer.WritePropertyName("comment"u8);
				writer.WriteStringValue(Comment);
			}
			if (IsHold is not null)
			{
				writer.WritePropertyName("is_hold"u8);
				writer.WriteBooleanValue(IsHold.Value);
			}
			if (ShowPaymentStats is not null)
			{
				writer.WritePropertyName("show_payment_stats"u8);
				writer.WriteBooleanValue(ShowPaymentStats.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsHistoryResponse(
		[property: JsonPropertyName("payments")] Dictionary<string, PaymentsHistoryResponsePayments> Payments,
		[property: JsonPropertyName("perPage")] string PerPage,
		[property: JsonPropertyName("page")] long Page,
		[property: JsonPropertyName("pageNavLink")] string PageNavLink,
		[property: JsonPropertyName("pageNavParams")] PaymentsHistoryResponsePageNavParams PageNavParams,
		[property: JsonPropertyName("periodLabel")] string PeriodLabel,
		[property: JsonPropertyName("periodLabelPhrase")] string PeriodLabelPhrase,
		[property: JsonPropertyName("filterDatesDefault")] bool FilterDatesDefault,
		[property: JsonPropertyName("input")] PaymentsHistoryResponseInput Input,
		[property: JsonPropertyName("paymentStats")] JsonElement PaymentStats,
		[property: JsonPropertyName("hasNextPage")] bool HasNextPage,
		[property: JsonPropertyName("lastOperationId")] long LastOperationId,
		[property: JsonPropertyName("nextPageHref")] string NextPageHref,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsHistoryResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsHistoryResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Dictionary<string, PaymentsHistoryResponsePayments> v0 = null!;
			string v1 = null!;
			long v2 = default;
			string v3 = null!;
			PaymentsHistoryResponsePageNavParams v4 = null!;
			string v5 = null!;
			string v6 = null!;
			bool v7 = default;
			PaymentsHistoryResponseInput v8 = null!;
			JsonElement v9 = default;
			bool v10 = default;
			long v11 = default;
			string v12 = null!;
			Resp_SystemInfo v13 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("payments"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						var __dict = new Dictionary<string, PaymentsHistoryResponsePayments>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
						{
							if (reader.TokenType != JsonTokenType.PropertyName) continue;
							var __key = reader.GetString()!;
							reader.Read();
							PaymentsHistoryResponsePayments __val = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__val = PaymentsHistoryResponsePayments.ReadFromReader(ref reader);
							}
							else
							{
								reader.Skip();
							}
							__dict[__key] = __val;
						}
						v0 = __dict;
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("perPage"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("page"u8))
				{
					reader.Read();
					v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("pageNavLink"u8))
				{
					reader.Read();
					v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("pageNavParams"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v4 = PaymentsHistoryResponsePageNavParams.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("periodLabel"u8))
				{
					reader.Read();
					v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("periodLabelPhrase"u8))
				{
					reader.Read();
					v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("filterDatesDefault"u8))
				{
					reader.Read();
					v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("input"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v8 = PaymentsHistoryResponseInput.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("paymentStats"u8))
				{
					reader.Read();
					v9 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
				}
				else if (reader.ValueTextEquals("hasNextPage"u8))
				{
					reader.Read();
					v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("lastOperationId"u8))
				{
					reader.Read();
					v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("nextPageHref"u8))
				{
					reader.Read();
					v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v13 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsHistoryResponse(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13);
		}
	}

public sealed record PaymentsHistoryResponsePaymentsData(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("comment")] string Comment,
	[property: JsonPropertyName("fee")] long Fee,
	[property: JsonPropertyName("invoice_id")] long InvoiceId,
	[property: JsonPropertyName("is_test")] bool IsTest,
	[property: JsonPropertyName("payment_id")] string PaymentId,
	[property: JsonPropertyName("commentPlain")] string CommentPlain,
	[property: JsonPropertyName("is_banned")] long IsBanned,
	[property: JsonPropertyName("display_style_group_id")] long DisplayStyleGroupId,
	[property: JsonPropertyName("uniq_username_css")] string UniqUsernameCss,
	[property: JsonPropertyName("uniq_banner")] string UniqBanner,
	[property: JsonPropertyName("avatar_date")] long AvatarDate,
	[property: JsonPropertyName("user_group_id")] long UserGroupId,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("avatar")] string Avatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsHistoryResponsePaymentsData ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsHistoryResponsePaymentsData ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		long v3 = default;
		long v4 = default;
		bool v5 = default;
		string v6 = null!;
		string v7 = null!;
		long v8 = default;
		long v9 = default;
		string v10 = null!;
		string v11 = null!;
		long v12 = default;
		long v13 = default;
		string v14 = null!;
		string v15 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comment"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("fee"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("invoice_id"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_test"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("payment_id"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("commentPlain"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_style_group_id"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("uniq_username_css"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("uniq_banner"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar_date"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_group_id"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsHistoryResponsePaymentsData(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
	}
}

public sealed record PaymentsHistoryResponsePaymentsLabel(
	[property: JsonPropertyName("title")] string Title
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsHistoryResponsePaymentsLabel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsHistoryResponsePaymentsLabel ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsHistoryResponsePaymentsLabel(v0);
	}
}

public sealed record PaymentsHistoryResponsePaymentsMerchant(
	[property: JsonPropertyName("merchant_id")] long MerchantId,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("created_date")] long CreatedDate,
	[property: JsonPropertyName("secret_key")] string SecretKey,
	[property: JsonPropertyName("avatar_data")] string AvatarData,
	[property: JsonPropertyName("url")] string Url
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsHistoryResponsePaymentsMerchant ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsHistoryResponsePaymentsMerchant ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		long v2 = default;
		long v3 = default;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("merchant_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("name"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("created_date"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("secret_key"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar_data"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("url"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsHistoryResponsePaymentsMerchant(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record PaymentsHistoryResponsePaymentsUser(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("user_balance")] string UserBalance,
	[property: JsonPropertyName("user_hold")] string UserHold,
	[property: JsonPropertyName("user_balance_with_hold")] double UserBalanceWithHold
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsHistoryResponsePaymentsUser ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsHistoryResponsePaymentsUser ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		double v3 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_balance"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_hold"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_balance_with_hold"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsHistoryResponsePaymentsUser(v0, v1, v2, v3);
	}
}

public sealed record PaymentsHistoryResponsePayments(
	[property: JsonPropertyName("operation_id")] long OperationId,
	[property: JsonPropertyName("operation_date")] long OperationDate,
	[property: JsonPropertyName("operation_type")] string OperationType,
	[property: JsonPropertyName("outgoing_sum")] string OutgoingSum,
	[property: JsonPropertyName("incoming_sum")] string IncomingSum,
	[property: JsonPropertyName("item_id")] long ItemId,
	[property: JsonPropertyName("wallet")] string Wallet,
	[property: JsonPropertyName("is_finished")] long IsFinished,
	[property: JsonPropertyName("is_hold")] long IsHold,
	[property: JsonPropertyName("payment_system")] string PaymentSystem,
	[property: JsonPropertyName("data")] PaymentsHistoryResponsePaymentsData Data,
	[property: JsonPropertyName("hold_end_date")] long HoldEndDate,
	[property: JsonPropertyName("operation_end_date")] long OperationEndDate,
	[property: JsonPropertyName("api")] long Api,
	[property: JsonPropertyName("sum")] string Sum,
	[property: JsonPropertyName("payment_status")] string PaymentStatus,
	[property: JsonPropertyName("supportLink")] JsonElement SupportLink,
	[property: JsonPropertyName("paymentSystemIcons")] List<JsonElement> PaymentSystemIcons,
	[property: JsonPropertyName("canCancelPaidMailPayment")] bool CanCancelPaidMailPayment,
	[property: JsonPropertyName("canCancelBalanceTransfer")] bool CanCancelBalanceTransfer,
	[property: JsonPropertyName("canCancelBalancePayout")] bool CanCancelBalancePayout,
	[property: JsonPropertyName("canCancelBalanceHold")] bool CanCancelBalanceHold,
	[property: JsonPropertyName("canFinishBalanceTransfer")] bool CanFinishBalanceTransfer,
	[property: JsonPropertyName("canFinishBalancePayout")] bool CanFinishBalancePayout,
	[property: JsonPropertyName("canFinishBalanceHold")] bool CanFinishBalanceHold,
	[property: JsonPropertyName("label")] PaymentsHistoryResponsePaymentsLabel Label,
	[property: JsonPropertyName("merchant")] PaymentsHistoryResponsePaymentsMerchant Merchant,
	[property: JsonPropertyName("user")] PaymentsHistoryResponsePaymentsUser User
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsHistoryResponsePayments ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsHistoryResponsePayments ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		long v5 = default;
		string v6 = null!;
		long v7 = default;
		long v8 = default;
		string v9 = null!;
		PaymentsHistoryResponsePaymentsData v10 = null!;
		long v11 = default;
		long v12 = default;
		long v13 = default;
		string v14 = null!;
		string v15 = null!;
		JsonElement v16 = default;
		List<JsonElement> v17 = null!;
		bool v18 = default;
		bool v19 = default;
		bool v20 = default;
		bool v21 = default;
		bool v22 = default;
		bool v23 = default;
		bool v24 = default;
		PaymentsHistoryResponsePaymentsLabel v25 = null!;
		PaymentsHistoryResponsePaymentsMerchant v26 = null!;
		PaymentsHistoryResponsePaymentsUser v27 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("operation_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("operation_date"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("operation_type"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("outgoing_sum"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("incoming_sum"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("item_id"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("wallet"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("is_finished"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_hold"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("payment_system"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("data"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v10 = PaymentsHistoryResponsePaymentsData.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("hold_end_date"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("operation_end_date"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("api"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("sum"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("payment_status"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("supportLink"u8))
			{
				reader.Read();
				v16 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else if (reader.ValueTextEquals("paymentSystemIcons"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<JsonElement>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						var __item = JsonDocument.ParseValue(ref reader).RootElement.Clone();
						__lst.Add(__item);
					}
					v17 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("canCancelPaidMailPayment"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("canCancelBalanceTransfer"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("canCancelBalancePayout"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("canCancelBalanceHold"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("canFinishBalanceTransfer"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("canFinishBalancePayout"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("canFinishBalanceHold"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("label"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v25 = PaymentsHistoryResponsePaymentsLabel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("merchant"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v26 = PaymentsHistoryResponsePaymentsMerchant.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v27 = PaymentsHistoryResponsePaymentsUser.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsHistoryResponsePayments(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27);
	}
}

public sealed record PaymentsHistoryResponsePageNavParams(
	[property: JsonPropertyName("type")] string Type,
	[property: JsonPropertyName("startDate")] string StartDate,
	[property: JsonPropertyName("endDate")] string EndDate
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsHistoryResponsePageNavParams ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsHistoryResponsePageNavParams ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("type"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("startDate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("endDate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsHistoryResponsePageNavParams(v0, v1, v2);
	}
}

public sealed record PaymentsHistoryResponseInput(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("type")] string Type,
	[property: JsonPropertyName("startDate")] string StartDate,
	[property: JsonPropertyName("endDate")] string EndDate,
	[property: JsonPropertyName("page")] long Page,
	[property: JsonPropertyName("period_label")] string PeriodLabel,
	[property: JsonPropertyName("receiver")] string Receiver,
	[property: JsonPropertyName("sender")] string Sender,
	[property: JsonPropertyName("comment")] string Comment,
	[property: JsonPropertyName("pmin")] string Pmin,
	[property: JsonPropertyName("pmax")] string Pmax,
	[property: JsonPropertyName("category_id")] long CategoryId,
	[property: JsonPropertyName("wallet")] string Wallet,
	[property: JsonPropertyName("is_hold")] bool IsHold,
	[property: JsonPropertyName("currency")] string Currency,
	[property: JsonPropertyName("operation_id_lt")] long OperationIdLt
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsHistoryResponseInput ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsHistoryResponseInput ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		long v4 = default;
		string v5 = null!;
		string v6 = null!;
		string v7 = null!;
		string v8 = null!;
		string v9 = null!;
		string v10 = null!;
		long v11 = default;
		string v12 = null!;
		bool v13 = default;
		string v14 = null!;
		long v15 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("type"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("startDate"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("endDate"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("page"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("period_label"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("receiver"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sender"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comment"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("pmin"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("pmax"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("category_id"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("wallet"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("is_hold"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("currency"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("operation_id_lt"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsHistoryResponseInput(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
	}
}

	public sealed record PaymentsPayoutServicesResponse(
		[property: JsonPropertyName("systems")] List<PaymentsPayoutServicesResponseSystems> Systems,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsPayoutServicesResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsPayoutServicesResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<PaymentsPayoutServicesResponseSystems> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("systems"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<PaymentsPayoutServicesResponseSystems>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							PaymentsPayoutServicesResponseSystems __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = PaymentsPayoutServicesResponseSystems.ReadFromReader(ref reader);
							}
							else
							{
								reader.Skip();
							}
							__lst.Add(__item);
						}
						v0 = __lst;
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsPayoutServicesResponse(v0, v1);
		}
	}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersBEP20(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersBEP20 ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersBEP20 ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersBEP20(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersTRC20(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersTRC20 ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersTRC20 ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersTRC20(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersERC20(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersERC20 ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersERC20 ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersERC20(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersTRX(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersTRX ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersTRX ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersTRX(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersBTC(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersBTC ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersBTC ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersBTC(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersTON(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersTON ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersTON ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersTON(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersETH(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersETH ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersETH ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersETH(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersLTC(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersLTC ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersLTC ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersLTC(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersBNB(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersBNB ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersBNB ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersBNB(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersDASH(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersDASH ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersDASH ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersDASH(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersDOGE(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersDOGE ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersDOGE ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersDOGE(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersXMR(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersXMR ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersXMR ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersXMR(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersSOL(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersSOL ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersSOL ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersSOL(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProvidersBCH(
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isUnavailable")] bool IsUnavailable
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProvidersBCH ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProvidersBCH ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isUnavailable"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProvidersBCH(v0, v1);
	}
}

public sealed record PaymentsPayoutServicesResponseSystemsProviders(
	[property: JsonPropertyName("BEP20")] PaymentsPayoutServicesResponseSystemsProvidersBEP20 BEP20,
	[property: JsonPropertyName("TRC20")] PaymentsPayoutServicesResponseSystemsProvidersTRC20 TRC20,
	[property: JsonPropertyName("ERC20")] PaymentsPayoutServicesResponseSystemsProvidersERC20 ERC20,
	[property: JsonPropertyName("TRX")] PaymentsPayoutServicesResponseSystemsProvidersTRX TRX,
	[property: JsonPropertyName("BTC")] PaymentsPayoutServicesResponseSystemsProvidersBTC BTC,
	[property: JsonPropertyName("TON")] PaymentsPayoutServicesResponseSystemsProvidersTON TON,
	[property: JsonPropertyName("ETH")] PaymentsPayoutServicesResponseSystemsProvidersETH ETH,
	[property: JsonPropertyName("LTC")] PaymentsPayoutServicesResponseSystemsProvidersLTC LTC,
	[property: JsonPropertyName("BNB")] PaymentsPayoutServicesResponseSystemsProvidersBNB BNB,
	[property: JsonPropertyName("DASH")] PaymentsPayoutServicesResponseSystemsProvidersDASH DASH,
	[property: JsonPropertyName("DOGE")] PaymentsPayoutServicesResponseSystemsProvidersDOGE DOGE,
	[property: JsonPropertyName("XMR")] PaymentsPayoutServicesResponseSystemsProvidersXMR XMR,
	[property: JsonPropertyName("SOL")] PaymentsPayoutServicesResponseSystemsProvidersSOL SOL,
	[property: JsonPropertyName("BCH")] PaymentsPayoutServicesResponseSystemsProvidersBCH BCH
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystemsProviders ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystemsProviders ReadFromReader(ref Utf8JsonReader reader)
	{
		PaymentsPayoutServicesResponseSystemsProvidersBEP20 v0 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersTRC20 v1 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersERC20 v2 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersTRX v3 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersBTC v4 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersTON v5 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersETH v6 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersLTC v7 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersBNB v8 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersDASH v9 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersDOGE v10 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersXMR v11 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersSOL v12 = null!;
		PaymentsPayoutServicesResponseSystemsProvidersBCH v13 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("BEP20"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v0 = PaymentsPayoutServicesResponseSystemsProvidersBEP20.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("TRC20"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v1 = PaymentsPayoutServicesResponseSystemsProvidersTRC20.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("ERC20"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v2 = PaymentsPayoutServicesResponseSystemsProvidersERC20.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("TRX"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v3 = PaymentsPayoutServicesResponseSystemsProvidersTRX.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("BTC"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v4 = PaymentsPayoutServicesResponseSystemsProvidersBTC.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("TON"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v5 = PaymentsPayoutServicesResponseSystemsProvidersTON.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("ETH"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v6 = PaymentsPayoutServicesResponseSystemsProvidersETH.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("LTC"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v7 = PaymentsPayoutServicesResponseSystemsProvidersLTC.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("BNB"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v8 = PaymentsPayoutServicesResponseSystemsProvidersBNB.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("DASH"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v9 = PaymentsPayoutServicesResponseSystemsProvidersDASH.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("DOGE"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v10 = PaymentsPayoutServicesResponseSystemsProvidersDOGE.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("XMR"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v11 = PaymentsPayoutServicesResponseSystemsProvidersXMR.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("SOL"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v12 = PaymentsPayoutServicesResponseSystemsProvidersSOL.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("BCH"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v13 = PaymentsPayoutServicesResponseSystemsProvidersBCH.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystemsProviders(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13);
	}
}

public sealed record PaymentsPayoutServicesResponseSystems(
	[property: JsonPropertyName("system")] string System,
	[property: JsonPropertyName("commission")] string Commission,
	[property: JsonPropertyName("min")] long Min,
	[property: JsonPropertyName("max")] long Max,
	[property: JsonPropertyName("instant_payout")] bool InstantPayout,
	[property: JsonPropertyName("problematic_payout")] bool ProblematicPayout,
	[property: JsonPropertyName("is_unavailable")] bool IsUnavailable,
	[property: JsonPropertyName("p2p")] bool P2p,
	[property: JsonPropertyName("has_wallet")] bool HasWallet,
	[property: JsonPropertyName("providers")] PaymentsPayoutServicesResponseSystemsProviders Providers
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PaymentsPayoutServicesResponseSystems ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PaymentsPayoutServicesResponseSystems ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		long v2 = default;
		long v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		bool v7 = default;
		bool v8 = default;
		PaymentsPayoutServicesResponseSystemsProviders v9 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("system"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("commission"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("min"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("max"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("instant_payout"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("problematic_payout"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_unavailable"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("p2p"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("has_wallet"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("providers"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v9 = PaymentsPayoutServicesResponseSystemsProviders.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PaymentsPayoutServicesResponseSystems(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9);
	}
}

	public sealed record PaymentsPayoutBody
	{
		[JsonPropertyName("payment_system")]
		public required string PaymentSystem { get; init; }
		[JsonPropertyName("wallet")]
		public required string Wallet { get; init; }
		[JsonPropertyName("amount")]
		public required double? Amount { get; init; }
		[JsonPropertyName("currency")]
		public required Currency Currency { get; init; }
		[JsonPropertyName("include_fee")]
		public bool? IncludeFee { get; init; }
		[JsonPropertyName("extra")]
		public JsonElement? Extra { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("payment_system"u8);
			writer.WriteStringValue(PaymentSystem);
			writer.WritePropertyName("wallet"u8);
			writer.WriteStringValue(Wallet);
			if (Amount is not null)
			{
				writer.WritePropertyName("amount"u8);
				writer.WriteNumberValue(Amount.Value);
			}
			writer.WritePropertyName("currency"u8);
			writer.WriteStringValue(Currency.ToJsonValue());
			if (IncludeFee is not null)
			{
				writer.WritePropertyName("include_fee"u8);
				writer.WriteBooleanValue(IncludeFee.Value);
			}
			if (Extra is not null)
			{
				writer.WritePropertyName("extra"u8);
				Extra.Value.WriteTo(writer);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PaymentsPayoutResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PaymentsPayoutResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PaymentsPayoutResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string? v0 = default;
			string? v1 = default;
			Resp_SystemInfo? v2 = default;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("status"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
				}
				else if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = Resp_SystemInfo.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new PaymentsPayoutResponse(v0, v1, v2);
		}
	}

}
