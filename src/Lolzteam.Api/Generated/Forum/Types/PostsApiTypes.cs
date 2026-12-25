// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Forum;

public static class PostsApiTypes
{
	public sealed record PostsListParams
	{
		/// <summary>
		/// Id of the containing thread.
		/// </summary>
		[JsonPropertyName("thread_id")]
		public long? ThreadId { get; init; }
		/// <summary>
		/// Id of a post, posts that are in the same page with the specified post will be returned. <b>thread_id</b> may be skipped.
		/// </summary>
		[JsonPropertyName("page_of_post_id")]
		public long? PageOfPostId { get; init; }
		/// <summary>
		/// Page number of posts.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Number of posts in a page.
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; }
		/// <summary>
		/// Ordering of posts.
		/// </summary>
		[JsonPropertyName("order")]
		public PostsOrder? Order { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ThreadId is not null)
			{
				writer.WritePropertyName("thread_id"u8);
				writer.WriteNumberValue(ThreadId.Value);
			}
			if (PageOfPostId is not null)
			{
				writer.WritePropertyName("page_of_post_id"u8);
				writer.WriteNumberValue(PageOfPostId.Value);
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
			if (Order is not null)
			{
				writer.WritePropertyName("order"u8);
				writer.WriteStringValue(Order.Value.ToJsonValue());
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PostsListResponse(
		[property: JsonPropertyName("posts")] List<Resp_ThreadModel> Posts,
		[property: JsonPropertyName("thread")] Resp_ThreadModel Thread,
		[property: JsonPropertyName("posts_total")] long PostsTotal,
		[property: JsonPropertyName("links")] PostsListResponseLinks Links,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_ThreadModel> v0 = null!;
			Resp_ThreadModel v1 = null!;
			long v2 = default;
			PostsListResponseLinks v3 = null!;
			Resp_SystemInfo v4 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("posts"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_ThreadModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_ThreadModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_ThreadModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("thread"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = Resp_ThreadModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("posts_total"u8))
				{
					reader.Read();
					v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("links"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v3 = PostsListResponseLinks.ReadFromReader(ref reader);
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
			return new PostsListResponse(v0, v1, v2, v3, v4);
		}
	}

public sealed record PostsListResponseLinks(
	[property: JsonPropertyName("pages")] long Pages,
	[property: JsonPropertyName("page")] long Page
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PostsListResponseLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PostsListResponseLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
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
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PostsListResponseLinks(v0, v1);
	}
}

	public sealed record PostsCreateBody
	{
		/// <summary>
		/// Content of the new post.
		/// </summary>
		[JsonPropertyName("post_body")]
		public required string PostBody { get; init; }
		/// <summary>
		/// Id of the target thread. <b>quote<i>post</i>id</b> can be skipped if this parameter is provided.
		/// </summary>
		[JsonPropertyName("thread_id")]
		public long? ThreadId { get; init; }
		/// <summary>
		/// Id of the quote post. <b>thread_id</b> can be skipped if this parameter is provided.
		/// </summary>
		[JsonPropertyName("quote_post_id")]
		public long? QuotePostId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("post_body"u8);
			writer.WriteStringValue(PostBody);
			if (ThreadId is not null)
			{
				writer.WritePropertyName("thread_id"u8);
				writer.WriteNumberValue(ThreadId.Value);
			}
			if (QuotePostId is not null)
			{
				writer.WritePropertyName("quote_post_id"u8);
				writer.WriteNumberValue(QuotePostId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PostsCreateResponse(
		[property: JsonPropertyName("post")] Resp_PostModel Post,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_PostModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("post"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_PostModel.ReadFromReader(ref reader);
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
			return new PostsCreateResponse(v0, v1);
		}
	}

	public sealed record PostsGetResponse(
		[property: JsonPropertyName("post")] Resp_PostModel Post,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_PostModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("post"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_PostModel.ReadFromReader(ref reader);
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
			return new PostsGetResponse(v0, v1);
		}
	}

	public sealed record PostsEditBody
	{
		/// <summary>
		/// Content of the post.
		/// </summary>
		[JsonPropertyName("post_body")]
		public string? PostBody { get; init; }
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
			if (MessageState is not null)
			{
				writer.WritePropertyName("message_state"u8);
				writer.WriteStringValue(MessageState.Value.ToJsonValue());
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PostsEditResponse(
		[property: JsonPropertyName("post")] Resp_PostModel Post,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsEditResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsEditResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_PostModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("post"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_PostModel.ReadFromReader(ref reader);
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
			return new PostsEditResponse(v0, v1);
		}
	}

	public sealed record PostsDeleteBody
	{
		/// <summary>
		/// Reason of the post removal.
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

	public sealed record PostsDeleteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new PostsDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record PostsReactionsParams
	{
		/// <summary>
		/// Page number of users.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Number of users in a page.
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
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
			writer.WriteEndObject();
		}
	}

	public sealed record PostsReactionsResponse(
		[property: JsonPropertyName("users")] List<PostsReactionsResponseUsers> Users,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsReactionsResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsReactionsResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<PostsReactionsResponseUsers> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("users"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<PostsReactionsResponseUsers>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							PostsReactionsResponseUsers __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = PostsReactionsResponseUsers.ReadFromReader(ref reader);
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
			return new PostsReactionsResponse(v0, v1);
		}
	}

public sealed record PostsReactionsResponseUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PostsReactionsResponseUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PostsReactionsResponseUsers ReadFromReader(ref Utf8JsonReader reader)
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
		return new PostsReactionsResponseUsers(v0, v1);
	}
}

	public sealed record PostsReactParams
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

	public sealed record PostsReactResponse(
		[property: JsonPropertyName("action")] string Action,
		[property: JsonPropertyName("reaction_id")] long? ReactionId,
		[property: JsonPropertyName("reactions")] Dictionary<string, long> Reactions,
		[property: JsonPropertyName("reaction_users")] List<PostsReactResponseReactionUsers> ReactionUsers,
		[property: JsonPropertyName("reaction_score")] long ReactionScore,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsReactResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsReactResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			long? v1 = default;
			Dictionary<string, long> v2 = null!;
			List<PostsReactResponseReactionUsers> v3 = null!;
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
						var __lst = new List<PostsReactResponseReactionUsers>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							PostsReactResponseReactionUsers __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = PostsReactResponseReactionUsers.ReadFromReader(ref reader);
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
			return new PostsReactResponse(v0, v1, v2, v3, v4, v5);
		}
	}

public sealed record PostsReactResponseReactionUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("reaction_id")] long ReactionId,
	[property: JsonPropertyName("quantity")] long Quantity
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PostsReactResponseReactionUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PostsReactResponseReactionUsers ReadFromReader(ref Utf8JsonReader reader)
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
		return new PostsReactResponseReactionUsers(v0, v1, v2, v3);
	}
}

	public sealed record PostsReportReasonsResponse(
		[property: JsonPropertyName("reasons")] List<string> Reasons,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsReportReasonsResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsReportReasonsResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new PostsReportReasonsResponse(v0, v1);
		}
	}

	public sealed record PostsReportBody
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

	public sealed record PostsReportResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsReportResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsReportResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new PostsReportResponse(v0, v1, v2);
		}
	}

	public sealed record PostsCommentsGetParams
	{
		/// <summary>
		/// Id of a post.
		/// </summary>
		[JsonPropertyName("post_id")]
		public long? PostId { get; init; }
		/// <summary>
		/// Id of a post comment.
		/// </summary>
		[JsonPropertyName("post_comment_id")]
		public long? PostCommentId { get; init; }
		/// <summary>
		/// The time in milliseconds (e.g. 1652177794083) before last comment date.
		/// </summary>
		[JsonPropertyName("before")]
		public long? Before { get; init; }
		/// <summary>
		/// Comment id to get older comments.
		/// </summary>
		[JsonPropertyName("before_comment")]
		public long? BeforeComment { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostId is not null)
			{
				writer.WritePropertyName("post_id"u8);
				writer.WriteNumberValue(PostId.Value);
			}
			if (PostCommentId is not null)
			{
				writer.WritePropertyName("post_comment_id"u8);
				writer.WriteNumberValue(PostCommentId.Value);
			}
			if (Before is not null)
			{
				writer.WritePropertyName("before"u8);
				writer.WriteNumberValue(Before.Value);
			}
			if (BeforeComment is not null)
			{
				writer.WritePropertyName("before_comment"u8);
				writer.WriteNumberValue(BeforeComment.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PostsCommentsGetResponse(
		[property: JsonPropertyName("comments")] List<Resp_PostCommentModel> Comments,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsCommentsGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsCommentsGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_PostCommentModel> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comments"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_PostCommentModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_PostCommentModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_PostCommentModel.ReadFromReader(ref reader);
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
			return new PostsCommentsGetResponse(v0, v1);
		}
	}

	public sealed record PostsCommentsCreateBody
	{
		/// <summary>
		/// Id of post.
		/// </summary>
		[JsonPropertyName("post_id")]
		public required long? PostId { get; init; }
		/// <summary>
		/// Content of the a post comment.
		/// </summary>
		[JsonPropertyName("comment_body")]
		public required string CommentBody { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostId is not null)
			{
				writer.WritePropertyName("post_id"u8);
				writer.WriteNumberValue(PostId.Value);
			}
			writer.WritePropertyName("comment_body"u8);
			writer.WriteStringValue(CommentBody);
			writer.WriteEndObject();
		}
	}

	public sealed record PostsCommentsCreateResponse(
		[property: JsonPropertyName("comments")] List<Resp_PostCommentModel> Comments,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsCommentsCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsCommentsCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_PostCommentModel> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comments"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_PostCommentModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_PostCommentModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_PostCommentModel.ReadFromReader(ref reader);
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
			return new PostsCommentsCreateResponse(v0, v1);
		}
	}

	public sealed record PostsCommentsEditBody
	{
		/// <summary>
		/// Id of post.
		/// </summary>
		[JsonPropertyName("post_comment_id")]
		public required long? PostCommentId { get; init; }
		/// <summary>
		/// Content of the new post comment.
		/// </summary>
		[JsonPropertyName("comment_body")]
		public required string CommentBody { get; init; }
		[JsonPropertyName("message_state")]
		public MessageState? MessageState { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostCommentId is not null)
			{
				writer.WritePropertyName("post_comment_id"u8);
				writer.WriteNumberValue(PostCommentId.Value);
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

	public sealed record PostsCommentsEditResponse(
		[property: JsonPropertyName("comments")] List<Resp_PostCommentModel> Comments,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsCommentsEditResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsCommentsEditResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_PostCommentModel> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comments"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_PostCommentModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_PostCommentModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_PostCommentModel.ReadFromReader(ref reader);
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
			return new PostsCommentsEditResponse(v0, v1);
		}
	}

	public sealed record PostsCommentsDeleteBody
	{
		/// <summary>
		/// Id of post comment.
		/// </summary>
		[JsonPropertyName("post_comment_id")]
		public required long? PostCommentId { get; init; }
		/// <summary>
		/// Reason of a post comment removal.
		/// </summary>
		[JsonPropertyName("reason")]
		public string? Reason { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostCommentId is not null)
			{
				writer.WritePropertyName("post_comment_id"u8);
				writer.WriteNumberValue(PostCommentId.Value);
			}
			if (Reason is not null)
			{
				writer.WritePropertyName("reason"u8);
				writer.WriteStringValue(Reason);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PostsCommentsDeleteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsCommentsDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsCommentsDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new PostsCommentsDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record PostsCommentsReportReasonsParams
	{
		/// <summary>
		/// Id of post comment.
		/// </summary>
		[JsonPropertyName("post_comment_id")]
		public long? PostCommentId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostCommentId is not null)
			{
				writer.WritePropertyName("post_comment_id"u8);
				writer.WriteNumberValue(PostCommentId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record PostsCommentsReportReasonsResponse(
		[property: JsonPropertyName("reasons")] List<string> Reasons,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsCommentsReportReasonsResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsCommentsReportReasonsResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new PostsCommentsReportReasonsResponse(v0, v1);
		}
	}

	public sealed record PostsCommentsReportBody
	{
		/// <summary>
		/// Id of post comment.
		/// </summary>
		[JsonPropertyName("post_comment_id")]
		public required long? PostCommentId { get; init; }
		/// <summary>
		/// Reason of the report.
		/// </summary>
		[JsonPropertyName("message")]
		public required string Message { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (PostCommentId is not null)
			{
				writer.WritePropertyName("post_comment_id"u8);
				writer.WriteNumberValue(PostCommentId.Value);
			}
			writer.WritePropertyName("message"u8);
			writer.WriteStringValue(Message);
			writer.WriteEndObject();
		}
	}

	public sealed record PostsCommentsReportResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static PostsCommentsReportResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static PostsCommentsReportResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new PostsCommentsReportResponse(v0, v1, v2);
		}
	}

}
