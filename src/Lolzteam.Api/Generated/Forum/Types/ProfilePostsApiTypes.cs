// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Forum;

public static class ProfilePostsApiTypes
{
	public sealed record ProfilePostsListParams
	{
		/// <summary>
		/// Filter to get only posts from the specified user.
		/// </summary>
		[JsonPropertyName("posts_user_id")]
		public long? PostsUserId { get; init; }
		/// <summary>
		/// Page number of contents.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Number of contents in a page.
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; }
		/// <summary>
		/// List of fields to include.
		/// </summary>
		[JsonPropertyName("fields_include")]
		public List<ProfilePostsFieldsInclude>? FieldsInclude { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostsUserId is not null)
			{
				writer.WritePropertyName("posts_user_id"u8);
				writer.WriteNumberValue(PostsUserId.Value);
			}
			if (Page is not null)
			{
				writer.WritePropertyName("page"u8);
				writer.WriteNumberValue(Page.Value);
			}
			if (Limit is not null)
			{
				writer.WritePropertyName("limit"u8);
				writer.WriteNumberValue(Limit.Value);
			}
			if (FieldsInclude is not null)
			{
				writer.WritePropertyName("fields_include"u8);
				writer.WriteStartArray();
				foreach (var __w in FieldsInclude)
				{
					writer.WriteStringValue(__w.ToJsonValue());
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsListResponse(
		[property: JsonPropertyName("profile_posts")] List<Resp_ProfilePostModel> ProfilePosts,
		[property: JsonPropertyName("totalProfilePosts")] long TotalProfilePosts,
		[property: JsonPropertyName("canPostOnProfile")] bool CanPostOnProfile,
		[property: JsonPropertyName("links")] ProfilePostsListResponseLinks Links,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_ProfilePostModel> v0 = null!;
			long v1 = default;
			bool v2 = default;
			ProfilePostsListResponseLinks v3 = null!;
			Resp_SystemInfo v4 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("profile_posts"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_ProfilePostModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_ProfilePostModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_ProfilePostModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("totalProfilePosts"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("canPostOnProfile"u8))
				{
					reader.Read();
					v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("links"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v3 = ProfilePostsListResponseLinks.ReadFromReader(ref reader);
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
			return new ProfilePostsListResponse(v0, v1, v2, v3, v4);
		}
	}

public sealed record ProfilePostsListResponseLinks(
	[property: JsonPropertyName("pages")] long Pages,
	[property: JsonPropertyName("page")] long Page,
	[property: JsonPropertyName("next")] string Next
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ProfilePostsListResponseLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ProfilePostsListResponseLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("pages"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("page"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("next"u8))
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
		return new ProfilePostsListResponseLinks(v0, v1, v2);
	}
}

	public sealed record ProfilePostsGetResponse(
		[property: JsonPropertyName("profile_post")] Resp_ProfilePostModel ProfilePost,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ProfilePostModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("profile_post"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ProfilePostModel.ReadFromReader(ref reader);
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
			return new ProfilePostsGetResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsEditBody
	{
		/// <summary>
		/// New content of the profile post.
		/// </summary>
		[JsonPropertyName("post_body")]
		public string? PostBody { get; init; }
		/// <summary>
		/// Disable comments.
		/// </summary>
		[JsonPropertyName("disable_comments")]
		public bool? DisableComments { get; init; }
		[JsonPropertyName("message_state")]
		public MessageState? MessageState { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostBody is not null)
			{
				writer.WritePropertyName("post_body"u8);
				writer.WriteStringValue(PostBody);
			}
			if (DisableComments is not null)
			{
				writer.WritePropertyName("disable_comments"u8);
				writer.WriteBooleanValue(DisableComments.Value);
			}
			if (MessageState is not null)
			{
				writer.WritePropertyName("message_state"u8);
				writer.WriteStringValue(MessageState.Value.ToJsonValue());
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsEditResponse(
		[property: JsonPropertyName("profile_post")] Resp_ProfilePostModel ProfilePost,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsEditResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsEditResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ProfilePostModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("profile_post"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ProfilePostModel.ReadFromReader(ref reader);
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
			return new ProfilePostsEditResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsDeleteParams
	{
		/// <summary>
		/// Reason of the profile post removal.
		/// </summary>
		[JsonPropertyName("reason")]
		public string? Reason { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Reason is not null)
			{
				writer.WritePropertyName("reason"u8);
				writer.WriteStringValue(Reason);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsDeleteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProfilePostsDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record ProfilePostsReportReasonsResponse(
		[property: JsonPropertyName("reasons")] List<string> Reasons,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsReportReasonsResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsReportReasonsResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<string> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("reasons"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<string>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							var __item = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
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
			return new ProfilePostsReportReasonsResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsReportBody
	{
		/// <summary>
		/// Reason of the report.
		/// </summary>
		[JsonPropertyName("message")]
		public required string Message { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("message"u8);
			writer.WriteStringValue(Message);
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsReportResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsReportResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsReportResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProfilePostsReportResponse(v0, v1, v2);
		}
	}

	public sealed record ProfilePostsCreateBody
	{
		[JsonPropertyName("user_id")]
		public required Lolzteam.Api.Runtime.StringOrLong UserId { get; init; }
		/// <summary>
		/// Content of a profile post.
		/// </summary>
		[JsonPropertyName("post_body")]
		public required string PostBody { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("user_id"u8);
			UserId.WriteTo(writer);
			writer.WritePropertyName("post_body"u8);
			writer.WriteStringValue(PostBody);
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsCreateResponse(
		[property: JsonPropertyName("profile_post")] Resp_ProfilePostModel ProfilePost,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ProfilePostModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("profile_post"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ProfilePostModel.ReadFromReader(ref reader);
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
			return new ProfilePostsCreateResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsStickResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsStickResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsStickResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProfilePostsStickResponse(v0, v1, v2);
		}
	}

	public sealed record ProfilePostsUnstickResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsUnstickResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsUnstickResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProfilePostsUnstickResponse(v0, v1, v2);
		}
	}

	public sealed record ProfilePostsReactionsResponse(
		[property: JsonPropertyName("users")] List<ProfilePostsReactionsResponseUsers> Users,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsReactionsResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsReactionsResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<ProfilePostsReactionsResponseUsers> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("users"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ProfilePostsReactionsResponseUsers>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ProfilePostsReactionsResponseUsers __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ProfilePostsReactionsResponseUsers.ReadFromReader(ref reader);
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
			return new ProfilePostsReactionsResponse(v0, v1);
		}
	}

public sealed record ProfilePostsReactionsResponseUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ProfilePostsReactionsResponseUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ProfilePostsReactionsResponseUsers ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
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
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new ProfilePostsReactionsResponseUsers(v0, v1);
	}
}

	public sealed record ProfilePostsReactParams
	{
		/// <summary>
		/// Reaction ID.
		/// </summary>
		[JsonPropertyName("reaction_id")]
		public required long? ReactionId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ReactionId is not null)
			{
				writer.WritePropertyName("reaction_id"u8);
				writer.WriteNumberValue(ReactionId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsReactResponse(
		[property: JsonPropertyName("action")] string Action,
		[property: JsonPropertyName("reaction_id")] long? ReactionId,
		[property: JsonPropertyName("reactions")] Dictionary<string, long> Reactions,
		[property: JsonPropertyName("reaction_users")] List<ProfilePostsReactResponseReactionUsers> ReactionUsers,
		[property: JsonPropertyName("reaction_score")] long ReactionScore,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsReactResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsReactResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			long? v1 = default;
			Dictionary<string, long> v2 = null!;
			List<ProfilePostsReactResponseReactionUsers> v3 = null!;
			long v4 = default;
			Resp_SystemInfo v5 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("action"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("reaction_id"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
				}
				else if (reader.ValueTextEquals("reactions"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						var __dict = new Dictionary<string, long>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
						{
							if (reader.TokenType != JsonTokenType.PropertyName) continue;
							var __key = reader.GetString()!;
							reader.Read();
							var __val = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
							__dict[__key] = __val;
						}
						v2 = __dict;
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("reaction_users"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ProfilePostsReactResponseReactionUsers>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ProfilePostsReactResponseReactionUsers __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ProfilePostsReactResponseReactionUsers.ReadFromReader(ref reader);
							}
							else
							{
								reader.Skip();
							}
							__lst.Add(__item);
						}
						v3 = __lst;
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("reaction_score"u8))
				{
					reader.Read();
					v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("system_info"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v5 = Resp_SystemInfo.ReadFromReader(ref reader);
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
			return new ProfilePostsReactResponse(v0, v1, v2, v3, v4, v5);
		}
	}

public sealed record ProfilePostsReactResponseReactionUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("reaction_id")] long ReactionId,
	[property: JsonPropertyName("quantity")] long Quantity
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ProfilePostsReactResponseReactionUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ProfilePostsReactResponseReactionUsers ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		long v2 = default;
		long v3 = default;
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
			else if (reader.ValueTextEquals("reaction_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("quantity"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new ProfilePostsReactResponseReactionUsers(v0, v1, v2, v3);
	}
}

	public sealed record ProfilePostsCommentsListParams
	{
		/// <summary>
		/// ID of profile post.
		/// </summary>
		[JsonPropertyName("profile_post_id")]
		public long? ProfilePostId { get; init; }
		/// <summary>
		/// ID of a profile post comment.
		/// </summary>
		[JsonPropertyName("comment_id")]
		public long? CommentId { get; init; }
		/// <summary>
		/// ID of a profile post comment, comments that are in the same page with the specified comment will be returned.
		/// </summary>
		[JsonPropertyName("page_of_comment_id")]
		public long? PageOfCommentId { get; init; }
		/// <summary>
		/// Date to get older comments. Please note that this entry point does not support the page parameter but it still does support <b>limit</b>.
		/// </summary>
		[JsonPropertyName("before")]
		public long? Before { get; init; }
		/// <summary>
		/// Number of profile posts in a page.
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ProfilePostId is not null)
			{
				writer.WritePropertyName("profile_post_id"u8);
				writer.WriteNumberValue(ProfilePostId.Value);
			}
			if (CommentId is not null)
			{
				writer.WritePropertyName("comment_id"u8);
				writer.WriteNumberValue(CommentId.Value);
			}
			if (PageOfCommentId is not null)
			{
				writer.WritePropertyName("page_of_comment_id"u8);
				writer.WriteNumberValue(PageOfCommentId.Value);
			}
			if (Before is not null)
			{
				writer.WritePropertyName("before"u8);
				writer.WriteNumberValue(Before.Value);
			}
			if (Limit is not null)
			{
				writer.WritePropertyName("limit"u8);
				writer.WriteNumberValue(Limit.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsCommentsListResponse(
		[property: JsonPropertyName("comments")] List<Resp_ProfilePostCommentModel> Comments,
		[property: JsonPropertyName("comments_total")] long CommentsTotal,
		[property: JsonPropertyName("profile_post")] Resp_ProfilePostModel ProfilePost,
		[property: JsonPropertyName("timeline_user")] Resp_UserModel TimelineUser,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCommentsListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCommentsListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_ProfilePostCommentModel> v0 = null!;
			long v1 = default;
			Resp_ProfilePostModel v2 = null!;
			Resp_UserModel v3 = null!;
			Resp_SystemInfo v4 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comments"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_ProfilePostCommentModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_ProfilePostCommentModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_ProfilePostCommentModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("comments_total"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("profile_post"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = Resp_ProfilePostModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("timeline_user"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v3 = Resp_UserModel.ReadFromReader(ref reader);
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
			return new ProfilePostsCommentsListResponse(v0, v1, v2, v3, v4);
		}
	}

	public sealed record ProfilePostsCommentsCreateBody
	{
		/// <summary>
		/// Id of profile post.
		/// </summary>
		[JsonPropertyName("profile_post_id")]
		public required long? ProfilePostId { get; init; }
		/// <summary>
		/// Content of the new profile post comment.
		/// </summary>
		[JsonPropertyName("comment_body")]
		public required string CommentBody { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ProfilePostId is not null)
			{
				writer.WritePropertyName("profile_post_id"u8);
				writer.WriteNumberValue(ProfilePostId.Value);
			}
			writer.WritePropertyName("comment_body"u8);
			writer.WriteStringValue(CommentBody);
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsCommentsCreateResponse(
		[property: JsonPropertyName("comment")] Resp_ProfilePostCommentModel Comment,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCommentsCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCommentsCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ProfilePostCommentModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ProfilePostCommentModel.ReadFromReader(ref reader);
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
			return new ProfilePostsCommentsCreateResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsCommentsEditBody
	{
		/// <summary>
		/// Id of profile post comment.
		/// </summary>
		[JsonPropertyName("comment_id")]
		public required long? CommentId { get; init; }
		/// <summary>
		/// New content for the profile post comment.
		/// </summary>
		[JsonPropertyName("comment_body")]
		public required string CommentBody { get; init; }
		[JsonPropertyName("message_state")]
		public MessageState? MessageState { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (CommentId is not null)
			{
				writer.WritePropertyName("comment_id"u8);
				writer.WriteNumberValue(CommentId.Value);
			}
			writer.WritePropertyName("comment_body"u8);
			writer.WriteStringValue(CommentBody);
			if (MessageState is not null)
			{
				writer.WritePropertyName("message_state"u8);
				writer.WriteStringValue(MessageState.Value.ToJsonValue());
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsCommentsEditResponse(
		[property: JsonPropertyName("comment")] Resp_ProfilePostCommentModel Comment,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCommentsEditResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCommentsEditResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ProfilePostCommentModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ProfilePostCommentModel.ReadFromReader(ref reader);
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
			return new ProfilePostsCommentsEditResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsCommentsDeleteBody
	{
		/// <summary>
		/// Id of profile post comment.
		/// </summary>
		[JsonPropertyName("comment_id")]
		public required long? CommentId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (CommentId is not null)
			{
				writer.WritePropertyName("comment_id"u8);
				writer.WriteNumberValue(CommentId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsCommentsDeleteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCommentsDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCommentsDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProfilePostsCommentsDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record ProfilePostsCommentsGetResponse(
		[property: JsonPropertyName("comment")] Resp_ProfilePostCommentModel Comment,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCommentsGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCommentsGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ProfilePostCommentModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ProfilePostCommentModel.ReadFromReader(ref reader);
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
			return new ProfilePostsCommentsGetResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsCommentsReportReasonsParams
	{
		/// <summary>
		/// Id of profile post comment.
		/// </summary>
		[JsonPropertyName("comment_id")]
		public long? CommentId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (CommentId is not null)
			{
				writer.WritePropertyName("comment_id"u8);
				writer.WriteNumberValue(CommentId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsCommentsReportReasonsResponse(
		[property: JsonPropertyName("reasons")] List<string> Reasons,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCommentsReportReasonsResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCommentsReportReasonsResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<string> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("reasons"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<string>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							var __item = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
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
			return new ProfilePostsCommentsReportReasonsResponse(v0, v1);
		}
	}

	public sealed record ProfilePostsCommentsReportBody
	{
		/// <summary>
		/// Reason of the report.
		/// </summary>
		[JsonPropertyName("message")]
		public required string Message { get; init; }
		/// <summary>
		/// Id of profile post comment.
		/// </summary>
		[JsonPropertyName("comment_id")]
		public required long? CommentId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("message"u8);
			writer.WriteStringValue(Message);
			if (CommentId is not null)
			{
				writer.WritePropertyName("comment_id"u8);
				writer.WriteNumberValue(CommentId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ProfilePostsCommentsReportResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ProfilePostsCommentsReportResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ProfilePostsCommentsReportResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ProfilePostsCommentsReportResponse(v0, v1, v2);
		}
	}

}
