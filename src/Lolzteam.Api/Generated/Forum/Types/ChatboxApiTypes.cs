// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Forum;

public static class ChatboxApiTypes
{
	public sealed record ChatboxIndexParams
	{
		/// <summary>
		/// Room id.
		/// </summary>
		[JsonPropertyName("room_id")]
		public RoomId? RoomId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (RoomId is not null)
			{
				writer.WritePropertyName("room_id"u8);
				writer.WriteNumberValue((long)RoomId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ChatboxIndexResponse(
		[property: JsonPropertyName("rooms")] List<ChatboxIndexResponseRooms> Rooms,
		[property: JsonPropertyName("ban")] JsonElement Ban,
		[property: JsonPropertyName("ignore")] List<Resp_UserModel> Ignore,
		[property: JsonPropertyName("permissions")] ChatboxIndexResponsePermissions Permissions,
		[property: JsonPropertyName("commands")] List<string> Commands,
		[property: JsonPropertyName("roomsOnline")] ChatboxIndexResponseRoomsOnline RoomsOnline,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxIndexResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxIndexResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<ChatboxIndexResponseRooms> v0 = null!;
			JsonElement v1 = default;
			List<Resp_UserModel> v2 = null!;
			ChatboxIndexResponsePermissions v3 = null!;
			List<string> v4 = null!;
			ChatboxIndexResponseRoomsOnline v5 = null!;
			Resp_SystemInfo v6 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("rooms"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ChatboxIndexResponseRooms>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ChatboxIndexResponseRooms __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ChatboxIndexResponseRooms.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("ban"u8))
				{
					reader.Read();
					v1 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
				}
				else if (reader.ValueTextEquals("ignore"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_UserModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_UserModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_UserModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("permissions"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v3 = ChatboxIndexResponsePermissions.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("commands"u8))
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
						v4 = __lst;
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("roomsOnline"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v5 = ChatboxIndexResponseRoomsOnline.ReadFromReader(ref reader);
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
						v6 = Resp_SystemInfo.ReadFromReader(ref reader);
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
			return new ChatboxIndexResponse(v0, v1, v2, v3, v4, v5, v6);
		}
	}

public sealed record ChatboxIndexResponseRooms(
	[property: JsonPropertyName("can_report")] bool CanReport,
	[property: JsonPropertyName("deal_id")] JsonElement DealId,
	[property: JsonPropertyName("eng")] bool Eng,
	[property: JsonPropertyName("market")] bool Market,
	[property: JsonPropertyName("room_id")] long RoomId,
	[property: JsonPropertyName("title")] string Title
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxIndexResponseRooms ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxIndexResponseRooms ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		JsonElement v1 = default;
		bool v2 = default;
		bool v3 = default;
		long v4 = default;
		string v5 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can_report"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("deal_id"u8))
			{
				reader.Read();
				v1 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else if (reader.ValueTextEquals("eng"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("market"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("room_id"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new ChatboxIndexResponseRooms(v0, v1, v2, v3, v4, v5);
	}
}

public sealed record ChatboxIndexResponsePermissions(
	[property: JsonPropertyName("viewMessages")] bool ViewMessages,
	[property: JsonPropertyName("viewAnyMessage")] bool ViewAnyMessage,
	[property: JsonPropertyName("editAnyMessage")] bool EditAnyMessage,
	[property: JsonPropertyName("deleteAnyMessage")] bool DeleteAnyMessage,
	[property: JsonPropertyName("ban")] bool Ban,
	[property: JsonPropertyName("postMessage")] bool PostMessage,
	[property: JsonPropertyName("report")] bool Report
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxIndexResponsePermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxIndexResponsePermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("viewMessages"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("viewAnyMessage"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("editAnyMessage"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("deleteAnyMessage"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("ban"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("postMessage"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new ChatboxIndexResponsePermissions(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record ChatboxIndexResponseRoomsOnline(
	[property: JsonPropertyName("chat:1")] long Chat_1,
	[property: JsonPropertyName("chat:2")] long Chat_2,
	[property: JsonPropertyName("chat:3")] long Chat_3,
	[property: JsonPropertyName("chat:4")] long Chat_4
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxIndexResponseRoomsOnline ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxIndexResponseRoomsOnline ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		long v3 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("chat:1"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("chat:2"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("chat:3"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("chat:4"u8))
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
		return new ChatboxIndexResponseRoomsOnline(v0, v1, v2, v3);
	}
}

	public sealed record ChatboxGetMessagesParams
	{
		/// <summary>
		/// Room id.
		/// </summary>
		[JsonPropertyName("room_id")]
		public required RoomId RoomId { get; init; }
		/// <summary>
		/// Message id to get older chat messages.
		/// </summary>
		[JsonPropertyName("before_message_id")]
		public long? BeforeMessageId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("room_id"u8);
			writer.WriteNumberValue((long)RoomId);
			if (BeforeMessageId is not null)
			{
				writer.WritePropertyName("before_message_id"u8);
				writer.WriteNumberValue(BeforeMessageId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ChatboxGetMessagesResponse(
		[property: JsonPropertyName("messages")] List<Resp_ChatboxMessageModel> Messages,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxGetMessagesResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxGetMessagesResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<Resp_ChatboxMessageModel> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("messages"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<Resp_ChatboxMessageModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							Resp_ChatboxMessageModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = Resp_ChatboxMessageModel.ReadFromReader(ref reader);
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
			return new ChatboxGetMessagesResponse(v0, v1);
		}
	}

	public sealed record ChatboxPostMessageBody
	{
		/// <summary>
		/// Room ID.
		/// </summary>
		[JsonPropertyName("room_id")]
		public required RoomId RoomId { get; init; }
		/// <summary>
		/// ID of the message being replied to.
		/// </summary>
		[JsonPropertyName("reply_message_id")]
		public long? ReplyMessageId { get; init; }
		/// <summary>
		/// Content of the chat message.
		/// </summary>
		[JsonPropertyName("message")]
		public required string Message { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("room_id"u8);
			writer.WriteNumberValue((long)RoomId);
			if (ReplyMessageId is not null)
			{
				writer.WritePropertyName("reply_message_id"u8);
				writer.WriteNumberValue(ReplyMessageId.Value);
			}
			writer.WritePropertyName("message"u8);
			writer.WriteStringValue(Message);
			writer.WriteEndObject();
		}
	}

	public sealed record ChatboxPostMessageResponse(
		[property: JsonPropertyName("message")] Resp_ChatboxMessageModel Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxPostMessageResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxPostMessageResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ChatboxMessageModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ChatboxMessageModel.ReadFromReader(ref reader);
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
			return new ChatboxPostMessageResponse(v0, v1);
		}
	}

	public sealed record ChatboxEditMessageBody
	{
		/// <summary>
		/// New content of the chat message.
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

	public sealed record ChatboxEditMessageResponse(
		[property: JsonPropertyName("message")] Resp_ChatboxMessageModel Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxEditMessageResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxEditMessageResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Resp_ChatboxMessageModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("message"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = Resp_ChatboxMessageModel.ReadFromReader(ref reader);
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
			return new ChatboxEditMessageResponse(v0, v1);
		}
	}

	public sealed record ChatboxDeleteMessageResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxDeleteMessageResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxDeleteMessageResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ChatboxDeleteMessageResponse(v0, v1, v2);
		}
	}

	public sealed record ChatboxOnlineParams
	{
		/// <summary>
		/// Room id.
		/// </summary>
		[JsonPropertyName("room_id")]
		public required RoomId RoomId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("room_id"u8);
			writer.WriteNumberValue((long)RoomId);
			writer.WriteEndObject();
		}
	}

	public sealed record ChatboxOnlineResponse(
		[property: JsonPropertyName("users")] List<ChatboxOnlineResponseUsers> Users,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxOnlineResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxOnlineResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<ChatboxOnlineResponseUsers> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("users"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ChatboxOnlineResponseUsers>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ChatboxOnlineResponseUsers __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ChatboxOnlineResponseUsers.ReadFromReader(ref reader);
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
			return new ChatboxOnlineResponse(v0, v1);
		}
	}

public sealed record ChatboxOnlineResponseUsersRenderedAvatars(
	[property: JsonPropertyName("l")] string L,
	[property: JsonPropertyName("m")] string M,
	[property: JsonPropertyName("s")] string S
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxOnlineResponseUsersRenderedAvatars ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxOnlineResponseUsersRenderedAvatars ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("l"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("m"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("s"u8))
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
		return new ChatboxOnlineResponseUsersRenderedAvatars(v0, v1, v2);
	}
}

public sealed record ChatboxOnlineResponseUsersRendered(
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("avatars")] ChatboxOnlineResponseUsersRenderedAvatars Avatars,
	[property: JsonPropertyName("link")] string Link
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxOnlineResponseUsersRendered ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxOnlineResponseUsersRendered ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		ChatboxOnlineResponseUsersRenderedAvatars v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatars"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v1 = ChatboxOnlineResponseUsersRenderedAvatars.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("link"u8))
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
		return new ChatboxOnlineResponseUsersRendered(v0, v1, v2);
	}
}

public sealed record ChatboxOnlineResponseUsersUniqBanner(
	[property: JsonPropertyName("banner_css")] string BannerCss,
	[property: JsonPropertyName("banner_text")] string BannerText,
	[property: JsonPropertyName("banner_icon")] string BannerIcon,
	[property: JsonPropertyName("username_icon")] string UsernameIcon
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxOnlineResponseUsersUniqBanner ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxOnlineResponseUsersUniqBanner ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("banner_css"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("banner_text"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("banner_icon"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("username_icon"u8))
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
		return new ChatboxOnlineResponseUsersUniqBanner(v0, v1, v2, v3);
	}
}

public sealed record ChatboxOnlineResponseUsers(
	[property: JsonPropertyName("avatar_date")] long AvatarDate,
	[property: JsonPropertyName("background_date")] long BackgroundDate,
	[property: JsonPropertyName("contest_count")] long ContestCount,
	[property: JsonPropertyName("custom_title")] string CustomTitle,
	[property: JsonPropertyName("display_banner_id")] long DisplayBannerId,
	[property: JsonPropertyName("display_icon_group_id")] long DisplayIconGroupId,
	[property: JsonPropertyName("display_style_group_id")] long DisplayStyleGroupId,
	[property: JsonPropertyName("is_admin")] bool IsAdmin,
	[property: JsonPropertyName("is_banned")] bool IsBanned,
	[property: JsonPropertyName("is_moderator")] bool IsModerator,
	[property: JsonPropertyName("is_staff")] bool IsStaff,
	[property: JsonPropertyName("last_activity")] long LastActivity,
	[property: JsonPropertyName("like2_count")] long Like2Count,
	[property: JsonPropertyName("like_count")] long LikeCount,
	[property: JsonPropertyName("message_count")] long MessageCount,
	[property: JsonPropertyName("register_date")] long RegisterDate,
	[property: JsonPropertyName("rendered")] ChatboxOnlineResponseUsersRendered Rendered,
	[property: JsonPropertyName("short_link")] string ShortLink,
	[property: JsonPropertyName("trophy_points")] long TrophyPoints,
	[property: JsonPropertyName("uniq_banner")] ChatboxOnlineResponseUsersUniqBanner UniqBanner,
	[property: JsonPropertyName("uniq_username_css")] string UniqUsernameCss,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxOnlineResponseUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxOnlineResponseUsers ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		string v3 = null!;
		long v4 = default;
		long v5 = default;
		long v6 = default;
		bool v7 = default;
		bool v8 = default;
		bool v9 = default;
		bool v10 = default;
		long v11 = default;
		long v12 = default;
		long v13 = default;
		long v14 = default;
		long v15 = default;
		ChatboxOnlineResponseUsersRendered v16 = null!;
		string v17 = null!;
		long v18 = default;
		ChatboxOnlineResponseUsersUniqBanner v19 = null!;
		string v20 = null!;
		long v21 = default;
		string v22 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("avatar_date"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("background_date"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("contest_count"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("custom_title"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("display_banner_id"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_icon_group_id"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_style_group_id"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_admin"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_moderator"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_staff"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_activity"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like2_count"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like_count"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_count"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("register_date"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("rendered"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v16 = ChatboxOnlineResponseUsersRendered.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("short_link"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("trophy_points"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("uniq_banner"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v19 = ChatboxOnlineResponseUsersUniqBanner.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("uniq_username_css"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new ChatboxOnlineResponseUsers(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22);
	}
}

	public sealed record ChatboxReportReasonsResponse(
		[property: JsonPropertyName("reasons")] List<string> Reasons,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxReportReasonsResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxReportReasonsResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ChatboxReportReasonsResponse(v0, v1);
		}
	}

	public sealed record ChatboxReportBody
	{
		/// <summary>
		/// Report reason.
		/// </summary>
		[JsonPropertyName("reason")]
		public required string Reason { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			writer.WritePropertyName("reason"u8);
			writer.WriteStringValue(Reason);
			writer.WriteEndObject();
		}
	}

	public sealed record ChatboxReportResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxReportResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxReportResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ChatboxReportResponse(v0, v1, v2);
		}
	}

	public sealed record ChatboxGetLeaderboardParams
	{
		/// <summary>
		/// Duration.
		/// </summary>
		[JsonPropertyName("duration")]
		public Duration? Duration { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Duration is not null)
			{
				writer.WritePropertyName("duration"u8);
				writer.WriteStringValue(Duration.Value.ToJsonValue());
			}
			writer.WriteEndObject();
		}
	}

	public sealed record ChatboxGetLeaderboardResponse(
		[property: JsonPropertyName("leaderboard")] List<ChatboxGetLeaderboardResponseLeaderboard> Leaderboard,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxGetLeaderboardResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxGetLeaderboardResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<ChatboxGetLeaderboardResponseLeaderboard> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("leaderboard"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ChatboxGetLeaderboardResponseLeaderboard>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ChatboxGetLeaderboardResponseLeaderboard __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ChatboxGetLeaderboardResponseLeaderboard.ReadFromReader(ref reader);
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
			return new ChatboxGetLeaderboardResponse(v0, v1);
		}
	}

public sealed record ChatboxGetLeaderboardResponseLeaderboardRenderedAvatars(
	[property: JsonPropertyName("l")] string L,
	[property: JsonPropertyName("m")] string M,
	[property: JsonPropertyName("s")] string S
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxGetLeaderboardResponseLeaderboardRenderedAvatars ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxGetLeaderboardResponseLeaderboardRenderedAvatars ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("l"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("m"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("s"u8))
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
		return new ChatboxGetLeaderboardResponseLeaderboardRenderedAvatars(v0, v1, v2);
	}
}

public sealed record ChatboxGetLeaderboardResponseLeaderboardRendered(
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("avatars")] ChatboxGetLeaderboardResponseLeaderboardRenderedAvatars Avatars,
	[property: JsonPropertyName("link")] string Link
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxGetLeaderboardResponseLeaderboardRendered ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxGetLeaderboardResponseLeaderboardRendered ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		ChatboxGetLeaderboardResponseLeaderboardRenderedAvatars v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatars"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v1 = ChatboxGetLeaderboardResponseLeaderboardRenderedAvatars.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("link"u8))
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
		return new ChatboxGetLeaderboardResponseLeaderboardRendered(v0, v1, v2);
	}
}

public sealed record ChatboxGetLeaderboardResponseLeaderboardUniqBanner(
	[property: JsonPropertyName("banner_css")] string BannerCss,
	[property: JsonPropertyName("banner_text")] string BannerText,
	[property: JsonPropertyName("banner_icon")] string BannerIcon
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxGetLeaderboardResponseLeaderboardUniqBanner ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxGetLeaderboardResponseLeaderboardUniqBanner ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("banner_css"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("banner_text"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("banner_icon"u8))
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
		return new ChatboxGetLeaderboardResponseLeaderboardUniqBanner(v0, v1, v2);
	}
}

public sealed record ChatboxGetLeaderboardResponseLeaderboard(
	[property: JsonPropertyName("count")] long Count,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("avatar_date")] long AvatarDate,
	[property: JsonPropertyName("background_date")] long BackgroundDate,
	[property: JsonPropertyName("contest_count")] long ContestCount,
	[property: JsonPropertyName("custom_title")] string CustomTitle,
	[property: JsonPropertyName("display_banner_id")] long DisplayBannerId,
	[property: JsonPropertyName("display_icon_group_id")] long DisplayIconGroupId,
	[property: JsonPropertyName("display_style_group_id")] long DisplayStyleGroupId,
	[property: JsonPropertyName("is_banned")] bool IsBanned,
	[property: JsonPropertyName("last_activity")] long LastActivity,
	[property: JsonPropertyName("like2_count")] long Like2Count,
	[property: JsonPropertyName("like_count")] long LikeCount,
	[property: JsonPropertyName("message_count")] long MessageCount,
	[property: JsonPropertyName("register_date")] long RegisterDate,
	[property: JsonPropertyName("rendered")] ChatboxGetLeaderboardResponseLeaderboardRendered Rendered,
	[property: JsonPropertyName("short_link")] JsonElement ShortLink,
	[property: JsonPropertyName("trophy_points")] long TrophyPoints,
	[property: JsonPropertyName("uniq_banner")] ChatboxGetLeaderboardResponseLeaderboardUniqBanner UniqBanner,
	[property: JsonPropertyName("uniq_username_css")] string UniqUsernameCss,
	[property: JsonPropertyName("username")] string Username
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxGetLeaderboardResponseLeaderboard ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxGetLeaderboardResponseLeaderboard ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		long v3 = default;
		long v4 = default;
		string v5 = null!;
		long v6 = default;
		long v7 = default;
		long v8 = default;
		bool v9 = default;
		long v10 = default;
		long v11 = default;
		long v12 = default;
		long v13 = default;
		long v14 = default;
		ChatboxGetLeaderboardResponseLeaderboardRendered v15 = null!;
		JsonElement v16 = default;
		long v17 = default;
		ChatboxGetLeaderboardResponseLeaderboardUniqBanner v18 = null!;
		string v19 = null!;
		string v20 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("count"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("avatar_date"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("background_date"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("contest_count"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("custom_title"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("display_banner_id"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_icon_group_id"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_style_group_id"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_activity"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like2_count"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like_count"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_count"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("register_date"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("rendered"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v15 = ChatboxGetLeaderboardResponseLeaderboardRendered.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("short_link"u8))
			{
				reader.Read();
				v16 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else if (reader.ValueTextEquals("trophy_points"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("uniq_banner"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v18 = ChatboxGetLeaderboardResponseLeaderboardUniqBanner.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("uniq_username_css"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new ChatboxGetLeaderboardResponseLeaderboard(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20);
	}
}

	public sealed record ChatboxGetIgnoreResponse(
		[property: JsonPropertyName("ignored")] List<ChatboxGetIgnoreResponseIgnored> Ignored,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxGetIgnoreResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxGetIgnoreResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<ChatboxGetIgnoreResponseIgnored> v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("ignored"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<ChatboxGetIgnoreResponseIgnored>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							ChatboxGetIgnoreResponseIgnored __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = ChatboxGetIgnoreResponseIgnored.ReadFromReader(ref reader);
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
			return new ChatboxGetIgnoreResponse(v0, v1);
		}
	}

public sealed record ChatboxGetIgnoreResponseIgnoredRenderedAvatars(
	[property: JsonPropertyName("l")] string L,
	[property: JsonPropertyName("m")] string M,
	[property: JsonPropertyName("s")] string S
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxGetIgnoreResponseIgnoredRenderedAvatars ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxGetIgnoreResponseIgnoredRenderedAvatars ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("l"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("m"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("s"u8))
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
		return new ChatboxGetIgnoreResponseIgnoredRenderedAvatars(v0, v1, v2);
	}
}

public sealed record ChatboxGetIgnoreResponseIgnoredRendered(
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("avatars")] ChatboxGetIgnoreResponseIgnoredRenderedAvatars Avatars,
	[property: JsonPropertyName("link")] string Link
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxGetIgnoreResponseIgnoredRendered ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxGetIgnoreResponseIgnoredRendered ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		ChatboxGetIgnoreResponseIgnoredRenderedAvatars v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatars"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v1 = ChatboxGetIgnoreResponseIgnoredRenderedAvatars.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("link"u8))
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
		return new ChatboxGetIgnoreResponseIgnoredRendered(v0, v1, v2);
	}
}

public sealed record ChatboxGetIgnoreResponseIgnored(
	[property: JsonPropertyName("avatar_date")] long AvatarDate,
	[property: JsonPropertyName("background_date")] long BackgroundDate,
	[property: JsonPropertyName("contest_count")] long ContestCount,
	[property: JsonPropertyName("custom_title")] string CustomTitle,
	[property: JsonPropertyName("display_banner_id")] long DisplayBannerId,
	[property: JsonPropertyName("display_icon_group_id")] long DisplayIconGroupId,
	[property: JsonPropertyName("display_style_group_id")] long DisplayStyleGroupId,
	[property: JsonPropertyName("is_banned")] bool IsBanned,
	[property: JsonPropertyName("last_activity")] long LastActivity,
	[property: JsonPropertyName("like2_count")] long Like2Count,
	[property: JsonPropertyName("like_count")] long LikeCount,
	[property: JsonPropertyName("message_count")] long MessageCount,
	[property: JsonPropertyName("register_date")] long RegisterDate,
	[property: JsonPropertyName("rendered")] ChatboxGetIgnoreResponseIgnoredRendered Rendered,
	[property: JsonPropertyName("short_link")] JsonElement ShortLink,
	[property: JsonPropertyName("trophy_points")] long TrophyPoints,
	[property: JsonPropertyName("uniq_banner")] JsonElement UniqBanner,
	[property: JsonPropertyName("uniq_username_css")] string UniqUsernameCss,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static ChatboxGetIgnoreResponseIgnored ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static ChatboxGetIgnoreResponseIgnored ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		string v3 = null!;
		long v4 = default;
		long v5 = default;
		long v6 = default;
		bool v7 = default;
		long v8 = default;
		long v9 = default;
		long v10 = default;
		long v11 = default;
		long v12 = default;
		ChatboxGetIgnoreResponseIgnoredRendered v13 = null!;
		JsonElement v14 = default;
		long v15 = default;
		JsonElement v16 = default;
		string v17 = null!;
		long v18 = default;
		string v19 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("avatar_date"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("background_date"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("contest_count"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("custom_title"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("display_banner_id"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_icon_group_id"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_style_group_id"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_activity"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like2_count"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like_count"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_count"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("register_date"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("rendered"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v13 = ChatboxGetIgnoreResponseIgnoredRendered.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("short_link"u8))
			{
				reader.Read();
				v14 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else if (reader.ValueTextEquals("trophy_points"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("uniq_banner"u8))
			{
				reader.Read();
				v16 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else if (reader.ValueTextEquals("uniq_username_css"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new ChatboxGetIgnoreResponseIgnored(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19);
	}
}

	public sealed record ChatboxPostIgnoreBody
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

	public sealed record ChatboxPostIgnoreResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxPostIgnoreResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxPostIgnoreResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ChatboxPostIgnoreResponse(v0, v1, v2);
		}
	}

	public sealed record ChatboxDeleteIgnoreBody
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

	public sealed record ChatboxDeleteIgnoreResponse(
		[property: JsonPropertyName("status")] string? Status,
		[property: JsonPropertyName("message")] string? Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static ChatboxDeleteIgnoreResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static ChatboxDeleteIgnoreResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new ChatboxDeleteIgnoreResponse(v0, v1, v2);
		}
	}

}
