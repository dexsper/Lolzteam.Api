// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Forum;

public sealed record _SearchContentPost(
	[property: JsonPropertyName("content_type")] string ContentType,
	[property: JsonPropertyName("content_id")] long ContentId,
	[property: JsonPropertyName("node_title")] string NodeTitle,
	[property: JsonPropertyName("thread_prefixes")] List<_SearchContentPostThreadPrefixes> ThreadPrefixes,
	[property: JsonPropertyName("thread")] Resp_ThreadModel Thread
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static _SearchContentPost ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static _SearchContentPost ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		List<_SearchContentPostThreadPrefixes> v3 = null!;
		Resp_ThreadModel v4 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("content_type"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("content_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("node_title"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread_prefixes"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<_SearchContentPostThreadPrefixes>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						_SearchContentPostThreadPrefixes __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = _SearchContentPostThreadPrefixes.ReadFromReader(ref reader);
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
			else if (reader.ValueTextEquals("thread"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v4 = Resp_ThreadModel.ReadFromReader(ref reader);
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
		return new _SearchContentPost(v0, v1, v2, v3, v4);
	}
}

public sealed record _SearchContentPostThreadPrefixes(
	[property: JsonPropertyName("prefix_id")] long PrefixId,
	[property: JsonPropertyName("css_class")] string CssClass,
	[property: JsonPropertyName("prefix_title")] string PrefixTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static _SearchContentPostThreadPrefixes ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static _SearchContentPostThreadPrefixes ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("prefix_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("css_class"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("prefix_title"u8))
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
		return new _SearchContentPostThreadPrefixes(v0, v1, v2);
	}
}

public sealed record _SearchContentProfilePost(
	[property: JsonPropertyName("content_type")] string ContentType,
	[property: JsonPropertyName("content_id")] long ContentId,
	[property: JsonPropertyName("node_title")] string NodeTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static _SearchContentProfilePost ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static _SearchContentProfilePost ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("content_type"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("content_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("node_title"u8))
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
		return new _SearchContentProfilePost(v0, v1, v2);
	}
}

public sealed record _SearchContentProfilePostComment(
	[property: JsonPropertyName("content_type")] string ContentType,
	[property: JsonPropertyName("content_id")] long ContentId,
	[property: JsonPropertyName("node_title")] string NodeTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static _SearchContentProfilePostComment ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static _SearchContentProfilePostComment ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("content_type"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("content_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("node_title"u8))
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
		return new _SearchContentProfilePostComment(v0, v1, v2);
	}
}

public sealed record _SearchContentThread(
	[property: JsonPropertyName("content_type")] string ContentType,
	[property: JsonPropertyName("content_id")] long ContentId,
	[property: JsonPropertyName("node_title")] string NodeTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static _SearchContentThread ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static _SearchContentThread ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("content_type"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("content_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("node_title"u8))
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
		return new _SearchContentThread(v0, v1, v2);
	}
}

public sealed record CategoryModel(
	[property: JsonPropertyName("category_id")] long CategoryId,
	[property: JsonPropertyName("category_title")] string CategoryTitle,
	[property: JsonPropertyName("category_description")] string CategoryDescription,
	[property: JsonPropertyName("icon_content")] string IconContent,
	[property: JsonPropertyName("active_icon_content")] string ActiveIconContent,
	[property: JsonPropertyName("links")] CategoryModelLinks Links,
	[property: JsonPropertyName("permissions")] CategoryModelPermissions Permissions
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static CategoryModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static CategoryModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		CategoryModelLinks v5 = null!;
		CategoryModelPermissions v6 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("category_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("category_title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("category_description"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("icon_content"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("active_icon_content"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v5 = CategoryModelLinks.ReadFromReader(ref reader);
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
					v6 = CategoryModelPermissions.ReadFromReader(ref reader);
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
		return new CategoryModel(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record CategoryModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("sub-categories")] string SubCategories,
	[property: JsonPropertyName("sub-forums")] string SubForums
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static CategoryModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static CategoryModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sub-categories"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sub-forums"u8))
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
		return new CategoryModelLinks(v0, v1, v2, v3);
	}
}

public sealed record CategoryModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("delete")] bool Delete
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static CategoryModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static CategoryModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new CategoryModelPermissions(v0, v1, v2);
	}
}

public sealed record PageModel(
	[property: JsonPropertyName("page_id")] long PageId,
	[property: JsonPropertyName("page_title")] string PageTitle,
	[property: JsonPropertyName("page_description")] string PageDescription,
	[property: JsonPropertyName("icon_content")] string IconContent,
	[property: JsonPropertyName("active_icon_content")] string ActiveIconContent,
	[property: JsonPropertyName("links")] PageModelLinks Links,
	[property: JsonPropertyName("permissions")] PageModelPermissions Permissions
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PageModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PageModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		PageModelLinks v5 = null!;
		PageModelPermissions v6 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("page_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("page_title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("page_description"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("icon_content"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("active_icon_content"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v5 = PageModelLinks.ReadFromReader(ref reader);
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
					v6 = PageModelPermissions.ReadFromReader(ref reader);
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
		return new PageModel(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record PageModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("sub-pages")] string SubPages
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PageModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PageModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sub-pages"u8))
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
		return new PageModelLinks(v0, v1, v2);
	}
}

public sealed record PageModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("delete")] bool Delete
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static PageModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static PageModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new PageModelPermissions(v0, v1, v2);
	}
}

public sealed record Resp_ChatboxMessageModel(
	[property: JsonPropertyName("can_report")] bool CanReport,
	[property: JsonPropertyName("date")] long Date,
	[property: JsonPropertyName("is_deleted")] bool IsDeleted,
	[property: JsonPropertyName("message")] string Message,
	[property: JsonPropertyName("message_id")] long MessageId,
	[property: JsonPropertyName("messageJson")] string MessageJson,
	[property: JsonPropertyName("messageRaw")] string MessageRaw,
	[property: JsonPropertyName("room")] Resp_ChatboxMessageModelRoom Room,
	[property: JsonPropertyName("user")] Resp_ChatboxMessageModelUser User
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ChatboxMessageModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ChatboxMessageModel ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		long v1 = default;
		bool v2 = default;
		string v3 = null!;
		long v4 = default;
		string v5 = null!;
		string v6 = null!;
		Resp_ChatboxMessageModelRoom v7 = null!;
		Resp_ChatboxMessageModelUser v8 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can_report"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("date"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_deleted"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_id"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("messageJson"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("messageRaw"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("room"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v7 = Resp_ChatboxMessageModelRoom.ReadFromReader(ref reader);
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
					v8 = Resp_ChatboxMessageModelUser.ReadFromReader(ref reader);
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
		return new Resp_ChatboxMessageModel(v0, v1, v2, v3, v4, v5, v6, v7, v8);
	}
}

public sealed record Resp_ChatboxMessageModelRoom(
	[property: JsonPropertyName("can_report")] bool CanReport,
	[property: JsonPropertyName("eng")] bool Eng,
	[property: JsonPropertyName("market")] bool Market,
	[property: JsonPropertyName("room_id")] long RoomId,
	[property: JsonPropertyName("title")] string Title
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ChatboxMessageModelRoom ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ChatboxMessageModelRoom ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		long v3 = default;
		string v4 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can_report"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("eng"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("market"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("room_id"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("title"u8))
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
		return new Resp_ChatboxMessageModelRoom(v0, v1, v2, v3, v4);
	}
}

public sealed record Resp_ChatboxMessageModelUserRenderedAvatars(
	[property: JsonPropertyName("l")] string L,
	[property: JsonPropertyName("m")] string M,
	[property: JsonPropertyName("s")] string S
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ChatboxMessageModelUserRenderedAvatars ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ChatboxMessageModelUserRenderedAvatars ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_ChatboxMessageModelUserRenderedAvatars(v0, v1, v2);
	}
}

public sealed record Resp_ChatboxMessageModelUserRendered(
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("avatars")] Resp_ChatboxMessageModelUserRenderedAvatars Avatars,
	[property: JsonPropertyName("link")] string Link
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ChatboxMessageModelUserRendered ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ChatboxMessageModelUserRendered ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		Resp_ChatboxMessageModelUserRenderedAvatars v1 = null!;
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
					v1 = Resp_ChatboxMessageModelUserRenderedAvatars.ReadFromReader(ref reader);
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
		return new Resp_ChatboxMessageModelUserRendered(v0, v1, v2);
	}
}

public sealed record Resp_ChatboxMessageModelUserUniqBanner(
	[property: JsonPropertyName("banner_css")] string BannerCss,
	[property: JsonPropertyName("banner_text")] string BannerText,
	[property: JsonPropertyName("banner_icon")] string BannerIcon,
	[property: JsonPropertyName("username_icon")] string UsernameIcon
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ChatboxMessageModelUserUniqBanner ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ChatboxMessageModelUserUniqBanner ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_ChatboxMessageModelUserUniqBanner(v0, v1, v2, v3);
	}
}

