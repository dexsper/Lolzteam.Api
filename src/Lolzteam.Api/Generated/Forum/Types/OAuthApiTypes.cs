// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Forum;

public static class OAuthApiTypes
{
	#if NET7_0_OR_GREATER
	[JsonDerivedType(typeof(OAuthTokenBodyClientCredentials), "client_credentials")]
	[JsonDerivedType(typeof(OAuthTokenBodyAuthorizationCode), "authorization_code")]
	[JsonDerivedType(typeof(OAuthTokenBodyRefreshToken), "refresh_token")]
	[JsonDerivedType(typeof(OAuthTokenBodyPassword), "password")]
	#endif
	public abstract record OAuthTokenBody
	{
		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public abstract void WriteTo(Utf8JsonWriter writer);
	}

	public sealed record OAuthTokenBodyClientCredentials : OAuthTokenBody
	{
		[JsonPropertyName("grant_type")]
		public string GrantType => "client_credentials";
		/// <summary>
		/// Client ID.
		/// </summary>
		[JsonPropertyName("client_id")]
		public required string ClientId { get; init; }
		/// <summary>
		/// Client secret.
		/// </summary>
		[JsonPropertyName("client_secret")]
		public required string ClientSecret { get; init; }
		/// <summary>
		/// Scope.
		/// </summary>
		[JsonPropertyName("scope")]
		public required JsonElement Scope { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public override void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("grant_type"u8);
			writer.WriteStringValue(GrantType);
			writer.WritePropertyName("client_id"u8);
			writer.WriteStringValue(ClientId);
			writer.WritePropertyName("client_secret"u8);
			writer.WriteStringValue(ClientSecret);
			writer.WritePropertyName("scope"u8);
			Scope.WriteTo(writer);
			writer.WriteEndObject();
		}
	}

	public sealed record OAuthTokenBodyAuthorizationCode : OAuthTokenBody
	{
		[JsonPropertyName("grant_type")]
		public string GrantType => "authorization_code";
		/// <summary>
		/// Authorization code.
		/// </summary>
		[JsonPropertyName("code")]
		public required string Code { get; init; }
		/// <summary>
		/// Client ID.
		/// </summary>
		[JsonPropertyName("client_id")]
		public required string ClientId { get; init; }
		/// <summary>
		/// Client secret.
		/// </summary>
		[JsonPropertyName("client_secret")]
		public required string ClientSecret { get; init; }
		/// <summary>
		/// Redirect URI.
		/// </summary>
		[JsonPropertyName("redirect_uri")]
		public required string RedirectUri { get; init; }
		/// <summary>
		/// Scope.
		/// </summary>
		[JsonPropertyName("scope")]
		public required JsonElement Scope { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public override void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("grant_type"u8);
			writer.WriteStringValue(GrantType);
			writer.WritePropertyName("code"u8);
			writer.WriteStringValue(Code);
			writer.WritePropertyName("client_id"u8);
			writer.WriteStringValue(ClientId);
			writer.WritePropertyName("client_secret"u8);
			writer.WriteStringValue(ClientSecret);
			writer.WritePropertyName("redirect_uri"u8);
			writer.WriteStringValue(RedirectUri);
			writer.WritePropertyName("scope"u8);
			Scope.WriteTo(writer);
			writer.WriteEndObject();
		}
	}

	public sealed record OAuthTokenBodyRefreshToken : OAuthTokenBody
	{
		[JsonPropertyName("grant_type")]
		public string GrantType => "refresh_token";
		/// <summary>
		/// Refresh token.
		/// </summary>
		[JsonPropertyName("refresh_token")]
		public required string RefreshToken { get; init; }
		/// <summary>
		/// Client ID.
		/// </summary>
		[JsonPropertyName("client_id")]
		public required string ClientId { get; init; }
		/// <summary>
		/// Client secret.
		/// </summary>
		[JsonPropertyName("client_secret")]
		public required string ClientSecret { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public override void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("grant_type"u8);
			writer.WriteStringValue(GrantType);
			writer.WritePropertyName("refresh_token"u8);
			writer.WriteStringValue(RefreshToken);
			writer.WritePropertyName("client_id"u8);
			writer.WriteStringValue(ClientId);
			writer.WritePropertyName("client_secret"u8);
			writer.WriteStringValue(ClientSecret);
			writer.WriteEndObject();
		}
	}

	public sealed record OAuthTokenBodyPassword : OAuthTokenBody
	{
		[JsonPropertyName("grant_type")]
		public string GrantType => "password";
		/// <summary>
		/// Account username/email.
		/// </summary>
		[JsonPropertyName("username")]
		public required string Username { get; init; }
		/// <summary>
		/// Account password.
		/// </summary>
		[JsonPropertyName("password")]
		public required string Password { get; init; }
		/// <summary>
		/// Client ID.
		/// </summary>
		[JsonPropertyName("client_id")]
		public required string ClientId { get; init; }
		/// <summary>
		/// Client secret.
		/// </summary>
		[JsonPropertyName("client_secret")]
		public required string ClientSecret { get; init; }
		/// <summary>
		/// Scope.
		/// </summary>
		[JsonPropertyName("scope")]
		public required JsonElement Scope { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public override void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("grant_type"u8);
			writer.WriteStringValue(GrantType);
			writer.WritePropertyName("username"u8);
			writer.WriteStringValue(Username);
			writer.WritePropertyName("password"u8);
			writer.WriteStringValue(Password);
			writer.WritePropertyName("client_id"u8);
			writer.WriteStringValue(ClientId);
			writer.WritePropertyName("client_secret"u8);
			writer.WriteStringValue(ClientSecret);
			writer.WritePropertyName("scope"u8);
			Scope.WriteTo(writer);
			writer.WriteEndObject();
		}
	}

	public sealed record OAuthTokenResponse(
		[property: JsonPropertyName("access_token")] string AccessToken,
		[property: JsonPropertyName("token_type")] string TokenType,
		[property: JsonPropertyName("expires_in")] long ExpiresIn,
		[property: JsonPropertyName("refresh_token")] string? RefreshToken,
		[property: JsonPropertyName("scope")] string? Scope
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static OAuthTokenResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static OAuthTokenResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			string v1 = null!;
			long v2 = default;
			string? v3 = default;
			string? v4 = default;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("access_token"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("token_type"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("expires_in"u8))
				{
					reader.Read();
					v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("refresh_token"u8))
				{
					reader.Read();
					v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
				}
				else if (reader.ValueTextEquals("scope"u8))
				{
					reader.Read();
					v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
				}
				else
				{
					reader.Read();
					reader.Skip();
				}
			}
			return new OAuthTokenResponse(v0, v1, v2, v3, v4);
		}
	}

}
