// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Forum;

public static class ConversationsApiTypes
{
	public sealed record ConversationsListParams
	{
		/// <summary>
		/// Filter conversations by folder.
		/// </summary>
		[JsonPropertyName("folder")]
		public Folder? Folder { get; init; }
		/// <summary>
		/// Page number of conversations.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Number of conversations in a page.
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Folder is not null)
			{
				writer.WritePropertyName("folder"u8);
				writer.WriteStringValue(Folder.Value.ToJsonValue());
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
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsListResponse(
		[property: JsonPropertyName("conversations")] List<Resp_ConversationModel> Conversations,
		[property: JsonPropertyName("can_start")] bool CanStart,
		[property: JsonPropertyName("folders")] List<ConversationsListResponseFolders> Folders,
		[property: JsonPropertyName("links")] ConversationsListResponseLinks Links,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_ConversationModel> v0 = null!;
			bool v1 = default;
			List<ConversationsListResponseFolders> v2 = null!;
			ConversationsListResponseLinks v3 = null!;
			Resp_SystemInfo v4 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("conversations"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_ConversationModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_ConversationModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_ConversationModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("can_start"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("folders"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ConversationsListResponseFolders>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ConversationsListResponseFolders __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ConversationsListResponseFolders.ReadFromReader(ref reader);
							}
							else
							{
								reader.Skip();
							}
							__lst.Add(__item);
						}
						v2 = __lst;
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("links"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v3 = ConversationsListResponseLinks.ReadFromReader(ref reader);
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
			return new ConversationsListResponse(v0, v1, v2, v3, v4);
		}
	}

public sealed record ConversationsListResponseFolders(
	[property: JsonPropertyName("id")] string Id,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("name")] string Name
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ConversationsListResponseFolders ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ConversationsListResponseFolders ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("name"u8))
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
		return new ConversationsListResponseFolders(v0, v1, v2);
	}
}