public sealed record Resp_ChatboxMessageModelUser(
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
	[property: JsonPropertyName("rendered")] Resp_ChatboxMessageModelUserRendered Rendered,
	[property: JsonPropertyName("short_link")] string ShortLink,
	[property: JsonPropertyName("trophy_points")] long TrophyPoints,
	[property: JsonPropertyName("uniq_banner")] Resp_ChatboxMessageModelUserUniqBanner UniqBanner,
	[property: JsonPropertyName("uniq_username_css")] string UniqUsernameCss,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ChatboxMessageModelUser ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ChatboxMessageModelUser ReadFromReader(ref Utf8JsonReader reader)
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
		Resp_ChatboxMessageModelUserRendered v16 = null!;
		string v17 = null!;
		long v18 = default;
		Resp_ChatboxMessageModelUserUniqBanner v19 = null!;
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
					v16 = Resp_ChatboxMessageModelUserRendered.ReadFromReader(ref reader);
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
					v19 = Resp_ChatboxMessageModelUserUniqBanner.ReadFromReader(ref reader);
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
		return new Resp_ChatboxMessageModelUser(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22);
	}
}

public sealed record Resp_ConversationMessageModel(
	[property: JsonPropertyName("message_id")] long MessageId,
	[property: JsonPropertyName("conversation_id")] long ConversationId,
	[property: JsonPropertyName("creator_user_id")] long CreatorUserId,
	[property: JsonPropertyName("creator_username")] string CreatorUsername,
	[property: JsonPropertyName("creator_username_html")] string CreatorUsernameHtml,
	[property: JsonPropertyName("message_create_date")] long MessageCreateDate,
	[property: JsonPropertyName("message_is_unread")] long MessageIsUnread,
	[property: JsonPropertyName("message_need_translate")] bool MessageNeedTranslate,
	[property: JsonPropertyName("message_is_system")] bool MessageIsSystem,
	[property: JsonPropertyName("message_edit_date")] long MessageEditDate,
	[property: JsonPropertyName("message_body")] string MessageBody,
	[property: JsonPropertyName("message_body_html")] string MessageBodyHtml,
	[property: JsonPropertyName("message_body_plain_text")] string MessageBodyPlainText,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("links")] Resp_ConversationMessageModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_ConversationMessageModelPermissions Permissions
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationMessageModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationMessageModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		string v3 = null!;
		string v4 = null!;
		long v5 = default;
		long v6 = default;
		bool v7 = default;
		bool v8 = default;
		long v9 = default;
		string v10 = null!;
		string v11 = null!;
		string v12 = null!;
		bool v13 = default;
		Resp_ConversationMessageModelLinks v14 = null!;
		Resp_ConversationMessageModelPermissions v15 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("message_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_user_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_username"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_username_html"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_create_date"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_is_unread"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_need_translate"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_is_system"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_edit_date"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message_body"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_body_html"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_body_plain_text"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v14 = Resp_ConversationMessageModelLinks.ReadFromReader(ref reader);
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
					v15 = Resp_ConversationMessageModelPermissions.ReadFromReader(ref reader);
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
		return new Resp_ConversationMessageModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
	}
}

public sealed record Resp_ConversationMessageModelLinks(
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("conversation")] string Conversation,
	[property: JsonPropertyName("creator")] string Creator,
	[property: JsonPropertyName("creator_avatar")] string CreatorAvatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationMessageModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationMessageModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("conversation"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_avatar"u8))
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
		return new Resp_ConversationMessageModelLinks(v0, v1, v2, v3);
	}
}

public sealed record Resp_ConversationMessageModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("stick-unstick")] bool StickUnstick
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationMessageModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationMessageModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("stick-unstick"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ConversationMessageModelPermissions(v0, v1, v2, v3);
	}
}

public sealed record Resp_ConversationModel(
	[property: JsonPropertyName("conversation_id")] long ConversationId,
	[property: JsonPropertyName("conversation_title")] string ConversationTitle,
	[property: JsonPropertyName("creator_user_id")] long CreatorUserId,
	[property: JsonPropertyName("creator_username")] string CreatorUsername,
	[property: JsonPropertyName("creator_username_html")] string CreatorUsernameHtml,
	[property: JsonPropertyName("conversation_create_date")] long ConversationCreateDate,
	[property: JsonPropertyName("conversation_update_date")] long ConversationUpdateDate,
	[property: JsonPropertyName("conversation_last_read_date")] long ConversationLastReadDate,
	[property: JsonPropertyName("conversation_online_count")] long ConversationOnlineCount,
	[property: JsonPropertyName("is_starred")] long IsStarred,
	[property: JsonPropertyName("is_group")] long IsGroup,
	[property: JsonPropertyName("is_unread")] long IsUnread,
	[property: JsonPropertyName("alerts")] long Alerts,
	[property: JsonPropertyName("permissions")] Resp_ConversationModelPermissions Permissions,
	[property: JsonPropertyName("conversation_message_count")] long ConversationMessageCount,
	[property: JsonPropertyName("conversation_is_new")] bool ConversationIsNew,
	[property: JsonPropertyName("creator_is_ignored")] bool CreatorIsIgnored,
	[property: JsonPropertyName("conversation_is_open")] bool ConversationIsOpen,
	[property: JsonPropertyName("conversation_is_deleted")] bool ConversationIsDeleted,
	[property: JsonPropertyName("recipient")] Resp_ConversationModelRecipient Recipient,
	[property: JsonPropertyName("recipients")] List<Resp_ConversationModelRecipients> Recipients,
	[property: JsonPropertyName("links")] Resp_ConversationModelLinks Links
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		long v2 = default;
		string v3 = null!;
		string v4 = null!;
		long v5 = default;
		long v6 = default;
		long v7 = default;
		long v8 = default;
		long v9 = default;
		long v10 = default;
		long v11 = default;
		long v12 = default;
		Resp_ConversationModelPermissions v13 = null!;
		long v14 = default;
		bool v15 = default;
		bool v16 = default;
		bool v17 = default;
		bool v18 = default;
		Resp_ConversationModelRecipient v19 = null!;
		List<Resp_ConversationModelRecipients> v20 = null!;
		Resp_ConversationModelLinks v21 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("conversation_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_user_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_username"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_username_html"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("conversation_create_date"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_update_date"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_last_read_date"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_online_count"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_starred"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_group"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_unread"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("alerts"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("permissions"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v13 = Resp_ConversationModelPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("conversation_message_count"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_is_new"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_is_ignored"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_is_open"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conversation_is_deleted"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("recipient"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v19 = Resp_ConversationModelRecipient.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("recipients"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ConversationModelRecipients>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ConversationModelRecipients __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ConversationModelRecipients.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v20 = __lst;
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
					v21 = Resp_ConversationModelLinks.ReadFromReader(ref reader);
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
		return new Resp_ConversationModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21);
	}
}

public sealed record Resp_ConversationModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("reply")] bool Reply,
	[property: JsonPropertyName("invite")] bool Invite,
	[property: JsonPropertyName("manage_invite_links")] bool ManageInviteLinks,
	[property: JsonPropertyName("kick")] bool Kick,
	[property: JsonPropertyName("upload_avatar")] bool UploadAvatar,
	[property: JsonPropertyName("editOwnPost")] bool EditOwnPost,
	[property: JsonPropertyName("stickyMessages")] bool StickyMessages
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		bool v7 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reply"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("invite"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("manage_invite_links"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("kick"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("upload_avatar"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("editOwnPost"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("stickyMessages"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ConversationModelPermissions(v0, v1, v2, v3, v4, v5, v6, v7);
	}
}

