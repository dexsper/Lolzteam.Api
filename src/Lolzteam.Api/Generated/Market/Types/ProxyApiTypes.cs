// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Market;

public static class ProxyApiTypes
{
	public sealed record ProxyGetResponse(
		[property: JsonPropertyName("proxies")] List<ProxyGetResponseProxies> Proxies,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProxyGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProxyGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<ProxyGetResponseProxies> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("proxies"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ProxyGetResponseProxies>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ProxyGetResponseProxies __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ProxyGetResponseProxies.ReadFromReader(ref reader);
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
			return new ProxyGetResponse(v0, v1);
		}
	}

public sealed record ProxyGetResponseProxiesProxy(
	[property: JsonPropertyName("proxy_id")] long ProxyId,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("proxy_ip")] string ProxyIp,
	[property: JsonPropertyName("proxy_port")] long ProxyPort,
	[property: JsonPropertyName("proxy_user")] string ProxyUser,
	[property: JsonPropertyName("proxy_pass")] string ProxyPass,
	[property: JsonPropertyName("proxyString")] string ProxyString
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ProxyGetResponseProxiesProxy ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ProxyGetResponseProxiesProxy ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		string v2 = null!;
		long v3 = default;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("proxy_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("proxy_ip"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("proxy_port"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("proxy_user"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("proxy_pass"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("proxyString"u8))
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
		return new ProxyGetResponseProxiesProxy(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record ProxyGetResponseProxies(
	[property: JsonPropertyName("proxy")] ProxyGetResponseProxiesProxy Proxy
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ProxyGetResponseProxies ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ProxyGetResponseProxies ReadFromReader(ref Utf8JsonReader reader)
	{
		ProxyGetResponseProxiesProxy v0 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("proxy"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v0 = ProxyGetResponseProxiesProxy.ReadFromReader(ref reader);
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
		return new ProxyGetResponseProxies(v0);
	}
}

	public sealed record ProxyAddBody
	{
		/// <summary>
		/// Proxy ip or host. Required if <b>proxy_row</b> is not specified.
		/// </summary>
		[JsonPropertyName("proxy_ip")]
		public string? ProxyIp { get; init; }
		/// <summary>
		/// Proxy port. Required if <b>proxy_row</b> is not specified.
		/// </summary>
		[JsonPropertyName("proxy_port")]
		public long? ProxyPort { get; init; }
		/// <summary>
		/// Proxy username. Required if <b>proxy_row</b> is not specified.
		/// </summary>
		[JsonPropertyName("proxy_user")]
		public string? ProxyUser { get; init; }
		/// <summary>
		/// Proxy password. Required if <b>proxy_row</b> is not specified.
		/// </summary>
		[JsonPropertyName("proxy_pass")]
		public string? ProxyPass { get; init; }
		/// <summary>
		/// Proxy list in String format ip:port:user:pass. Each proxy must be start with new line (use \r\n separator)
		/// </summary>
		[JsonPropertyName("proxy_row")]
		public string? ProxyRow { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ProxyIp is not null)
			{
				writer.WritePropertyName("proxy_ip"u8);
				writer.WriteStringValue(ProxyIp);
			}
			if (ProxyPort is not null)
			{
				writer.WritePropertyName("proxy_port"u8);
				writer.WriteNumberValue(ProxyPort.Value);
			}
			if (ProxyUser is not null)
			{
				writer.WritePropertyName("proxy_user"u8);
				writer.WriteStringValue(ProxyUser);
			}
			if (ProxyPass is not null)
			{
				writer.WritePropertyName("proxy_pass"u8);
				writer.WriteStringValue(ProxyPass);
			}
			if (ProxyRow is not null)
			{
				writer.WritePropertyName("proxy_row"u8);
				writer.WriteStringValue(ProxyRow);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProxyAddResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProxyAddResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProxyAddResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProxyAddResponse(v0, v1, v2);
		}
	}

	public sealed record ProxyDeleteBody
	{
		/// <summary>
		/// Id of an existing proxy.
		/// </summary>
		[JsonPropertyName("proxy_id")]
		public long? ProxyId { get; init; }
		/// <summary>
		/// Delete all proxies.
		/// </summary>
		[JsonPropertyName("delete_all")]
		public bool? DeleteAll { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ProxyId is not null)
			{
				writer.WritePropertyName("proxy_id"u8);
				writer.WriteNumberValue(ProxyId.Value);
			}
			if (DeleteAll is not null)
			{
				writer.WritePropertyName("delete_all"u8);
				writer.WriteBooleanValue(DeleteAll.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProxyDeleteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProxyDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProxyDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProxyDeleteResponse(v0, v1, v2);
		}
	}

}