public sealed record ConversationsListResponseLinks(
	[property: JsonPropertyName("pages")] long Pages,
	[property: JsonPropertyName("page")] long Page,
	[property: JsonPropertyName("next")] string Next
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ConversationsListResponseLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ConversationsListResponseLinks ReadFromReader(ref Utf8JsonReader reader)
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
		return new ConversationsListResponseLinks(v0, v1, v2);
	}
}

	public sealed record ConversationsCreateBody
	{
		/// <summary>
		/// Id of recipient. Required if <b>is_group=false</b>.
		/// </summary>
		[JsonPropertyName("recipient_id")]
		public long? RecipientId { get; init; }
		/// <summary>
		/// List of recipients username's. Max recipients count is 10. Required if <b>is_group=true</b>.
		/// </summary>
		[JsonPropertyName("recipients")]
		public List<string>? Recipients { get; init; }
		/// <summary>
		/// Is group. Set <b>false</b> if personal conversation, or set <b>true</b> if group.
		/// <para/>
		/// Default: <c>false</c>
		/// </summary>
		[JsonPropertyName("is_group")]
		public bool? IsGroup { get; init; } = false;
		/// <summary>
		/// The title of new conversation. Required if <b>is_group=1</b>.
		/// </summary>
		[JsonPropertyName("title")]
		public string? Title { get; init; }
		/// <summary>
		/// Open invite.
		/// </summary>
		[JsonPropertyName("open_invite")]
		public bool? OpenInvite { get; init; }
		/// <summary>
		/// Allow edit messages.
		/// </summary>
		[JsonPropertyName("allow_edit_messages")]
		public bool? AllowEditMessages { get; init; }
		/// <summary>
		/// Allow members to stick messages.
		/// </summary>
		[JsonPropertyName("allow_sticky_messages")]
		public bool? AllowStickyMessages { get; init; }
		/// <summary>
		/// Allow members to delete their own messages.
		/// </summary>
		[JsonPropertyName("allow_delete_own_messages")]
		public bool? AllowDeleteOwnMessages { get; init; }
		/// <summary>
		/// First message. Required if <b>is_group</b>=false
		/// </summary>
		[JsonPropertyName("message_body")]
		public string? MessageBody { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (RecipientId is not null)
			{
				writer.WritePropertyName("recipient_id"u8);
				writer.WriteNumberValue(RecipientId.Value);
			}
			if (Recipients is not null)
			{
				writer.WritePropertyName("recipients"u8);
				writer.WriteStartArray();
				foreach (var __w in Recipients)
				{
					writer.WriteStringValue(__w);
				}
				writer.WriteEndArray();
			}
			if (IsGroup is not null)
			{
				writer.WritePropertyName("is_group"u8);
				writer.WriteBooleanValue(IsGroup.Value);
			}
			if (Title is not null)
			{
				writer.WritePropertyName("title"u8);
				writer.WriteStringValue(Title);
			}
			if (OpenInvite is not null)
			{
				writer.WritePropertyName("open_invite"u8);
				writer.WriteBooleanValue(OpenInvite.Value);
			}
			if (AllowEditMessages is not null)
			{
				writer.WritePropertyName("allow_edit_messages"u8);
				writer.WriteBooleanValue(AllowEditMessages.Value);
			}
			if (AllowStickyMessages is not null)
			{
				writer.WritePropertyName("allow_sticky_messages"u8);
				writer.WriteBooleanValue(AllowStickyMessages.Value);
			}
			if (AllowDeleteOwnMessages is not null)
			{
				writer.WritePropertyName("allow_delete_own_messages"u8);
				writer.WriteBooleanValue(AllowDeleteOwnMessages.Value);
			}
			if (MessageBody is not null)
			{
				writer.WritePropertyName("message_body"u8);
				writer.WriteStringValue(MessageBody);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsCreateResponse(
		[property: JsonPropertyName("conversation")] Resp_ConversationModel Conversation,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ConversationModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("conversation"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ConversationModel.ReadFromReader(ref reader);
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
			return new ConversationsCreateResponse(v0, v1);
		}
	}

	public sealed record ConversationsUpdateBody
	{
		/// <summary>
		/// Id of conversation.
		/// </summary>
		[JsonPropertyName("conversation_id")]
		public required long? ConversationId { get; init; }
		/// <summary>
		/// New conversation title.
		/// </summary>
		[JsonPropertyName("title")]
		public string? Title { get; init; }
		/// <summary>
		/// Allow members to invite others.
		/// </summary>
		[JsonPropertyName("open_invite")]
		public bool? OpenInvite { get; init; }
		/// <summary>
		/// Make conversation history visible to new members.
		/// </summary>
		[JsonPropertyName("history_open")]
		public bool? HistoryOpen { get; init; }
		/// <summary>
		/// Allow members to edit their own messages.
		/// </summary>
		[JsonPropertyName("allow_edit_messages")]
		public bool? AllowEditMessages { get; init; }
		/// <summary>
		/// Allow members to stick messages.
		/// </summary>
		[JsonPropertyName("allow_sticky_messages")]
		public bool? AllowStickyMessages { get; init; }
		/// <summary>
		/// Allow members to delete their own messages.
		/// </summary>
		[JsonPropertyName("allow_delete_own_messages")]
		public bool? AllowDeleteOwnMessages { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ConversationId is not null)
			{
				writer.WritePropertyName("conversation_id"u8);
				writer.WriteNumberValue(ConversationId.Value);
			}
			if (Title is not null)
			{
				writer.WritePropertyName("title"u8);
				writer.WriteStringValue(Title);
			}
			if (OpenInvite is not null)
			{
				writer.WritePropertyName("open_invite"u8);
				writer.WriteBooleanValue(OpenInvite.Value);
			}
			if (HistoryOpen is not null)
			{
				writer.WritePropertyName("history_open"u8);
				writer.WriteBooleanValue(HistoryOpen.Value);
			}
			if (AllowEditMessages is not null)
			{
				writer.WritePropertyName("allow_edit_messages"u8);
				writer.WriteBooleanValue(AllowEditMessages.Value);
			}
			if (AllowStickyMessages is not null)
			{
				writer.WritePropertyName("allow_sticky_messages"u8);
				writer.WriteBooleanValue(AllowStickyMessages.Value);
			}
			if (AllowDeleteOwnMessages is not null)
			{
				writer.WritePropertyName("allow_delete_own_messages"u8);
				writer.WriteBooleanValue(AllowDeleteOwnMessages.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsUpdateResponse(
		[property: JsonPropertyName("conversation")] Resp_ConversationModel Conversation,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsUpdateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsUpdateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ConversationModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("conversation"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ConversationModel.ReadFromReader(ref reader);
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
			return new ConversationsUpdateResponse(v0, v1);
		}
	}

	public sealed record ConversationsDeleteBody
	{
		/// <summary>
		/// Id of conversation.
		/// </summary>
		[JsonPropertyName("conversation_id")]
		public required long? ConversationId { get; init; }
		/// <summary>
		/// Deletion type.
		/// </summary>
		[JsonPropertyName("delete_type")]
		public required DeleteType DeleteType { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ConversationId is not null)
			{
				writer.WritePropertyName("conversation_id"u8);
				writer.WriteNumberValue(ConversationId.Value);
			}
			writer.WritePropertyName("delete_type"u8);
			writer.WriteStringValue(DeleteType.ToJsonValue());
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsDeleteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsStartBody
	{
		[JsonPropertyName("user_id")]
		public required Lolzteam.Api.Runtime.StringOrLong UserId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("user_id"u8);
			UserId.WriteTo(writer);
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsStartResponse(
		[property: JsonPropertyName("conversation")] Resp_ConversationModel Conversation,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsStartResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsStartResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ConversationModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("conversation"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ConversationModel.ReadFromReader(ref reader);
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
			return new ConversationsStartResponse(v0, v1);
		}
	}

	public sealed record ConversationsSaveBody
	{
		/// <summary>
		/// Content url.
		/// </summary>
		[JsonPropertyName("link")]
		public required string Link { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("link"u8);
			writer.WriteStringValue(Link);
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsSaveResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsSaveResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsSaveResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsSaveResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsGetResponse(
		[property: JsonPropertyName("conversation")] Resp_ConversationModel Conversation,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ConversationModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("conversation"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ConversationModel.ReadFromReader(ref reader);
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
			return new ConversationsGetResponse(v0, v1);
		}
	}

	public sealed record ConversationsShareContentParams
	{
		/// <summary>
		/// Id of thread.
		/// </summary>
		[JsonPropertyName("thread_id")]
		public required long? ThreadId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ThreadId is not null)
			{
				writer.WritePropertyName("thread_id"u8);
				writer.WriteNumberValue(ThreadId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsShareContentResponse(
		[property: JsonPropertyName("content")] string Content,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsShareContentResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsShareContentResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("content"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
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
			return new ConversationsShareContentResponse(v0, v1);
		}
	}

	public sealed record ConversationsMessagesListParams
	{
		/// <summary>
		/// Page number of messages.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Number of messages in a page.
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; }
		/// <summary>
		/// Ordering of messages.
		/// </summary>
		[JsonPropertyName("order")]
		public ConversationsOrder? Order { get; init; }
		/// <summary>
		/// Date to get older messages.
		/// </summary>
		[JsonPropertyName("before")]
		public long? Before { get; init; }
		/// <summary>
		/// Date to get newer messages.
		/// </summary>
		[JsonPropertyName("after")]
		public long? After { get; init; }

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
			if (Order is not null)
			{
				writer.WritePropertyName("order"u8);
				writer.WriteStringValue(Order.Value.ToJsonValue());
			}
			if (Before is not null)
			{
				writer.WritePropertyName("before"u8);
				writer.WriteNumberValue(Before.Value);
			}
			if (After is not null)
			{
				writer.WritePropertyName("after"u8);
				writer.WriteNumberValue(After.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsMessagesListResponse(
		[property: JsonPropertyName("messages")] List<Resp_ConversationMessageModel> Messages,
		[property: JsonPropertyName("messages_total")] long MessagesTotal,
		[property: JsonPropertyName("links")] ConversationsMessagesListResponseLinks Links,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsMessagesListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsMessagesListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_ConversationMessageModel> v0 = null!;
			long v1 = default;
			ConversationsMessagesListResponseLinks v2 = null!;
			Resp_SystemInfo v3 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("messages"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_ConversationMessageModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_ConversationMessageModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_ConversationMessageModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("messages_total"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
				}
				else if (reader.ValueTextEquals("links"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = ConversationsMessagesListResponseLinks.ReadFromReader(ref reader);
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
			return new ConversationsMessagesListResponse(v0, v1, v2, v3);
		}
	}

public sealed record ConversationsMessagesListResponseLinks(
	[property: JsonPropertyName("pages")] long Pages,
	[property: JsonPropertyName("page")] long Page,
	[property: JsonPropertyName("next")] string Next
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ConversationsMessagesListResponseLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ConversationsMessagesListResponseLinks ReadFromReader(ref Utf8JsonReader reader)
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
		return new ConversationsMessagesListResponseLinks(v0, v1, v2);
	}
}

	public sealed record ConversationsMessagesCreateBody
	{
		/// <summary>
		/// ID of the message being replied to.
		/// </summary>
		[JsonPropertyName("reply_message_id")]
		public long? ReplyMessageId { get; init; }
		/// <summary>
		/// Content of the new message.
		/// </summary>
		[JsonPropertyName("message_body")]
		public required string MessageBody { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ReplyMessageId is not null)
			{
				writer.WritePropertyName("reply_message_id"u8);
				writer.WriteNumberValue(ReplyMessageId.Value);
			}
			writer.WritePropertyName("message_body"u8);
			writer.WriteStringValue(MessageBody);
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsMessagesCreateResponse(
		[property: JsonPropertyName("message")] Resp_ConversationMessageModel Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsMessagesCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsMessagesCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ConversationMessageModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ConversationMessageModel.ReadFromReader(ref reader);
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
			return new ConversationsMessagesCreateResponse(v0, v1);
		}
	}

	public sealed record ConversationsSearchBody
	{
		/// <summary>
		/// Search query string.
		/// </summary>
		[JsonPropertyName("q")]
		public string? Q { get; init; }
		/// <summary>
		/// Id of conversation.
		/// </summary>
		[JsonPropertyName("conversation_id")]
		public long? ConversationId { get; init; }
		/// <summary>
		/// Search for recipients.
		/// </summary>
		[JsonPropertyName("search_recipients")]
		public bool? SearchRecipients { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Q is not null)
			{
				writer.WritePropertyName("q"u8);
				writer.WriteStringValue(Q);
			}
			if (ConversationId is not null)
			{
				writer.WritePropertyName("conversation_id"u8);
				writer.WriteNumberValue(ConversationId.Value);
			}
			if (SearchRecipients is not null)
			{
				writer.WritePropertyName("search_recipients"u8);
				writer.WriteBooleanValue(SearchRecipients.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsSearchResponse(
		[property: JsonPropertyName("conversations")] List<Resp_ConversationModel> Conversations,
		[property: JsonPropertyName("recipients")] bool Recipients,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsSearchResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsSearchResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_ConversationModel> v0 = null!;
			bool v1 = default;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("conversations"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_ConversationModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_ConversationModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_ConversationModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("recipients"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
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
			return new ConversationsSearchResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsMessagesGetResponse(
		[property: JsonPropertyName("message")] Resp_ConversationModel Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsMessagesGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsMessagesGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ConversationModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ConversationModel.ReadFromReader(ref reader);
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
			return new ConversationsMessagesGetResponse(v0, v1);
		}
	}

	public sealed record ConversationsMessagesEditBody
	{
		/// <summary>
		/// New content of the message.
		/// </summary>
		[JsonPropertyName("message_body")]
		public required string MessageBody { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("message_body"u8);
			writer.WriteStringValue(MessageBody);
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsMessagesEditResponse(
		[property: JsonPropertyName("message")] Resp_ConversationModel Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsMessagesEditResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsMessagesEditResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ConversationModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ConversationModel.ReadFromReader(ref reader);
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
			return new ConversationsMessagesEditResponse(v0, v1);
		}
	}

	public sealed record ConversationsMessagesDeleteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsMessagesDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsMessagesDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsMessagesDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsInviteBody
	{
		/// <summary>
		/// List of recipients username's.
		/// </summary>
		[JsonPropertyName("recipients")]
		public required List<string> Recipients { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("recipients"u8);
			writer.WriteStartArray();
			foreach (var __w in Recipients)
			{
				writer.WriteStringValue(__w);
			}
			writer.WriteEndArray();
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsInviteResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsInviteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsInviteResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsInviteResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsKickBody
	{
		/// <summary>
		/// Id of user to kick from conversation.
		/// </summary>
		[JsonPropertyName("user_id")]
		public required long? UserId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (UserId is not null)
			{
				writer.WritePropertyName("user_id"u8);
				writer.WriteNumberValue(UserId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ConversationsKickResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsKickResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsKickResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsKickResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsReadResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsReadResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsReadResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsReadResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsReadAllResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsReadAllResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsReadAllResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsReadAllResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsMessagesStickResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsMessagesStickResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsMessagesStickResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsMessagesStickResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsMessagesUnstickResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsMessagesUnstickResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsMessagesUnstickResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsMessagesUnstickResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsStarResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsStarResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsStarResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsStarResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsUnstarResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsUnstarResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsUnstarResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsUnstarResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsAlertsEnableResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsAlertsEnableResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsAlertsEnableResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsAlertsEnableResponse(v0, v1, v2);
		}
	}

	public sealed record ConversationsAlertsDisableResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ConversationsAlertsDisableResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ConversationsAlertsDisableResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ConversationsAlertsDisableResponse(v0, v1, v2);
		}
	}

}