public sealed record Resp_ConversationModelRecipient(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("last_activity")] long LastActivity,
	[property: JsonPropertyName("is_online")] bool IsOnline,
	[property: JsonPropertyName("contacts_changed")] bool ContactsChanged,
	[property: JsonPropertyName("avatar")] string Avatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationModelRecipient ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationModelRecipient ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		long v3 = default;
		bool v4 = default;
		bool v5 = default;
		string v6 = null!;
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
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("last_activity"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_online"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("contacts_changed"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("avatar"u8))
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
		return new Resp_ConversationModelRecipient(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record Resp_ConversationModelRecipients(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("last_activity")] long LastActivity,
	[property: JsonPropertyName("is_online")] bool IsOnline,
	[property: JsonPropertyName("contacts_changed")] bool ContactsChanged,
	[property: JsonPropertyName("avatar")] string Avatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationModelRecipients ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationModelRecipients ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		long v3 = default;
		bool v4 = default;
		bool v5 = default;
		string v6 = null!;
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
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("last_activity"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_online"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("contacts_changed"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("avatar"u8))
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
		return new Resp_ConversationModelRecipients(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record Resp_ConversationModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("messages")] string Messages,
	[property: JsonPropertyName("avatar")] string Avatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ConversationModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ConversationModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("messages"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar"u8))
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
		return new Resp_ConversationModelLinks(v0, v1, v2, v3);
	}
}

public sealed record Resp_ForumModel(
	[property: JsonPropertyName("forum_id")] long ForumId,
	[property: JsonPropertyName("forum_title")] string ForumTitle,
	[property: JsonPropertyName("forum_description")] string ForumDescription,
	[property: JsonPropertyName("forum_thread_count")] long ForumThreadCount,
	[property: JsonPropertyName("forum_post_count")] long ForumPostCount,
	[property: JsonPropertyName("parent_node_id")] long ParentNodeId,
	[property: JsonPropertyName("node_type_id")] string NodeTypeId,
	[property: JsonPropertyName("icon_content")] string IconContent,
	[property: JsonPropertyName("active_icon_content")] string ActiveIconContent,
	[property: JsonPropertyName("forum_rules_thread_id")] long ForumRulesThreadId,
	[property: JsonPropertyName("isLike2Node")] bool IsLike2Node,
	[property: JsonPropertyName("forum_prefixes")] List<Resp_ForumModelForumPrefixes> ForumPrefixes,
	[property: JsonPropertyName("thread_default_prefix_id")] long ThreadDefaultPrefixId,
	[property: JsonPropertyName("thread_prefix_is_required")] bool ThreadPrefixIsRequired,
	[property: JsonPropertyName("links")] Resp_ForumModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_ForumModelPermissions Permissions,
	[property: JsonPropertyName("forum_is_followed")] bool ForumIsFollowed,
	[property: JsonPropertyName("forum_moderators")] List<JsonElement> ForumModerators
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		long v3 = default;
		long v4 = default;
		long v5 = default;
		string v6 = null!;
		string v7 = null!;
		string v8 = null!;
		long v9 = default;
		bool v10 = default;
		List<Resp_ForumModelForumPrefixes> v11 = null!;
		long v12 = default;
		bool v13 = default;
		Resp_ForumModelLinks v14 = null!;
		Resp_ForumModelPermissions v15 = null!;
		bool v16 = default;
		List<JsonElement> v17 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("forum_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("forum_title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("forum_description"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("forum_thread_count"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("forum_post_count"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("parent_node_id"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("node_type_id"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("icon_content"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("active_icon_content"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("forum_rules_thread_id"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("isLike2Node"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("forum_prefixes"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ForumModelForumPrefixes>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ForumModelForumPrefixes __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ForumModelForumPrefixes.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v11 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("thread_default_prefix_id"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_prefix_is_required"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v14 = Resp_ForumModelLinks.ReadFromReader(ref reader);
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
					v15 = Resp_ForumModelPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("forum_is_followed"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("forum_moderators"u8))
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
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ForumModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17);
	}
}

public sealed record Resp_ForumModelForumPrefixesGroupPrefixes(
	[property: JsonPropertyName("prefix_id")] long PrefixId,
	[property: JsonPropertyName("css_class")] string CssClass,
	[property: JsonPropertyName("prefix_title")] string PrefixTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelForumPrefixesGroupPrefixes ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelForumPrefixesGroupPrefixes ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("prefix_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("css_class"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("prefix_title"u8))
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
		return new Resp_ForumModelForumPrefixesGroupPrefixes(v0, v1, v2);
	}
}

public sealed record Resp_ForumModelForumPrefixes(
	[property: JsonPropertyName("group_title")] string GroupTitle,
	[property: JsonPropertyName("group_prefixes")] List<Resp_ForumModelForumPrefixesGroupPrefixes> GroupPrefixes
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelForumPrefixes ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelForumPrefixes ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		List<Resp_ForumModelForumPrefixesGroupPrefixes> v1 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("group_title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("group_prefixes"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ForumModelForumPrefixesGroupPrefixes>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ForumModelForumPrefixesGroupPrefixes __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ForumModelForumPrefixesGroupPrefixes.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v1 = __lst;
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
		return new Resp_ForumModelForumPrefixes(v0, v1);
	}
}

public sealed record Resp_ForumModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("sub-categories")] string SubCategories,
	[property: JsonPropertyName("sub-forums")] string SubForums,
	[property: JsonPropertyName("threads")] string Threads,
	[property: JsonPropertyName("followers")] string Followers
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sub-categories"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sub-forums"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("threads"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("followers"u8))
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
		return new Resp_ForumModelLinks(v0, v1, v2, v3, v4, v5);
	}
}

public sealed record Resp_ForumModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("create_thread")] bool CreateThread,
	[property: JsonPropertyName("tag_thread")] bool TagThread,
	[property: JsonPropertyName("follow")] bool Follow
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("create_thread"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("tag_thread"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("follow"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ForumModelPermissions(v0, v1, v2, v3, v4, v5);
	}
}

public sealed record Resp_LinkModel(
	[property: JsonPropertyName("link_id")] long LinkId,
	[property: JsonPropertyName("link_title")] string LinkTitle,
	[property: JsonPropertyName("link_description")] string LinkDescription,
	[property: JsonPropertyName("icon_content")] string IconContent,
	[property: JsonPropertyName("active_icon_content")] string ActiveIconContent,
	[property: JsonPropertyName("links")] Resp_LinkModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_LinkModelPermissions Permissions
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_LinkModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_LinkModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		Resp_LinkModelLinks v5 = null!;
		Resp_LinkModelPermissions v6 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("link_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("link_title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("link_description"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("icon_content"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("active_icon_content"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v5 = Resp_LinkModelLinks.ReadFromReader(ref reader);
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
					v6 = Resp_LinkModelPermissions.ReadFromReader(ref reader);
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
		return new Resp_LinkModel(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record Resp_LinkModelLinks(
	[property: JsonPropertyName("target")] string Target,
	[property: JsonPropertyName("detail")] string Detail
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_LinkModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_LinkModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("target"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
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
		return new Resp_LinkModelLinks(v0, v1);
	}
}

public sealed record Resp_LinkModelPermissions(
	[property: JsonPropertyName("view")] bool View
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_LinkModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_LinkModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_LinkModelPermissions(v0);
	}
}

public sealed record Resp_NotificationModel(
	[property: JsonPropertyName("notification_id")] long NotificationId,
	[property: JsonPropertyName("notification_create_date")] long NotificationCreateDate,
	[property: JsonPropertyName("content_type")] string ContentType,
	[property: JsonPropertyName("content_id")] long ContentId,
	[property: JsonPropertyName("content_action")] string ContentAction,
	[property: JsonPropertyName("notification_is_unread")] bool NotificationIsUnread,
	[property: JsonPropertyName("creator_user_id")] long CreatorUserId,
	[property: JsonPropertyName("creator_username")] string CreatorUsername,
	[property: JsonPropertyName("creator_username_html")] string CreatorUsernameHtml,
	[property: JsonPropertyName("notification_type")] string NotificationType,
	[property: JsonPropertyName("links")] Resp_NotificationModelLinks Links,
	[property: JsonPropertyName("notification_html")] string NotificationHtml
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_NotificationModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_NotificationModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		string v2 = null!;
		long v3 = default;
		string v4 = null!;
		bool v5 = default;
		long v6 = default;
		string v7 = null!;
		string v8 = null!;
		string v9 = null!;
		Resp_NotificationModelLinks v10 = null!;
		string v11 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("notification_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("notification_create_date"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("content_type"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("content_id"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("content_action"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("notification_is_unread"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_user_id"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_username"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_username_html"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("notification_type"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v10 = Resp_NotificationModelLinks.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("notification_html"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_NotificationModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11);
	}
}

public sealed record Resp_NotificationModelLinks(
	[property: JsonPropertyName("content")] string Content,
	[property: JsonPropertyName("creator_avatar")] string CreatorAvatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_NotificationModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_NotificationModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("content"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_avatar"u8))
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
		return new Resp_NotificationModelLinks(v0, v1);
	}
}

public sealed record Resp_PostCommentModel(
	[property: JsonPropertyName("post_comment_id")] long PostCommentId,
	[property: JsonPropertyName("post_id")] long PostId,
	[property: JsonPropertyName("thread_id")] long ThreadId,
	[property: JsonPropertyName("poster_user_id")] long PosterUserId,
	[property: JsonPropertyName("poster_username")] string PosterUsername,
	[property: JsonPropertyName("poster_username_html")] string PosterUsernameHtml,
	[property: JsonPropertyName("post_comment_create_date")] long PostCommentCreateDate,
	[property: JsonPropertyName("post_comment_body")] string PostCommentBody,
	[property: JsonPropertyName("post_comment_body_html")] string PostCommentBodyHtml,
	[property: JsonPropertyName("post_comment_body_plain_text")] string PostCommentBodyPlainText,
	[property: JsonPropertyName("post_comment_like_count")] long PostCommentLikeCount,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("post_comment_is_published")] bool PostCommentIsPublished,
	[property: JsonPropertyName("post_comment_is_deleted")] bool PostCommentIsDeleted,
	[property: JsonPropertyName("post_comment_update_date")] long PostCommentUpdateDate,
	[property: JsonPropertyName("links")] Resp_PostCommentModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_PostCommentModelPermissions Permissions
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostCommentModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostCommentModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		long v3 = default;
		string v4 = null!;
		string v5 = null!;
		long v6 = default;
		string v7 = null!;
		string v8 = null!;
		string v9 = null!;
		long v10 = default;
		bool v11 = default;
		bool v12 = default;
		bool v13 = default;
		long v14 = default;
		Resp_PostCommentModelLinks v15 = null!;
		Resp_PostCommentModelPermissions v16 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("post_comment_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("poster_user_id"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("poster_username"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_username_html"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_comment_create_date"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_comment_body"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_comment_body_html"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_comment_body_plain_text"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_comment_like_count"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_comment_is_published"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_comment_is_deleted"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_comment_update_date"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v15 = Resp_PostCommentModelLinks.ReadFromReader(ref reader);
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
					v16 = Resp_PostCommentModelPermissions.ReadFromReader(ref reader);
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
		return new Resp_PostCommentModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16);
	}
}

public sealed record Resp_PostCommentModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("post")] string Post,
	[property: JsonPropertyName("thread")] string Thread,
	[property: JsonPropertyName("poster")] string Poster,
	[property: JsonPropertyName("likes")] string Likes,
	[property: JsonPropertyName("report")] string Report,
	[property: JsonPropertyName("poster_avatar")] string PosterAvatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostCommentModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostCommentModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		string v7 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("likes"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_avatar"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_PostCommentModelLinks(v0, v1, v2, v3, v4, v5, v6, v7);
	}
}

public sealed record Resp_PostCommentModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("reply")] bool Reply,
	[property: JsonPropertyName("like")] bool Like,
	[property: JsonPropertyName("report")] bool Report
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostCommentModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostCommentModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reply"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_PostCommentModelPermissions(v0, v1, v2, v3, v4, v5);
	}
}

public sealed record Resp_PostModel(
	[property: JsonPropertyName("post_id")] long PostId,
	[property: JsonPropertyName("thread_id")] long ThreadId,
	[property: JsonPropertyName("poster_user_id")] long PosterUserId,
	[property: JsonPropertyName("poster_username")] string PosterUsername,
	[property: JsonPropertyName("poster_username_html")] string PosterUsernameHtml,
	[property: JsonPropertyName("poster_is_banned")] long PosterIsBanned,
	[property: JsonPropertyName("poster_is_staff")] long PosterIsStaff,
	[property: JsonPropertyName("post_create_date")] long PostCreateDate,
	[property: JsonPropertyName("post_body")] string PostBody,
	[property: JsonPropertyName("post_body_html")] string PostBodyHtml,
	[property: JsonPropertyName("post_body_plain_text")] string PostBodyPlainText,
	[property: JsonPropertyName("signature")] string Signature,
	[property: JsonPropertyName("signature_html")] string SignatureHtml,
	[property: JsonPropertyName("signature_plain_text")] string SignaturePlainText,
	[property: JsonPropertyName("post_like_count")] long PostLikeCount,
	[property: JsonPropertyName("delete_info")] Resp_PostModelDeleteInfo? DeleteInfo,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("post_is_sticked")] bool PostIsSticked,
	[property: JsonPropertyName("post_is_published")] bool PostIsPublished,
	[property: JsonPropertyName("post_is_deleted")] bool PostIsDeleted,
	[property: JsonPropertyName("post_update_date")] long PostUpdateDate,
	[property: JsonPropertyName("post_is_first_post")] bool PostIsFirstPost,
	[property: JsonPropertyName("post_is_liked")] bool PostIsLiked,
	[property: JsonPropertyName("links")] Resp_PostModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_PostModelPermissions Permissions,
	[property: JsonPropertyName("thread_is_deleted")] bool ThreadIsDeleted,
	[property: JsonPropertyName("thread_is_closed")] bool ThreadIsClosed,
	[property: JsonPropertyName("thread")] Resp_ThreadModel Thread
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		string v3 = null!;
		string v4 = null!;
		long v5 = default;
		long v6 = default;
		long v7 = default;
		string v8 = null!;
		string v9 = null!;
		string v10 = null!;
		string v11 = null!;
		string v12 = null!;
		string v13 = null!;
		long v14 = default;
		Resp_PostModelDeleteInfo? v15 = default;
		bool v16 = default;
		bool v17 = default;
		bool v18 = default;
		bool v19 = default;
		long v20 = default;
		bool v21 = default;
		bool v22 = default;
		Resp_PostModelLinks v23 = null!;
		Resp_PostModelPermissions v24 = null!;
		bool v25 = default;
		bool v26 = default;
		Resp_ThreadModel v27 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("post_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("poster_user_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("poster_username"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_username_html"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_is_banned"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("poster_is_staff"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_create_date"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_body"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_body_html"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_body_plain_text"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("signature"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("signature_html"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("signature_plain_text"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_like_count"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete_info"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v15 = Resp_PostModelDeleteInfo.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_sticked"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_published"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_deleted"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_update_date"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_first_post"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_liked"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v23 = Resp_PostModelLinks.ReadFromReader(ref reader);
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
					v24 = Resp_PostModelPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("thread_is_deleted"u8))
			{
				reader.Read();
				v25 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_closed"u8))
			{
				reader.Read();
				v26 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v27 = Resp_ThreadModel.ReadFromReader(ref reader);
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
		return new Resp_PostModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27);
	}
}

public sealed record Resp_PostModelDeleteInfo(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("date")] long Date,
	[property: JsonPropertyName("reason")] string Reason
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostModelDeleteInfo ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostModelDeleteInfo ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		long v3 = default;
		string v4 = null!;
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
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("date"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reason"u8))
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
		return new Resp_PostModelDeleteInfo(v0, v1, v2, v3, v4);
	}
}

public sealed record Resp_PostModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("thread")] string Thread,
	[property: JsonPropertyName("poster")] string Poster,
	[property: JsonPropertyName("likes")] string Likes,
	[property: JsonPropertyName("report")] string Report,
	[property: JsonPropertyName("poster_avatar")] string PosterAvatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("likes"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_avatar"u8))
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
		return new Resp_PostModelLinks(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record Resp_PostModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("undelete")] bool Undelete,
	[property: JsonPropertyName("reply")] bool Reply,
	[property: JsonPropertyName("like")] bool Like,
	[property: JsonPropertyName("report")] bool Report,
	[property: JsonPropertyName("stick")] bool Stick,
	[property: JsonPropertyName("unstick")] bool Unstick
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		bool v7 = default;
		bool v8 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("undelete"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reply"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("stick"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("unstick"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_PostModelPermissions(v0, v1, v2, v3, v4, v5, v6, v7, v8);
	}
}

public sealed record Resp_ProfilePostCommentModel(
	[property: JsonPropertyName("comment_id")] long CommentId,
	[property: JsonPropertyName("profile_post_id")] long ProfilePostId,
	[property: JsonPropertyName("comment_user_id")] long CommentUserId,
	[property: JsonPropertyName("comment_username")] string CommentUsername,
	[property: JsonPropertyName("comment_username_html")] string CommentUsernameHtml,
	[property: JsonPropertyName("comment_is_banned")] long CommentIsBanned,
	[property: JsonPropertyName("comment_create_date")] long CommentCreateDate,
	[property: JsonPropertyName("comment_body")] string CommentBody,
	[property: JsonPropertyName("comment_body_html")] string CommentBodyHtml,
	[property: JsonPropertyName("comment_body_plain_text")] string CommentBodyPlainText,
	[property: JsonPropertyName("post_comment_is_published")] bool PostCommentIsPublished,
	[property: JsonPropertyName("post_comment_is_deleted")] bool PostCommentIsDeleted,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("timeline_user_id")] long TimelineUserId,
	[property: JsonPropertyName("links")] Resp_ProfilePostCommentModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_ProfilePostCommentModelPermissions Permissions
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostCommentModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostCommentModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		string v3 = null!;
		string v4 = null!;
		long v5 = default;
		long v6 = default;
		string v7 = null!;
		string v8 = null!;
		string v9 = null!;
		bool v10 = default;
		bool v11 = default;
		bool v12 = default;
		long v13 = default;
		Resp_ProfilePostCommentModelLinks v14 = null!;
		Resp_ProfilePostCommentModelPermissions v15 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("comment_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("profile_post_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_user_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_username"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comment_username_html"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comment_is_banned"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_create_date"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_body"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comment_body_html"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comment_body_plain_text"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_comment_is_published"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_comment_is_deleted"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("timeline_user_id"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v14 = Resp_ProfilePostCommentModelLinks.ReadFromReader(ref reader);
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
					v15 = Resp_ProfilePostCommentModelPermissions.ReadFromReader(ref reader);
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
		return new Resp_ProfilePostCommentModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
	}
}

public sealed record Resp_ProfilePostCommentModelLinks(
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("profile_post")] string ProfilePost,
	[property: JsonPropertyName("timeline")] string Timeline,
	[property: JsonPropertyName("timeline_user")] string TimelineUser,
	[property: JsonPropertyName("poster")] string Poster,
	[property: JsonPropertyName("poster_avatar")] string PosterAvatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostCommentModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostCommentModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("profile_post"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("timeline"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("timeline_user"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_avatar"u8))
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
		return new Resp_ProfilePostCommentModelLinks(v0, v1, v2, v3, v4, v5);
	}
}

public sealed record Resp_ProfilePostCommentModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("undelete")] bool Undelete,
	[property: JsonPropertyName("report")] bool Report,
	[property: JsonPropertyName("edit")] bool Edit
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostCommentModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostCommentModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("undelete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ProfilePostCommentModelPermissions(v0, v1, v2, v3, v4);
	}
}

public sealed record Resp_ProfilePostModel(
	[property: JsonPropertyName("profile_post_id")] long ProfilePostId,
	[property: JsonPropertyName("timeline_user_id")] long TimelineUserId,
	[property: JsonPropertyName("poster_user_id")] long PosterUserId,
	[property: JsonPropertyName("poster_username")] string PosterUsername,
	[property: JsonPropertyName("poster_username_html")] string PosterUsernameHtml,
	[property: JsonPropertyName("post_create_date")] long PostCreateDate,
	[property: JsonPropertyName("post_body")] string PostBody,
	[property: JsonPropertyName("post_body_html")] string PostBodyHtml,
	[property: JsonPropertyName("post_body_plain_text")] string PostBodyPlainText,
	[property: JsonPropertyName("post_like_count")] long PostLikeCount,
	[property: JsonPropertyName("post_comment_count")] long PostCommentCount,
	[property: JsonPropertyName("post_comments_is_disabled")] long PostCommentsIsDisabled,
	[property: JsonPropertyName("timeline_username")] string TimelineUsername,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("post_is_published")] bool PostIsPublished,
	[property: JsonPropertyName("post_is_deleted")] bool PostIsDeleted,
	[property: JsonPropertyName("post_is_liked")] bool PostIsLiked,
	[property: JsonPropertyName("post_is_sticked")] bool PostIsSticked,
	[property: JsonPropertyName("links")] Resp_ProfilePostModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_ProfilePostModelPermissions Permissions,
	[property: JsonPropertyName("timeline_user")] Resp_UserModel TimelineUser
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		string v3 = null!;
		string v4 = null!;
		long v5 = default;
		string v6 = null!;
		string v7 = null!;
		string v8 = null!;
		long v9 = default;
		long v10 = default;
		long v11 = default;
		string v12 = null!;
		bool v13 = default;
		bool v14 = default;
		bool v15 = default;
		bool v16 = default;
		bool v17 = default;
		Resp_ProfilePostModelLinks v18 = null!;
		Resp_ProfilePostModelPermissions v19 = null!;
		Resp_UserModel v20 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("profile_post_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("timeline_user_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("poster_user_id"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("poster_username"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_username_html"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_create_date"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_body"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_body_html"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_body_plain_text"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_like_count"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_comment_count"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_comments_is_disabled"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("timeline_username"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_published"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_deleted"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_liked"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_is_sticked"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v18 = Resp_ProfilePostModelLinks.ReadFromReader(ref reader);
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
					v19 = Resp_ProfilePostModelPermissions.ReadFromReader(ref reader);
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
					v20 = Resp_UserModel.ReadFromReader(ref reader);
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
		return new Resp_ProfilePostModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20);
	}
}

public sealed record Resp_ProfilePostModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("timeline")] string Timeline,
	[property: JsonPropertyName("timeline_user")] string TimelineUser,
	[property: JsonPropertyName("poster")] string Poster,
	[property: JsonPropertyName("likes")] string Likes,
	[property: JsonPropertyName("comments")] string Comments,
	[property: JsonPropertyName("report")] string Report,
	[property: JsonPropertyName("poster_avatar")] string PosterAvatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		string v7 = null!;
		string v8 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("timeline"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("timeline_user"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("likes"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comments"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("poster_avatar"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ProfilePostModelLinks(v0, v1, v2, v3, v4, v5, v6, v7, v8);
	}
}

public sealed record Resp_ProfilePostModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("like")] bool Like,
	[property: JsonPropertyName("comment")] bool Comment,
	[property: JsonPropertyName("report")] bool Report,
	[property: JsonPropertyName("stick")] bool Stick
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostModelPermissions ReadFromReader(ref Utf8JsonReader reader)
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

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("like"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("report"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("stick"u8))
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
		return new Resp_ProfilePostModelPermissions(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record Resp_SystemInfo(
	[property: JsonPropertyName("visitor_id")] long VisitorId,
	[property: JsonPropertyName("time")] long Time,
	[property: JsonPropertyName("log_id")] long LogId
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_SystemInfo ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_SystemInfo ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("visitor_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("time"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("log_id"u8))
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
		return new Resp_SystemInfo(v0, v1, v2);
	}
}

public sealed record Resp_ThreadModel(
	[property: JsonPropertyName("thread_id")] long ThreadId,
	[property: JsonPropertyName("forum_id")] long ForumId,
	[property: JsonPropertyName("thread_title")] string ThreadTitle,
	[property: JsonPropertyName("thread_view_count")] long ThreadViewCount,
	[property: JsonPropertyName("creator_user_id")] long CreatorUserId,
	[property: JsonPropertyName("creator_username")] string CreatorUsername,
	[property: JsonPropertyName("creator_username_html")] string CreatorUsernameHtml,
	[property: JsonPropertyName("thread_create_date")] long ThreadCreateDate,
	[property: JsonPropertyName("thread_update_date")] long ThreadUpdateDate,
	[property: JsonPropertyName("thread_reply_group_id")] long ThreadReplyGroupId,
	[property: JsonPropertyName("thread_comment_ignore_group")] long ThreadCommentIgnoreGroup,
	[property: JsonPropertyName("thread_last_bump_date")] long ThreadLastBumpDate,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("thread_post_count")] long ThreadPostCount,
	[property: JsonPropertyName("thread_is_liked")] bool ThreadIsLiked,
	[property: JsonPropertyName("thread_is_bumped")] bool ThreadIsBumped,
	[property: JsonPropertyName("thread_is_published")] bool ThreadIsPublished,
	[property: JsonPropertyName("thread_is_deleted")] bool ThreadIsDeleted,
	[property: JsonPropertyName("thread_is_sticky")] bool ThreadIsSticky,
	[property: JsonPropertyName("thread_is_closed")] bool ThreadIsClosed,
	[property: JsonPropertyName("thread_is_followed")] bool ThreadIsFollowed,
	[property: JsonPropertyName("thread_is_starred")] bool ThreadIsStarred,
	[property: JsonPropertyName("thread_hide_contacts")] bool? ThreadHideContacts,
	[property: JsonPropertyName("thread_allow_ask_hidden_content")] bool? ThreadAllowAskHiddenContent,
	[property: JsonPropertyName("first_post")] Resp_PostModel FirstPost,
	[property: JsonPropertyName("thread_prefixes")] List<Resp_ThreadModelThreadPrefixes> ThreadPrefixes,
	[property: JsonPropertyName("thread_tags")] Dictionary<string, string> ThreadTags,
	[property: JsonPropertyName("links")] Resp_ThreadModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_ThreadModelPermissions Permissions,
	[property: JsonPropertyName("node_title")] string NodeTitle,
	[property: JsonPropertyName("last_post")] Resp_PostModel? LastPost,
	[property: JsonPropertyName("contest")] Resp_ThreadModelContest? Contest
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		string v2 = null!;
		long v3 = default;
		long v4 = default;
		string v5 = null!;
		string v6 = null!;
		long v7 = default;
		long v8 = default;
		long v9 = default;
		long v10 = default;
		long v11 = default;
		bool v12 = default;
		long v13 = default;
		bool v14 = default;
		bool v15 = default;
		bool v16 = default;
		bool v17 = default;
		bool v18 = default;
		bool v19 = default;
		bool v20 = default;
		bool v21 = default;
		bool? v22 = default;
		bool? v23 = default;
		Resp_PostModel v24 = null!;
		List<Resp_ThreadModelThreadPrefixes> v25 = null!;
		Dictionary<string, string> v26 = null!;
		Resp_ThreadModelLinks v27 = null!;
		Resp_ThreadModelPermissions v28 = null!;
		string v29 = null!;
		Resp_PostModel? v30 = default;
		Resp_ThreadModelContest? v31 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("thread_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("forum_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_title"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread_view_count"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_user_id"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_username"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_username_html"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread_create_date"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_update_date"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_reply_group_id"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_comment_ignore_group"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_last_bump_date"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_post_count"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_liked"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_bumped"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_published"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_deleted"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_sticky"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_closed"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_followed"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_starred"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_hide_contacts"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("thread_allow_ask_hidden_content"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("first_post"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v24 = Resp_PostModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("thread_prefixes"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ThreadModelThreadPrefixes>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ThreadModelThreadPrefixes __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ThreadModelThreadPrefixes.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v25 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("thread_tags"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					var __dict = new Dictionary<string, string>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
					{
						if (reader.TokenType != JsonTokenType.PropertyName) continue;
						var __key = reader.GetString()!;
						reader.Read();
						var __val = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
						__dict[__key] = __val;
					}
					v26 = __dict;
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
					v27 = Resp_ThreadModelLinks.ReadFromReader(ref reader);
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
					v28 = Resp_ThreadModelPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("node_title"u8))
			{
				reader.Read();
				v29 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("last_post"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v30 = Resp_PostModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("contest"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v31 = Resp_ThreadModelContest.ReadFromReader(ref reader);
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
		return new Resp_ThreadModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27, v28, v29, v30, v31);
	}
}

public sealed record Resp_ThreadModelThreadPrefixes(
	[property: JsonPropertyName("prefix_id")] long? PrefixId,
	[property: JsonPropertyName("prefix_title")] string? PrefixTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelThreadPrefixes ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelThreadPrefixes ReadFromReader(ref Utf8JsonReader reader)
	{
		long? v0 = default;
		string? v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("prefix_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("prefix_title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ThreadModelThreadPrefixes(v0, v1);
	}
}

public sealed record Resp_ThreadModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("followers")] string Followers,
	[property: JsonPropertyName("forum")] string Forum,
	[property: JsonPropertyName("posts")] string Posts,
	[property: JsonPropertyName("first_poster")] string FirstPoster,
	[property: JsonPropertyName("first_poster_avatar")] string FirstPosterAvatar,
	[property: JsonPropertyName("first_post")] string FirstPost,
	[property: JsonPropertyName("last_poster")] string? LastPoster,
	[property: JsonPropertyName("last_post")] string? LastPost
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		string v7 = null!;
		string? v8 = default;
		string? v9 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("followers"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("forum"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("posts"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("first_poster"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("first_poster_avatar"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("first_post"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("last_poster"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("last_post"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ThreadModelLinks(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9);
	}
}

public sealed record Resp_ThreadModelPermissionsBump(
	[property: JsonPropertyName("can")] bool Can,
	[property: JsonPropertyName("available_count")] long AvailableCount,
	[property: JsonPropertyName("error")] string Error,
	[property: JsonPropertyName("next_available_time")] long NextAvailableTime
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelPermissionsBump ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelPermissionsBump ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		long v1 = default;
		string v2 = null!;
		long v3 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("available_count"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("error"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("next_available_time"u8))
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
		return new Resp_ThreadModelPermissionsBump(v0, v1, v2, v3);
	}
}

public sealed record Resp_ThreadModelPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("follow")] bool Follow,
	[property: JsonPropertyName("post")] bool Post,
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("bump")] Resp_ThreadModelPermissionsBump Bump
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		Resp_ThreadModelPermissionsBump v5 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("follow"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("bump"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v5 = Resp_ThreadModelPermissionsBump.ReadFromReader(ref reader);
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
		return new Resp_ThreadModelPermissions(v0, v1, v2, v3, v4, v5);
	}
}

public sealed record Resp_ThreadModelContestPrizePlaces(
	[property: JsonPropertyName("place")] long Place,
	[property: JsonPropertyName("amount")] long Amount
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelContestPrizePlaces ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelContestPrizePlaces ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("place"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("amount"u8))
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
		return new Resp_ThreadModelContestPrizePlaces(v0, v1);
	}
}

public sealed record Resp_ThreadModelContestPermissions(
	[property: JsonPropertyName("can_finish")] bool CanFinish,
	[property: JsonPropertyName("can_participate")] bool CanParticipate,
	[property: JsonPropertyName("can_view_user_list")] bool CanViewUserList
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelContestPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelContestPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can_finish"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_participate"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view_user_list"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ThreadModelContestPermissions(v0, v1, v2);
	}
}

public sealed record Resp_ThreadModelContest(
	[property: JsonPropertyName("type")] string Type,
	[property: JsonPropertyName("finish_date")] long FinishDate,
	[property: JsonPropertyName("now_count_members")] long NowCountMembers,
	[property: JsonPropertyName("needed_members")] long NeededMembers,
	[property: JsonPropertyName("is_finished")] long IsFinished,
	[property: JsonPropertyName("count_winners")] long CountWinners,
	[property: JsonPropertyName("require_like_count")] long RequireLikeCount,
	[property: JsonPropertyName("require_total_like_count")] long RequireTotalLikeCount,
	[property: JsonPropertyName("prize_type")] string PrizeType,
	[property: JsonPropertyName("prize_type_phrase")] string PrizeTypePhrase,
	[property: JsonPropertyName("prize_data")] JsonElement PrizeData,
	[property: JsonPropertyName("prize_cost")] long PrizeCost,
	[property: JsonPropertyName("is_money_places")] long IsMoneyPlaces,
	[property: JsonPropertyName("chance_to_win")] double ChanceToWin,
	[property: JsonPropertyName("prize_per_winner")] long? PrizePerWinner,
	[property: JsonPropertyName("prize_places")] Resp_ThreadModelContestPrizePlaces? PrizePlaces,
	[property: JsonPropertyName("already_participate")] bool AlreadyParticipate,
	[property: JsonPropertyName("permissions")] Resp_ThreadModelContestPermissions Permissions
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelContest ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelContest ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		long v2 = default;
		long v3 = default;
		long v4 = default;
		long v5 = default;
		long v6 = default;
		long v7 = default;
		string v8 = null!;
		string v9 = null!;
		JsonElement v10 = default;
		long v11 = default;
		long v12 = default;
		double v13 = default;
		long? v14 = default;
		Resp_ThreadModelContestPrizePlaces? v15 = default;
		bool v16 = default;
		Resp_ThreadModelContestPermissions v17 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("type"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("finish_date"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("now_count_members"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("needed_members"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_finished"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("count_winners"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("require_like_count"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("require_total_like_count"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("prize_type"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("prize_type_phrase"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("prize_data"u8))
			{
				reader.Read();
				v10 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else if (reader.ValueTextEquals("prize_cost"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_money_places"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("chance_to_win"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("prize_per_winner"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("prize_places"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v15 = Resp_ThreadModelContestPrizePlaces.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("already_participate"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("permissions"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v17 = Resp_ThreadModelContestPermissions.ReadFromReader(ref reader);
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
		return new Resp_ThreadModelContest(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17);
	}
}

public sealed record Resp_UserModel(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("user_message_count")] long UserMessageCount,
	[property: JsonPropertyName("user_register_date")] long UserRegisterDate,
	[property: JsonPropertyName("user_like_count")] long UserLikeCount,
	[property: JsonPropertyName("user_like2_count")] long UserLike2Count,
	[property: JsonPropertyName("contest_count")] long ContestCount,
	[property: JsonPropertyName("trophy_count")] long TrophyCount,
	[property: JsonPropertyName("short_link")] string ShortLink,
	[property: JsonPropertyName("custom_title")] string CustomTitle,
	[property: JsonPropertyName("is_banned")] long IsBanned,
	[property: JsonPropertyName("display_banner_id")] long DisplayBannerId,
	[property: JsonPropertyName("display_icon_group_id")] long DisplayIconGroupId,
	[property: JsonPropertyName("balance")] string Balance,
	[property: JsonPropertyName("hold")] string Hold,
	[property: JsonPropertyName("currency")] string Currency,
	[property: JsonPropertyName("user_email")] string UserEmail,
	[property: JsonPropertyName("user_unread_notification_count")] long UserUnreadNotificationCount,
	[property: JsonPropertyName("user_unread_conversation_count")] long UserUnreadConversationCount,
	[property: JsonPropertyName("conv_welcome_message")] string ConvWelcomeMessage,
	[property: JsonPropertyName("show_dob_dateshow_dob_date")] long? ShowDobDateshowDobDate,
	[property: JsonPropertyName("show_dob_year")] long ShowDobYear,
	[property: JsonPropertyName("user_title")] string UserTitle,
	[property: JsonPropertyName("user_deposit")] long UserDeposit,
	[property: JsonPropertyName("user_is_valid")] bool UserIsValid,
	[property: JsonPropertyName("user_is_verified")] bool UserIsVerified,
	[property: JsonPropertyName("user_is_followed")] bool UserIsFollowed,
	[property: JsonPropertyName("user_last_seen_date")] long UserLastSeenDate,
	[property: JsonPropertyName("links")] Resp_UserModelLinks Links,
	[property: JsonPropertyName("permissions")] Resp_UserModelPermissions Permissions,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("user_is_visitor")] bool UserIsVisitor,
	[property: JsonPropertyName("user_group_id")] long UserGroupId,
	[property: JsonPropertyName("curator_titles")] List<string> CuratorTitles,
	[property: JsonPropertyName("user_groups")] List<Resp_UserModelUserGroups> UserGroups,
	[property: JsonPropertyName("fields")] List<Resp_UserModelFields> Fields,
	[property: JsonPropertyName("user_timezone_offset")] long UserTimezoneOffset,
	[property: JsonPropertyName("user_external_authentications")] List<Resp_UserModelUserExternalAuthentications> UserExternalAuthentications,
	[property: JsonPropertyName("self_permissions")] Resp_UserModelSelfPermissions SelfPermissions,
	[property: JsonPropertyName("edit_permissions")] Resp_UserModelEditPermissions EditPermissions,
	[property: JsonPropertyName("birthday")] Resp_UserModelBirthday? Birthday,
	[property: JsonPropertyName("secret_answer_rendered")] string SecretAnswerRendered,
	[property: JsonPropertyName("secret_answer_first_letter")] string SecretAnswerFirstLetter,
	[property: JsonPropertyName("user_following")] Resp_UserModelUserFollowing UserFollowing,
	[property: JsonPropertyName("user_followers")] Resp_UserModelUserFollowers UserFollowers,
	[property: JsonPropertyName("profile_threads")] List<Resp_UserModelProfileThreads> ProfileThreads,
	[property: JsonPropertyName("banner")] string Banner
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModel ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModel ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		long v3 = default;
		long v4 = default;
		long v5 = default;
		long v6 = default;
		long v7 = default;
		long v8 = default;
		string v9 = null!;
		string v10 = null!;
		long v11 = default;
		long v12 = default;
		long v13 = default;
		string v14 = null!;
		string v15 = null!;
		string v16 = null!;
		string v17 = null!;
		long v18 = default;
		long v19 = default;
		string v20 = null!;
		long? v21 = default;
		long v22 = default;
		string v23 = null!;
		long v24 = default;
		bool v25 = default;
		bool v26 = default;
		bool v27 = default;
		long v28 = default;
		Resp_UserModelLinks v29 = null!;
		Resp_UserModelPermissions v30 = null!;
		bool v31 = default;
		bool v32 = default;
		long v33 = default;
		List<string> v34 = null!;
		List<Resp_UserModelUserGroups> v35 = null!;
		List<Resp_UserModelFields> v36 = null!;
		long v37 = default;
		List<Resp_UserModelUserExternalAuthentications> v38 = null!;
		Resp_UserModelSelfPermissions v39 = null!;
		Resp_UserModelEditPermissions v40 = null!;
		Resp_UserModelBirthday? v41 = default;
		string v42 = null!;
		string v43 = null!;
		Resp_UserModelUserFollowing v44 = null!;
		Resp_UserModelUserFollowers v45 = null!;
		List<Resp_UserModelProfileThreads> v46 = null!;
		string v47 = null!;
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
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_message_count"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_register_date"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_like_count"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_like2_count"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("contest_count"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("trophy_count"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("short_link"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("custom_title"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_banner_id"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_icon_group_id"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("hold"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("currency"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_email"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_unread_notification_count"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_unread_conversation_count"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("conv_welcome_message"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("show_dob_dateshow_dob_date"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("show_dob_year"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_title"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_deposit"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_valid"u8))
			{
				reader.Read();
				v25 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_verified"u8))
			{
				reader.Read();
				v26 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_followed"u8))
			{
				reader.Read();
				v27 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_last_seen_date"u8))
			{
				reader.Read();
				v28 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("links"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v29 = Resp_UserModelLinks.ReadFromReader(ref reader);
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
					v30 = Resp_UserModelPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v31 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_visitor"u8))
			{
				reader.Read();
				v32 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_group_id"u8))
			{
				reader.Read();
				v33 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("curator_titles"u8))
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
					v34 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user_groups"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_UserModelUserGroups>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_UserModelUserGroups __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_UserModelUserGroups.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v35 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("fields"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_UserModelFields>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_UserModelFields __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_UserModelFields.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v36 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user_timezone_offset"u8))
			{
				reader.Read();
				v37 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_external_authentications"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_UserModelUserExternalAuthentications>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_UserModelUserExternalAuthentications __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_UserModelUserExternalAuthentications.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v38 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("self_permissions"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v39 = Resp_UserModelSelfPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("edit_permissions"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v40 = Resp_UserModelEditPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("birthday"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v41 = Resp_UserModelBirthday.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("secret_answer_rendered"u8))
			{
				reader.Read();
				v42 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("secret_answer_first_letter"u8))
			{
				reader.Read();
				v43 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_following"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v44 = Resp_UserModelUserFollowing.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user_followers"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v45 = Resp_UserModelUserFollowers.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("profile_threads"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_UserModelProfileThreads>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_UserModelProfileThreads __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_UserModelProfileThreads.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v46 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("banner"u8))
			{
				reader.Read();
				v47 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27, v28, v29, v30, v31, v32, v33, v34, v35, v36, v37, v38, v39, v40, v41, v42, v43, v44, v45, v46, v47);
	}
}

public sealed record Resp_UserModelLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("avatar")] string Avatar,
	[property: JsonPropertyName("avatar_big")] string AvatarBig,
	[property: JsonPropertyName("avatar_small")] string AvatarSmall,
	[property: JsonPropertyName("followers")] string Followers,
	[property: JsonPropertyName("followings")] string Followings,
	[property: JsonPropertyName("ignore")] string Ignore,
	[property: JsonPropertyName("background_l")] string BackgroundL,
	[property: JsonPropertyName("background_m")] string BackgroundM,
	[property: JsonPropertyName("timeline")] string Timeline
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		string v7 = null!;
		string v8 = null!;
		string v9 = null!;
		string v10 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar_big"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar_small"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("followers"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("followings"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("ignore"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("background_l"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("background_m"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("timeline"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelLinks(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10);
	}
}

public sealed record Resp_UserModelPermissions(
	[property: JsonPropertyName("edit")] bool Edit,
	[property: JsonPropertyName("follow")] bool Follow,
	[property: JsonPropertyName("create_conversation")] bool CreateConversation,
	[property: JsonPropertyName("ignore")] bool Ignore,
	[property: JsonPropertyName("profile_post")] bool ProfilePost
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("edit"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("follow"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("create_conversation"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("ignore"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("profile_post"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelPermissions(v0, v1, v2, v3, v4);
	}
}

public sealed record Resp_UserModelUserGroups(
	[property: JsonPropertyName("user_group_id")] long UserGroupId,
	[property: JsonPropertyName("user_group_title")] string UserGroupTitle,
	[property: JsonPropertyName("user_group_title_en")] string UserGroupTitleEn,
	[property: JsonPropertyName("user_group_banner_css_class")] string UserGroupBannerCssClass,
	[property: JsonPropertyName("user_group_banner_text")] string UserGroupBannerText,
	[property: JsonPropertyName("user_group_banner_text_en")] string UserGroupBannerTextEn,
	[property: JsonPropertyName("display_group_selectable")] bool DisplayGroupSelectable,
	[property: JsonPropertyName("display_banner_selectable")] bool DisplayBannerSelectable,
	[property: JsonPropertyName("display_icon_selectable")] bool DisplayIconSelectable,
	[property: JsonPropertyName("is_primary_group")] bool IsPrimaryGroup,
	[property: JsonPropertyName("user_group_icon_class")] string UserGroupIconClass
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelUserGroups ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelUserGroups ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		bool v6 = default;
		bool v7 = default;
		bool v8 = default;
		bool v9 = default;
		string v10 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("user_group_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_group_title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_group_title_en"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_group_banner_css_class"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_group_banner_text"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_group_banner_text_en"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("display_group_selectable"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_banner_selectable"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_icon_selectable"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_primary_group"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_group_icon_class"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelUserGroups(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10);
	}
}

public sealed record Resp_UserModelFieldsChoices(
	[property: JsonPropertyName("key")] string Key,
	[property: JsonPropertyName("value")] string Value
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelFieldsChoices ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelFieldsChoices ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("key"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("value"u8))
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
		return new Resp_UserModelFieldsChoices(v0, v1);
	}
}

public sealed record Resp_UserModelFields(
	[property: JsonPropertyName("id")] string Id,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("description")] string Description,
	[property: JsonPropertyName("position")] string Position,
	[property: JsonPropertyName("is_required")] bool IsRequired,
	[property: JsonPropertyName("is_system")] bool IsSystem,
	[property: JsonPropertyName("value")] string? Value,
	[property: JsonPropertyName("editable")] bool Editable,
	[property: JsonPropertyName("is_multi_choice")] bool IsMultiChoice,
	[property: JsonPropertyName("choices")] List<Resp_UserModelFieldsChoices> Choices,
	[property: JsonPropertyName("values")] List<JsonElement> Values
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelFields ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelFields ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		bool v4 = default;
		bool v5 = default;
		string? v6 = default;
		bool v7 = default;
		bool v8 = default;
		List<Resp_UserModelFieldsChoices> v9 = null!;
		List<JsonElement> v10 = null!;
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
			else if (reader.ValueTextEquals("description"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("position"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("is_required"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_system"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("value"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("editable"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_multi_choice"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("choices"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_UserModelFieldsChoices>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_UserModelFieldsChoices __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_UserModelFieldsChoices.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v9 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("values"u8))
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
					v10 = __lst;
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
		return new Resp_UserModelFields(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10);
	}
}

public sealed record Resp_UserModelUserExternalAuthentications(
	[property: JsonPropertyName("provider")] string Provider,
	[property: JsonPropertyName("provider_key")] string ProviderKey
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelUserExternalAuthentications ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelUserExternalAuthentications ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("provider"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("provider_key"u8))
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
		return new Resp_UserModelUserExternalAuthentications(v0, v1);
	}
}

public sealed record Resp_UserModelSelfPermissions(
	[property: JsonPropertyName("create_conversation")] bool CreateConversation
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelSelfPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelSelfPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("create_conversation"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelSelfPermissions(v0);
	}
}

public sealed record Resp_UserModelEditPermissions(
	[property: JsonPropertyName("password")] bool Password,
	[property: JsonPropertyName("user_email")] bool UserEmail,
	[property: JsonPropertyName("username")] bool Username,
	[property: JsonPropertyName("user_title")] bool UserTitle,
	[property: JsonPropertyName("short_link")] bool ShortLink,
	[property: JsonPropertyName("hide_username_logs")] bool HideUsernameLogs,
	[property: JsonPropertyName("primary_group_id")] bool PrimaryGroupId,
	[property: JsonPropertyName("secondary_group_ids")] bool SecondaryGroupIds,
	[property: JsonPropertyName("user_dob_day")] bool UserDobDay,
	[property: JsonPropertyName("user_dob_month")] bool UserDobMonth,
	[property: JsonPropertyName("user_dob_year")] bool UserDobYear,
	[property: JsonPropertyName("fields")] bool Fields
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelEditPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelEditPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		bool v7 = default;
		bool v8 = default;
		bool v9 = default;
		bool v10 = default;
		bool v11 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("password"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_email"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_title"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("short_link"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("hide_username_logs"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("primary_group_id"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("secondary_group_ids"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_dob_day"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_dob_month"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_dob_year"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("fields"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelEditPermissions(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11);
	}
}

public sealed record Resp_UserModelBirthdayTimeStamp(
	[property: JsonPropertyName("date")] string Date,
	[property: JsonPropertyName("timezone_type")] long TimezoneType,
	[property: JsonPropertyName("timezone")] string Timezone
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelBirthdayTimeStamp ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelBirthdayTimeStamp ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long v1 = default;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("date"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("timezone_type"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("timezone"u8))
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
		return new Resp_UserModelBirthdayTimeStamp(v0, v1, v2);
	}
}

public sealed record Resp_UserModelBirthday(
	[property: JsonPropertyName("age")] long Age,
	[property: JsonPropertyName("timeStamp")] Resp_UserModelBirthdayTimeStamp TimeStamp,
	[property: JsonPropertyName("format")] string Format
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelBirthday ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelBirthday ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		Resp_UserModelBirthdayTimeStamp v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("age"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("timeStamp"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v1 = Resp_UserModelBirthdayTimeStamp.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("format"u8))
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
		return new Resp_UserModelBirthday(v0, v1, v2);
	}
}

public sealed record Resp_UserModelUserFollowingUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("avatar")] string Avatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelUserFollowingUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelUserFollowingUsers ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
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
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar"u8))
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
		return new Resp_UserModelUserFollowingUsers(v0, v1, v2, v3);
	}
}

public sealed record Resp_UserModelUserFollowing(
	[property: JsonPropertyName("users")] List<Resp_UserModelUserFollowingUsers> Users,
	[property: JsonPropertyName("count")] long Count
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelUserFollowing ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelUserFollowing ReadFromReader(ref Utf8JsonReader reader)
	{
		List<Resp_UserModelUserFollowingUsers> v0 = null!;
		long v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("users"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_UserModelUserFollowingUsers>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_UserModelUserFollowingUsers __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_UserModelUserFollowingUsers.ReadFromReader(ref reader);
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
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelUserFollowing(v0, v1);
	}
}

public sealed record Resp_UserModelUserFollowersUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("avatar")] string Avatar
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelUserFollowersUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelUserFollowersUsers ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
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
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("avatar"u8))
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
		return new Resp_UserModelUserFollowersUsers(v0, v1, v2, v3);
	}
}

public sealed record Resp_UserModelUserFollowers(
	[property: JsonPropertyName("users")] List<Resp_UserModelUserFollowersUsers> Users,
	[property: JsonPropertyName("count")] long Count
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelUserFollowers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelUserFollowers ReadFromReader(ref Utf8JsonReader reader)
	{
		List<Resp_UserModelUserFollowersUsers> v0 = null!;
		long v1 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("users"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_UserModelUserFollowersUsers>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_UserModelUserFollowersUsers __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_UserModelUserFollowersUsers.ReadFromReader(ref reader);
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
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelUserFollowers(v0, v1);
	}
}

public sealed record Resp_UserModelProfileThreadsThreadTags(
	[property: JsonPropertyName("1403")] string _1403,
	[property: JsonPropertyName("8176")] string _8176,
	[property: JsonPropertyName("38")] string _38,
	[property: JsonPropertyName("1953")] string _1953,
	[property: JsonPropertyName("523")] string _523
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelProfileThreadsThreadTags ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelProfileThreadsThreadTags ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("1403"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("8176"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("38"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("1953"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("523"u8))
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
		return new Resp_UserModelProfileThreadsThreadTags(v0, v1, v2, v3, v4);
	}
}

public sealed record Resp_UserModelProfileThreadsLinks(
	[property: JsonPropertyName("permalink")] string Permalink,
	[property: JsonPropertyName("detail")] string Detail,
	[property: JsonPropertyName("followers")] string Followers,
	[property: JsonPropertyName("forum")] string Forum,
	[property: JsonPropertyName("posts")] string Posts,
	[property: JsonPropertyName("first_poster")] string FirstPoster,
	[property: JsonPropertyName("first_poster_avatar")] string FirstPosterAvatar,
	[property: JsonPropertyName("first_post")] string FirstPost,
	[property: JsonPropertyName("last_post")] string LastPost
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelProfileThreadsLinks ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelProfileThreadsLinks ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		string v6 = null!;
		string v7 = null!;
		string v8 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("permalink"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("detail"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("followers"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("forum"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("posts"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("first_poster"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("first_poster_avatar"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("first_post"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("last_post"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelProfileThreadsLinks(v0, v1, v2, v3, v4, v5, v6, v7, v8);
	}
}

public sealed record Resp_UserModelProfileThreadsPermissionsBump(
	[property: JsonPropertyName("can")] bool Can,
	[property: JsonPropertyName("available_count")] long AvailableCount,
	[property: JsonPropertyName("error")] JsonElement Error,
	[property: JsonPropertyName("next_available_time")] JsonElement NextAvailableTime
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelProfileThreadsPermissionsBump ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelProfileThreadsPermissionsBump ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		long v1 = default;
		JsonElement v2 = default;
		JsonElement v3 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("available_count"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("error"u8))
			{
				reader.Read();
				v2 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else if (reader.ValueTextEquals("next_available_time"u8))
			{
				reader.Read();
				v3 = JsonDocument.ParseValue(ref reader).RootElement.Clone();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelProfileThreadsPermissionsBump(v0, v1, v2, v3);
	}
}

public sealed record Resp_UserModelProfileThreadsPermissions(
	[property: JsonPropertyName("view")] bool View,
	[property: JsonPropertyName("delete")] bool Delete,
	[property: JsonPropertyName("follow")] bool Follow,
	[property: JsonPropertyName("post")] bool Post,
	[property: JsonPropertyName("bump")] Resp_UserModelProfileThreadsPermissionsBump Bump
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelProfileThreadsPermissions ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelProfileThreadsPermissions ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		Resp_UserModelProfileThreadsPermissionsBump v4 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("view"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("delete"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("follow"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("bump"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v4 = Resp_UserModelProfileThreadsPermissionsBump.ReadFromReader(ref reader);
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
		return new Resp_UserModelProfileThreadsPermissions(v0, v1, v2, v3, v4);
	}
}

public sealed record Resp_UserModelProfileThreads(
	[property: JsonPropertyName("thread_id")] long ThreadId,
	[property: JsonPropertyName("forum_id")] long ForumId,
	[property: JsonPropertyName("thread_title")] string ThreadTitle,
	[property: JsonPropertyName("thread_view_count")] long ThreadViewCount,
	[property: JsonPropertyName("creator_user_id")] long CreatorUserId,
	[property: JsonPropertyName("creator_username")] string CreatorUsername,
	[property: JsonPropertyName("creator_username_html")] string CreatorUsernameHtml,
	[property: JsonPropertyName("thread_create_date")] long ThreadCreateDate,
	[property: JsonPropertyName("thread_update_date")] long ThreadUpdateDate,
	[property: JsonPropertyName("thread_reply_group_id")] long ThreadReplyGroupId,
	[property: JsonPropertyName("thread_comment_ignore_group")] long ThreadCommentIgnoreGroup,
	[property: JsonPropertyName("thread_last_bump_date")] long ThreadLastBumpDate,
	[property: JsonPropertyName("thread_hide_contacts")] long ThreadHideContacts,
	[property: JsonPropertyName("thread_allow_ask_hidden_content")] long ThreadAllowAskHiddenContent,
	[property: JsonPropertyName("user_is_ignored")] bool UserIsIgnored,
	[property: JsonPropertyName("thread_post_count")] long ThreadPostCount,
	[property: JsonPropertyName("thread_is_bumped")] bool ThreadIsBumped,
	[property: JsonPropertyName("thread_is_published")] bool ThreadIsPublished,
	[property: JsonPropertyName("thread_is_deleted")] bool ThreadIsDeleted,
	[property: JsonPropertyName("thread_is_sticky")] bool ThreadIsSticky,
	[property: JsonPropertyName("thread_is_closed")] bool ThreadIsClosed,
	[property: JsonPropertyName("thread_is_followed")] bool ThreadIsFollowed,
	[property: JsonPropertyName("thread_is_starred")] bool ThreadIsStarred,
	[property: JsonPropertyName("thread_prefixes")] List<JsonElement> ThreadPrefixes,
	[property: JsonPropertyName("thread_tags")] Resp_UserModelProfileThreadsThreadTags ThreadTags,
	[property: JsonPropertyName("links")] Resp_UserModelProfileThreadsLinks Links,
	[property: JsonPropertyName("permissions")] Resp_UserModelProfileThreadsPermissions Permissions,
	[property: JsonPropertyName("node_title")] string NodeTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_UserModelProfileThreads ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_UserModelProfileThreads ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		string v2 = null!;
		long v3 = default;
		long v4 = default;
		string v5 = null!;
		string v6 = null!;
		long v7 = default;
		long v8 = default;
		long v9 = default;
		long v10 = default;
		long v11 = default;
		long v12 = default;
		long v13 = default;
		bool v14 = default;
		long v15 = default;
		bool v16 = default;
		bool v17 = default;
		bool v18 = default;
		bool v19 = default;
		bool v20 = default;
		bool v21 = default;
		bool v22 = default;
		List<JsonElement> v23 = null!;
		Resp_UserModelProfileThreadsThreadTags v24 = null!;
		Resp_UserModelProfileThreadsLinks v25 = null!;
		Resp_UserModelProfileThreadsPermissions v26 = null!;
		string v27 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("thread_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("forum_id"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_title"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread_view_count"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_user_id"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("creator_username"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("creator_username_html"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread_create_date"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_update_date"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_reply_group_id"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_comment_ignore_group"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_last_bump_date"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_hide_contacts"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_allow_ask_hidden_content"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_is_ignored"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_post_count"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_bumped"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_published"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_deleted"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_sticky"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_closed"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_followed"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_starred"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_prefixes"u8))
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
					v23 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("thread_tags"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v24 = Resp_UserModelProfileThreadsThreadTags.ReadFromReader(ref reader);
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
					v25 = Resp_UserModelProfileThreadsLinks.ReadFromReader(ref reader);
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
					v26 = Resp_UserModelProfileThreadsPermissions.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("node_title"u8))
			{
				reader.Read();
				v27 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_UserModelProfileThreads(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27);
	}
}

