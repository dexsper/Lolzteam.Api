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
	[property: JsonPropertyName("forums")] List<Resp_ForumModelForums> Forums,
	[property: JsonPropertyName("forums_total")] long ForumsTotal,
	[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo,
	[property: JsonPropertyName("tabs")] List<Resp_ForumModelTabs> Tabs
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
		List<Resp_ForumModelForums> v0 = null!;
		long v1 = default;
		Resp_SystemInfo v2 = null!;
		List<Resp_ForumModelTabs> v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("forums"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ForumModelForums>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ForumModelForums __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ForumModelForums.ReadFromReader(ref reader);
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
			else if (reader.ValueTextEquals("forums_total"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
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
			else if (reader.ValueTextEquals("tabs"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ForumModelTabs>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ForumModelTabs __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ForumModelTabs.ReadFromReader(ref reader);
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
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ForumModel(v0, v1, v2, v3);
	}
}

public sealed record Resp_ForumModelForumsBreadcrumbs(
	[property: JsonPropertyName("node_id")] long NodeId,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("node_type_id")] string NodeTypeId
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelForumsBreadcrumbs ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelForumsBreadcrumbs ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("node_id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("node_type_id"u8))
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
		return new Resp_ForumModelForumsBreadcrumbs(v0, v1, v2);
	}
}

public sealed record Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes(
	[property: JsonPropertyName("prefix_id")] long PrefixId,
	[property: JsonPropertyName("css_class")] string CssClass,
	[property: JsonPropertyName("prefix_title")] string PrefixTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes(v0, v1, v2);
	}
}

public sealed record Resp_ForumModelForumsTypeDataPrefixes(
	[property: JsonPropertyName("group_title")] string GroupTitle,
	[property: JsonPropertyName("group_prefixes")] List<Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes> GroupPrefixes
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelForumsTypeDataPrefixes ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelForumsTypeDataPrefixes ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		List<Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes> v1 = null!;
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
					var __lst = new List<Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ForumModelForumsTypeDataPrefixesGroupPrefixes.ReadFromReader(ref reader);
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
		return new Resp_ForumModelForumsTypeDataPrefixes(v0, v1);
	}
}

public sealed record Resp_ForumModelForumsTypeData(
	[property: JsonPropertyName("allow_poll")] bool AllowPoll,
	[property: JsonPropertyName("allow_posting")] bool AllowPosting,
	[property: JsonPropertyName("can_create_thread")] bool CanCreateThread,
	[property: JsonPropertyName("can_delete")] bool CanDelete,
	[property: JsonPropertyName("can_edit")] bool CanEdit,
	[property: JsonPropertyName("can_edit_tags")] bool CanEditTags,
	[property: JsonPropertyName("can_view")] bool CanView,
	[property: JsonPropertyName("can_watch")] bool CanWatch,
	[property: JsonPropertyName("default_prefix_id")] long DefaultPrefixId,
	[property: JsonPropertyName("discussion_count")] long DiscussionCount,
	[property: JsonPropertyName("find_new")] bool FindNew,
	[property: JsonPropertyName("is_like2_node")] bool IsLike2Node,
	[property: JsonPropertyName("is_unread")] bool IsUnread,
	[property: JsonPropertyName("is_watched")] bool IsWatched,
	[property: JsonPropertyName("last_post_date")] long LastPostDate,
	[property: JsonPropertyName("last_post_id")] long LastPostId,
	[property: JsonPropertyName("last_post_user_id")] long LastPostUserId,
	[property: JsonPropertyName("last_post_username")] string LastPostUsername,
	[property: JsonPropertyName("last_thread_title")] string LastThreadTitle,
	[property: JsonPropertyName("message_count")] long MessageCount,
	[property: JsonPropertyName("min_deposit")] long MinDeposit,
	[property: JsonPropertyName("min_tags")] long MinTags,
	[property: JsonPropertyName("moderators")] List<JsonElement> Moderators,
	[property: JsonPropertyName("prefixes")] List<Resp_ForumModelForumsTypeDataPrefixes> Prefixes,
	[property: JsonPropertyName("require_prefix")] bool RequirePrefix,
	[property: JsonPropertyName("rules_thread_id")] long RulesThreadId
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelForumsTypeData ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelForumsTypeData ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		bool v7 = default;
		long v8 = default;
		long v9 = default;
		bool v10 = default;
		bool v11 = default;
		bool v12 = default;
		bool v13 = default;
		long v14 = default;
		long v15 = default;
		long v16 = default;
		string v17 = null!;
		string v18 = null!;
		long v19 = default;
		long v20 = default;
		long v21 = default;
		List<JsonElement> v22 = null!;
		List<Resp_ForumModelForumsTypeDataPrefixes> v23 = null!;
		bool v24 = default;
		long v25 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("allow_poll"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("allow_posting"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_create_thread"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_delete"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_edit"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_edit_tags"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_watch"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("default_prefix_id"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("discussion_count"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("find_new"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_like2_node"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_unread"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_watched"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_date"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_id"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_user_id"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_username"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("last_thread_title"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_count"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("min_deposit"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("min_tags"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("moderators"u8))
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
					v22 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("prefixes"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ForumModelForumsTypeDataPrefixes>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ForumModelForumsTypeDataPrefixes __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ForumModelForumsTypeDataPrefixes.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v23 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("require_prefix"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("rules_thread_id"u8))
			{
				reader.Read();
				v25 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ForumModelForumsTypeData(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25);
	}
}

public sealed record Resp_ForumModelForums(
	[property: JsonPropertyName("active_icon_content")] string ActiveIconContent,
	[property: JsonPropertyName("breadcrumbs")] List<Resp_ForumModelForumsBreadcrumbs> Breadcrumbs,
	[property: JsonPropertyName("description")] string Description,
	[property: JsonPropertyName("description_en")] string DescriptionEn,
	[property: JsonPropertyName("display_in_list")] bool DisplayInList,
	[property: JsonPropertyName("display_order")] long DisplayOrder,
	[property: JsonPropertyName("has_children")] bool HasChildren,
	[property: JsonPropertyName("icon_content")] string IconContent,
	[property: JsonPropertyName("node_id")] long NodeId,
	[property: JsonPropertyName("node_name")] string? NodeName,
	[property: JsonPropertyName("node_type_id")] string NodeTypeId,
	[property: JsonPropertyName("parent_node_id")] long ParentNodeId,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("title_en")] string TitleEn,
	[property: JsonPropertyName("type_data")] Resp_ForumModelForumsTypeData TypeData,
	[property: JsonPropertyName("view_url")] string ViewUrl
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelForums ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelForums ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		List<Resp_ForumModelForumsBreadcrumbs> v1 = null!;
		string v2 = null!;
		string v3 = null!;
		bool v4 = default;
		long v5 = default;
		bool v6 = default;
		string v7 = null!;
		long v8 = default;
		string? v9 = default;
		string v10 = null!;
		long v11 = default;
		string v12 = null!;
		string v13 = null!;
		Resp_ForumModelForumsTypeData v14 = null!;
		string v15 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("active_icon_content"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("breadcrumbs"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ForumModelForumsBreadcrumbs>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ForumModelForumsBreadcrumbs __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ForumModelForumsBreadcrumbs.ReadFromReader(ref reader);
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
			else if (reader.ValueTextEquals("description"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("description_en"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("display_in_list"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_order"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("has_children"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("icon_content"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("node_id"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("node_name"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("node_type_id"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("parent_node_id"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("title_en"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("type_data"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v14 = Resp_ForumModelForumsTypeData.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("view_url"u8))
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
		return new Resp_ForumModelForums(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
	}
}

public sealed record Resp_ForumModelTabs(
	[property: JsonPropertyName("link_title")] string LinkTitle,
	[property: JsonPropertyName("isDefault")] bool? IsDefault,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("isHidden")] bool? IsHidden,
	[property: JsonPropertyName("tabLink")] string TabLink,
	[property: JsonPropertyName("isDynamicTitle")] bool? IsDynamicTitle,
	[property: JsonPropertyName("node_ids")] string NodeIds,
	[property: JsonPropertyName("isExtendedTab")] bool IsExtendedTab,
	[property: JsonPropertyName("prefixes")] List<JsonElement> Prefixes,
	[property: JsonPropertyName("prefixes_not")] List<JsonElement> PrefixesNot,
	[property: JsonPropertyName("order")] string Order,
	[property: JsonPropertyName("direction")] string Direction,
	[property: JsonPropertyName("period")] string Period,
	[property: JsonPropertyName("state")] string State,
	[property: JsonPropertyName("q")] string Q,
	[property: JsonPropertyName("post_date_from")] string PostDateFrom,
	[property: JsonPropertyName("post_date_to")] string PostDateTo
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ForumModelTabs ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ForumModelTabs ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		bool? v1 = default;
		string v2 = null!;
		bool? v3 = default;
		string v4 = null!;
		bool? v5 = default;
		string v6 = null!;
		bool v7 = default;
		List<JsonElement> v8 = null!;
		List<JsonElement> v9 = null!;
		string v10 = null!;
		string v11 = null!;
		string v12 = null!;
		string v13 = null!;
		string v14 = null!;
		string v15 = null!;
		string v16 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("link_title"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isDefault"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isHidden"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("tabLink"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isDynamicTitle"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("node_ids"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("isExtendedTab"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("prefixes"u8))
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
					v8 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("prefixes_not"u8))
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
					v9 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("order"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("direction"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("period"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("state"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("q"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_date_from"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_date_to"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ForumModelTabs(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16);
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
	[property: JsonPropertyName("avatar_url")] string AvatarUrl,
	[property: JsonPropertyName("can_edit")] bool CanEdit,
	[property: JsonPropertyName("can_hard_delete")] bool CanHardDelete,
	[property: JsonPropertyName("can_react")] bool CanReact,
	[property: JsonPropertyName("can_reply")] bool CanReply,
	[property: JsonPropertyName("can_report")] bool CanReport,
	[property: JsonPropertyName("can_soft_delete")] bool CanSoftDelete,
	[property: JsonPropertyName("can_undelete")] bool CanUndelete,
	[property: JsonPropertyName("can_view")] bool CanView,
	[property: JsonPropertyName("comment_date")] long CommentDate,
	[property: JsonPropertyName("counter_kind")] string CounterKind,
	[property: JsonPropertyName("edit_count")] long EditCount,
	[property: JsonPropertyName("is_banned")] bool IsBanned,
	[property: JsonPropertyName("is_ignored")] bool IsIgnored,
	[property: JsonPropertyName("is_reacted_to")] bool IsReactedTo,
	[property: JsonPropertyName("last_edit_date")] long LastEditDate,
	[property: JsonPropertyName("last_edit_user_id")] long LastEditUserId,
	[property: JsonPropertyName("message")] string Message,
	[property: JsonPropertyName("message_html")] string MessageHtml,
	[property: JsonPropertyName("message_plain_text")] string MessagePlainText,
	[property: JsonPropertyName("message_state")] string MessageState,
	[property: JsonPropertyName("post_comment_id")] long PostCommentId,
	[property: JsonPropertyName("post_id")] long PostId,
	[property: JsonPropertyName("reaction_score")] long ReactionScore,
	[property: JsonPropertyName("reaction_users")] List<Resp_PostCommentModelReactionUsers> ReactionUsers,
	[property: JsonPropertyName("reactions")] Dictionary<string, long> Reactions,
	[property: JsonPropertyName("signature")] string Signature,
	[property: JsonPropertyName("signature_html")] string SignatureHtml,
	[property: JsonPropertyName("signature_plain_text")] string SignaturePlainText,
	[property: JsonPropertyName("thread_id")] long ThreadId,
	[property: JsonPropertyName("update_date")] long UpdateDate,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("view_url")] string ViewUrl,
	[property: JsonPropertyName("warning_id")] long WarningId,
	[property: JsonPropertyName("warning_message")] string WarningMessage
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
		string v0 = null!;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		bool v7 = default;
		bool v8 = default;
		long v9 = default;
		string v10 = null!;
		long v11 = default;
		bool v12 = default;
		bool v13 = default;
		bool v14 = default;
		long v15 = default;
		long v16 = default;
		string v17 = null!;
		string v18 = null!;
		string v19 = null!;
		string v20 = null!;
		long v21 = default;
		long v22 = default;
		long v23 = default;
		List<Resp_PostCommentModelReactionUsers> v24 = null!;
		Dictionary<string, long> v25 = null!;
		string v26 = null!;
		string v27 = null!;
		string v28 = null!;
		long v29 = default;
		long v30 = default;
		long v31 = default;
		string v32 = null!;
		string v33 = null!;
		string v34 = null!;
		long v35 = default;
		string v36 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("avatar_url"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("can_edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_hard_delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_react"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_reply"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_report"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_soft_delete"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_undelete"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_date"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("counter_kind"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("edit_count"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_ignored"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_reacted_to"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_edit_date"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_edit_user_id"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_html"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_plain_text"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_state"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_comment_id"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_id"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_score"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_users"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_PostCommentModelReactionUsers>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_PostCommentModelReactionUsers __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_PostCommentModelReactionUsers.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v24 = __lst;
				}
				else
				{
					reader.Skip();
				}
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
					v25 = __dict;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("signature"u8))
			{
				reader.Read();
				v26 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("signature_html"u8))
			{
				reader.Read();
				v27 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("signature_plain_text"u8))
			{
				reader.Read();
				v28 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("thread_id"u8))
			{
				reader.Read();
				v29 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("update_date"u8))
			{
				reader.Read();
				v30 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v31 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v32 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v33 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("view_url"u8))
			{
				reader.Read();
				v34 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("warning_id"u8))
			{
				reader.Read();
				v35 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("warning_message"u8))
			{
				reader.Read();
				v36 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_PostCommentModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27, v28, v29, v30, v31, v32, v33, v34, v35, v36);
	}
}

public sealed record Resp_PostCommentModelReactionUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("reaction_id")] long ReactionId,
	[property: JsonPropertyName("quantity")] long Quantity
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostCommentModelReactionUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostCommentModelReactionUsers ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_PostCommentModelReactionUsers(v0, v1, v2, v3);
	}
}

public sealed record Resp_PostModel(
	[property: JsonPropertyName("avatar_url")] string AvatarUrl,
	[property: JsonPropertyName("can_edit")] bool CanEdit,
	[property: JsonPropertyName("can_hard_delete")] bool CanHardDelete,
	[property: JsonPropertyName("can_react")] bool CanReact,
	[property: JsonPropertyName("can_reply")] bool CanReply,
	[property: JsonPropertyName("can_report")] bool CanReport,
	[property: JsonPropertyName("can_soft_delete")] bool CanSoftDelete,
	[property: JsonPropertyName("can_stick")] bool CanStick,
	[property: JsonPropertyName("can_undelete")] bool CanUndelete,
	[property: JsonPropertyName("can_unstick")] bool CanUnstick,
	[property: JsonPropertyName("can_view")] bool CanView,
	[property: JsonPropertyName("counter_kind")] string CounterKind,
	[property: JsonPropertyName("edit_count")] long EditCount,
	[property: JsonPropertyName("is_banned")] bool IsBanned,
	[property: JsonPropertyName("is_first_post")] bool IsFirstPost,
	[property: JsonPropertyName("is_ignored")] bool IsIgnored,
	[property: JsonPropertyName("is_last_post")] bool IsLastPost,
	[property: JsonPropertyName("is_reacted_to")] bool IsReactedTo,
	[property: JsonPropertyName("is_staff")] bool IsStaff,
	[property: JsonPropertyName("is_sticked")] bool IsSticked,
	[property: JsonPropertyName("is_unread")] bool IsUnread,
	[property: JsonPropertyName("last_edit_date")] long LastEditDate,
	[property: JsonPropertyName("last_edit_user_id")] long LastEditUserId,
	[property: JsonPropertyName("message")] string Message,
	[property: JsonPropertyName("message_html")] string MessageHtml,
	[property: JsonPropertyName("message_plain_text")] string MessagePlainText,
	[property: JsonPropertyName("message_state")] string MessageState,
	[property: JsonPropertyName("node_id")] long NodeId,
	[property: JsonPropertyName("position")] long Position,
	[property: JsonPropertyName("post_date")] long PostDate,
	[property: JsonPropertyName("post_id")] long PostId,
	[property: JsonPropertyName("reaction_score")] long ReactionScore,
	[property: JsonPropertyName("reaction_users")] List<Resp_PostModelReactionUsers> ReactionUsers,
	[property: JsonPropertyName("reactions")] Dictionary<string, long> Reactions,
	[property: JsonPropertyName("signature")] string Signature,
	[property: JsonPropertyName("signature_html")] string SignatureHtml,
	[property: JsonPropertyName("signature_plain_text")] string SignaturePlainText,
	[property: JsonPropertyName("sticky_user_id")] long StickyUserId,
	[property: JsonPropertyName("thread")] Resp_ThreadModel Thread,
	[property: JsonPropertyName("thread_id")] long ThreadId,
	[property: JsonPropertyName("thread_is_closed")] bool ThreadIsClosed,
	[property: JsonPropertyName("thread_is_deleted")] bool ThreadIsDeleted,
	[property: JsonPropertyName("update_date")] long UpdateDate,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("view_url")] string ViewUrl,
	[property: JsonPropertyName("warning_id")] long WarningId,
	[property: JsonPropertyName("warning_message")] string WarningMessage,
	[property: JsonPropertyName("comment_count")] long CommentCount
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
		string v0 = null!;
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
		string v11 = null!;
		long v12 = default;
		bool v13 = default;
		bool v14 = default;
		bool v15 = default;
		bool v16 = default;
		bool v17 = default;
		bool v18 = default;
		bool v19 = default;
		bool v20 = default;
		long v21 = default;
		long v22 = default;
		string v23 = null!;
		string v24 = null!;
		string v25 = null!;
		string v26 = null!;
		long v27 = default;
		long v28 = default;
		long v29 = default;
		long v30 = default;
		long v31 = default;
		List<Resp_PostModelReactionUsers> v32 = null!;
		Dictionary<string, long> v33 = null!;
		string v34 = null!;
		string v35 = null!;
		string v36 = null!;
		long v37 = default;
		Resp_ThreadModel v38 = null!;
		long v39 = default;
		bool v40 = default;
		bool v41 = default;
		long v42 = default;
		long v43 = default;
		string v44 = null!;
		string v45 = null!;
		string v46 = null!;
		long v47 = default;
		string v48 = null!;
		long v49 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("avatar_url"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("can_edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_hard_delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_react"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_reply"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_report"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_soft_delete"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_stick"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_undelete"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_unstick"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("counter_kind"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("edit_count"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_first_post"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_ignored"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_last_post"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_reacted_to"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_staff"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_sticked"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_unread"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_edit_date"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_edit_user_id"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_html"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_plain_text"u8))
			{
				reader.Read();
				v25 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_state"u8))
			{
				reader.Read();
				v26 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("node_id"u8))
			{
				reader.Read();
				v27 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("position"u8))
			{
				reader.Read();
				v28 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_date"u8))
			{
				reader.Read();
				v29 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_id"u8))
			{
				reader.Read();
				v30 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_score"u8))
			{
				reader.Read();
				v31 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_users"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_PostModelReactionUsers>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_PostModelReactionUsers __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_PostModelReactionUsers.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v32 = __lst;
				}
				else
				{
					reader.Skip();
				}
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
					v33 = __dict;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("signature"u8))
			{
				reader.Read();
				v34 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("signature_html"u8))
			{
				reader.Read();
				v35 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("signature_plain_text"u8))
			{
				reader.Read();
				v36 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sticky_user_id"u8))
			{
				reader.Read();
				v37 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v38 = Resp_ThreadModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("thread_id"u8))
			{
				reader.Read();
				v39 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_closed"u8))
			{
				reader.Read();
				v40 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("thread_is_deleted"u8))
			{
				reader.Read();
				v41 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("update_date"u8))
			{
				reader.Read();
				v42 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v43 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v44 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v45 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("view_url"u8))
			{
				reader.Read();
				v46 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("warning_id"u8))
			{
				reader.Read();
				v47 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("warning_message"u8))
			{
				reader.Read();
				v48 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("comment_count"u8))
			{
				reader.Read();
				v49 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_PostModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27, v28, v29, v30, v31, v32, v33, v34, v35, v36, v37, v38, v39, v40, v41, v42, v43, v44, v45, v46, v47, v48, v49);
	}
}

public sealed record Resp_PostModelReactionUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("reaction_id")] long ReactionId,
	[property: JsonPropertyName("quantity")] long Quantity
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_PostModelReactionUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_PostModelReactionUsers ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_PostModelReactionUsers(v0, v1, v2, v3);
	}
}

public sealed record Resp_ProfilePostCommentModel(
	[property: JsonPropertyName("can_edit")] bool CanEdit,
	[property: JsonPropertyName("can_hard_delete")] bool CanHardDelete,
	[property: JsonPropertyName("can_react")] bool CanReact,
	[property: JsonPropertyName("can_report")] bool CanReport,
	[property: JsonPropertyName("can_soft_delete")] bool CanSoftDelete,
	[property: JsonPropertyName("can_undelete")] bool CanUndelete,
	[property: JsonPropertyName("can_view")] bool CanView,
	[property: JsonPropertyName("comment_date")] long CommentDate,
	[property: JsonPropertyName("is_ignored")] bool IsIgnored,
	[property: JsonPropertyName("is_reacted_to")] bool IsReactedTo,
	[property: JsonPropertyName("message")] string Message,
	[property: JsonPropertyName("message_html")] string MessageHtml,
	[property: JsonPropertyName("message_plain_text")] string MessagePlainText,
	[property: JsonPropertyName("message_state")] string MessageState,
	[property: JsonPropertyName("profile_post_comment_id")] long ProfilePostCommentId,
	[property: JsonPropertyName("profile_post_id")] long ProfilePostId,
	[property: JsonPropertyName("reaction_score")] long ReactionScore,
	[property: JsonPropertyName("reaction_users")] List<Resp_ProfilePostCommentModelReactionUsers> ReactionUsers,
	[property: JsonPropertyName("reactions")] Dictionary<string, long> Reactions,
	[property: JsonPropertyName("user")] Resp_UserModel User,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("view_url")] string ViewUrl,
	[property: JsonPropertyName("warning_id")] long WarningId,
	[property: JsonPropertyName("warning_message")] string WarningMessage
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
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		long v7 = default;
		bool v8 = default;
		bool v9 = default;
		string v10 = null!;
		string v11 = null!;
		string v12 = null!;
		string v13 = null!;
		long v14 = default;
		long v15 = default;
		long v16 = default;
		List<Resp_ProfilePostCommentModelReactionUsers> v17 = null!;
		Dictionary<string, long> v18 = null!;
		Resp_UserModel v19 = null!;
		long v20 = default;
		string v21 = null!;
		string v22 = null!;
		long v23 = default;
		string v24 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can_edit"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_hard_delete"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_react"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_report"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_soft_delete"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_undelete"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_date"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_ignored"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_reacted_to"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_html"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_plain_text"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_state"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("profile_post_comment_id"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("profile_post_id"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_score"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_users"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ProfilePostCommentModelReactionUsers>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ProfilePostCommentModelReactionUsers __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ProfilePostCommentModelReactionUsers.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v17 = __lst;
				}
				else
				{
					reader.Skip();
				}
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
					v18 = __dict;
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
					v19 = Resp_UserModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("view_url"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("warning_id"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("warning_message"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ProfilePostCommentModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24);
	}
}

public sealed record Resp_ProfilePostCommentModelReactionUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("reaction_id")] long ReactionId,
	[property: JsonPropertyName("quantity")] long Quantity
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostCommentModelReactionUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostCommentModelReactionUsers ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_ProfilePostCommentModelReactionUsers(v0, v1, v2, v3);
	}
}

public sealed record Resp_ProfilePostModel(
	[property: JsonPropertyName("can_comment")] bool CanComment,
	[property: JsonPropertyName("can_edit")] bool CanEdit,
	[property: JsonPropertyName("can_hard_delete")] bool CanHardDelete,
	[property: JsonPropertyName("can_react")] bool CanReact,
	[property: JsonPropertyName("can_report")] bool CanReport,
	[property: JsonPropertyName("can_soft_delete")] bool CanSoftDelete,
	[property: JsonPropertyName("can_stick")] bool CanStick,
	[property: JsonPropertyName("can_undelete")] bool CanUndelete,
	[property: JsonPropertyName("can_view")] bool CanView,
	[property: JsonPropertyName("comment_count")] long CommentCount,
	[property: JsonPropertyName("disable_comments")] bool DisableComments,
	[property: JsonPropertyName("first_comment_date")] long FirstCommentDate,
	[property: JsonPropertyName("is_ignored")] bool IsIgnored,
	[property: JsonPropertyName("is_reacted_to")] bool IsReactedTo,
	[property: JsonPropertyName("is_sticked")] bool IsSticked,
	[property: JsonPropertyName("last_comment_date")] long LastCommentDate,
	[property: JsonPropertyName("message")] string Message,
	[property: JsonPropertyName("message_html")] string MessageHtml,
	[property: JsonPropertyName("message_plain_text")] string MessagePlainText,
	[property: JsonPropertyName("message_state")] string MessageState,
	[property: JsonPropertyName("post_date")] long PostDate,
	[property: JsonPropertyName("profile_post_id")] long ProfilePostId,
	[property: JsonPropertyName("profile_user")] Resp_UserModel ProfileUser,
	[property: JsonPropertyName("profile_user_id")] long ProfileUserId,
	[property: JsonPropertyName("reaction_score")] long ReactionScore,
	[property: JsonPropertyName("reaction_users")] List<Resp_ProfilePostModelReactionUsers> ReactionUsers,
	[property: JsonPropertyName("reactions")] Dictionary<string, long> Reactions,
	[property: JsonPropertyName("sticky_user_id")] long StickyUserId,
	[property: JsonPropertyName("user")] Resp_UserModel User,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("view_url")] string ViewUrl,
	[property: JsonPropertyName("visitor_reaction_id")] long VisitorReactionId,
	[property: JsonPropertyName("warning_id")] long WarningId,
	[property: JsonPropertyName("warning_message")] string WarningMessage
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
		bool v0 = default;
		bool v1 = default;
		bool v2 = default;
		bool v3 = default;
		bool v4 = default;
		bool v5 = default;
		bool v6 = default;
		bool v7 = default;
		bool v8 = default;
		long v9 = default;
		bool v10 = default;
		long v11 = default;
		bool v12 = default;
		bool v13 = default;
		bool v14 = default;
		long v15 = default;
		string v16 = null!;
		string v17 = null!;
		string v18 = null!;
		string v19 = null!;
		long v20 = default;
		long v21 = default;
		Resp_UserModel v22 = null!;
		long v23 = default;
		long v24 = default;
		List<Resp_ProfilePostModelReactionUsers> v25 = null!;
		Dictionary<string, long> v26 = null!;
		long v27 = default;
		Resp_UserModel v28 = null!;
		long v29 = default;
		string v30 = null!;
		string v31 = null!;
		long v32 = default;
		long v33 = default;
		string v34 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("can_comment"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_edit"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_hard_delete"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_react"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_report"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_soft_delete"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_stick"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_undelete"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_count"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("disable_comments"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("first_comment_date"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_ignored"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_reacted_to"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_sticked"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_comment_date"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("message"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_html"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_plain_text"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("message_state"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_date"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("profile_post_id"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("profile_user"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v22 = Resp_UserModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("profile_user_id"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_score"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reaction_users"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<Resp_ProfilePostModelReactionUsers>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ProfilePostModelReactionUsers __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ProfilePostModelReactionUsers.ReadFromReader(ref reader);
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
					v26 = __dict;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("sticky_user_id"u8))
			{
				reader.Read();
				v27 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("user"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v28 = Resp_UserModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v29 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v30 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("view_url"u8))
			{
				reader.Read();
				v31 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("visitor_reaction_id"u8))
			{
				reader.Read();
				v32 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("warning_id"u8))
			{
				reader.Read();
				v33 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("warning_message"u8))
			{
				reader.Read();
				v34 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ProfilePostModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27, v28, v29, v30, v31, v32, v33, v34);
	}
}

public sealed record Resp_ProfilePostModelReactionUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("reaction_id")] long ReactionId,
	[property: JsonPropertyName("quantity")] long Quantity
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ProfilePostModelReactionUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ProfilePostModelReactionUsers ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_ProfilePostModelReactionUsers(v0, v1, v2, v3);
	}
}

public sealed record Resp_React(
	[property: JsonPropertyName("action")] string Action,
	[property: JsonPropertyName("reaction_id")] long? ReactionId,
	[property: JsonPropertyName("reactions")] Dictionary<string, long> Reactions,
	[property: JsonPropertyName("reaction_users")] List<Resp_ReactReactionUsers> ReactionUsers,
	[property: JsonPropertyName("reaction_score")] long ReactionScore,
	[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_React ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_React ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		long? v1 = default;
		Dictionary<string, long> v2 = null!;
		List<Resp_ReactReactionUsers> v3 = null!;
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
					var __lst = new List<Resp_ReactReactionUsers>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						Resp_ReactReactionUsers __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = Resp_ReactReactionUsers.ReadFromReader(ref reader);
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
		return new Resp_React(v0, v1, v2, v3, v4, v5);
	}
}

public sealed record Resp_ReactReactionUsers(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("reaction_id")] long ReactionId,
	[property: JsonPropertyName("quantity")] long Quantity
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ReactReactionUsers ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ReactReactionUsers ReadFromReader(ref Utf8JsonReader reader)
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
		return new Resp_ReactReactionUsers(v0, v1, v2, v3);
	}
}

public sealed record Resp_SystemInfo(
	[property: JsonPropertyName("visitor_id")] long VisitorId,
	[property: JsonPropertyName("time")] long Time,
	[property: JsonPropertyName("log_id")] long LogId,
	[property: JsonPropertyName("rate_limit")] Resp_SystemInfoRateLimit? RateLimit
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
		Resp_SystemInfoRateLimit? v3 = default;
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
			else if (reader.ValueTextEquals("rate_limit"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v3 = Resp_SystemInfoRateLimit.ReadFromReader(ref reader);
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
		return new Resp_SystemInfo(v0, v1, v2, v3);
	}
}

public sealed record Resp_SystemInfoRateLimit(
	[property: JsonPropertyName("limit")] long Limit,
	[property: JsonPropertyName("remaining")] long Remaining,
	[property: JsonPropertyName("reset")] long Reset
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_SystemInfoRateLimit ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_SystemInfoRateLimit ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("limit"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("remaining"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reset"u8))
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
		return new Resp_SystemInfoRateLimit(v0, v1, v2);
	}
}

public sealed record Resp_ThreadModel(
	[property: JsonPropertyName("avatar_url")] string AvatarUrl,
	[property: JsonPropertyName("bump")] Resp_ThreadModelBump Bump,
	[property: JsonPropertyName("can_edit")] bool CanEdit,
	[property: JsonPropertyName("can_hard_delete")] bool CanHardDelete,
	[property: JsonPropertyName("can_reply")] bool CanReply,
	[property: JsonPropertyName("can_reply_anonymously")] bool CanReplyAnonymously,
	[property: JsonPropertyName("can_soft_delete")] bool CanSoftDelete,
	[property: JsonPropertyName("can_view")] bool CanView,
	[property: JsonPropertyName("can_view_moderator_actions")] bool CanViewModeratorActions,
	[property: JsonPropertyName("can_view_user_actions")] bool CanViewUserActions,
	[property: JsonPropertyName("can_watch")] bool CanWatch,
	[property: JsonPropertyName("comment_ignore_group")] bool CommentIgnoreGroup,
	[property: JsonPropertyName("discussion_open")] bool DiscussionOpen,
	[property: JsonPropertyName("discussion_state")] string DiscussionState,
	[property: JsonPropertyName("discussion_type")] string DiscussionType,
	[property: JsonPropertyName("first_post")] Resp_PostModel FirstPost,
	[property: JsonPropertyName("first_post_id")] long FirstPostId,
	[property: JsonPropertyName("first_post_reaction_score")] long FirstPostReactionScore,
	[property: JsonPropertyName("is_bumped")] bool IsBumped,
	[property: JsonPropertyName("is_hidden")] bool IsHidden,
	[property: JsonPropertyName("is_hot")] bool IsHot,
	[property: JsonPropertyName("is_ignored")] bool IsIgnored,
	[property: JsonPropertyName("is_reacted_to")] bool IsReactedTo,
	[property: JsonPropertyName("is_starred")] bool IsStarred,
	[property: JsonPropertyName("is_unread")] bool IsUnread,
	[property: JsonPropertyName("is_watched")] bool IsWatched,
	[property: JsonPropertyName("last_bump_date")] long LastBumpDate,
	[property: JsonPropertyName("last_post_date")] long LastPostDate,
	[property: JsonPropertyName("last_post_id")] long LastPostId,
	[property: JsonPropertyName("last_post_user_id")] long LastPostUserId,
	[property: JsonPropertyName("last_post_username")] string LastPostUsername,
	[property: JsonPropertyName("node_id")] long NodeId,
	[property: JsonPropertyName("node_title")] string NodeTitle,
	[property: JsonPropertyName("post_count")] long PostCount,
	[property: JsonPropertyName("post_date")] long PostDate,
	[property: JsonPropertyName("prefix_id")] long PrefixId,
	[property: JsonPropertyName("prefix_ids")] List<long> PrefixIds,
	[property: JsonPropertyName("reply_count")] long ReplyCount,
	[property: JsonPropertyName("reply_group_id")] long ReplyGroupId,
	[property: JsonPropertyName("review_negative_count")] long ReviewNegativeCount,
	[property: JsonPropertyName("review_paid_count")] long ReviewPaidCount,
	[property: JsonPropertyName("review_positive_count")] long ReviewPositiveCount,
	[property: JsonPropertyName("review_score")] double ReviewScore,
	[property: JsonPropertyName("review_share")] double? ReviewShare,
	[property: JsonPropertyName("review_total_count")] long ReviewTotalCount,
	[property: JsonPropertyName("review_unproven_count")] long ReviewUnprovenCount,
	[property: JsonPropertyName("sticky")] bool Sticky,
	[property: JsonPropertyName("tags")] List<string> Tags,
	[property: JsonPropertyName("thread_id")] long ThreadId,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("title_en")] string TitleEn,
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string UsernameHtml,
	[property: JsonPropertyName("view_count")] long ViewCount,
	[property: JsonPropertyName("view_url")] string ViewUrl,
	[property: JsonPropertyName("visitor_post_count")] long VisitorPostCount,
	[property: JsonPropertyName("allow_ask_hidden_content")] bool? AllowAskHiddenContent,
	[property: JsonPropertyName("hide_contacts")] bool? HideContacts,
	[property: JsonPropertyName("vote_counts")] Resp_ThreadModelVoteCounts? VoteCounts,
	[property: JsonPropertyName("forum")] Resp_ForumModel? Forum,
	[property: JsonPropertyName("contest")] Resp_ThreadModelContest? Contest,
	[property: JsonPropertyName("last_post")] Resp_PostModel? LastPost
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
		string v0 = null!;
		Resp_ThreadModelBump v1 = null!;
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
		bool v12 = default;
		string v13 = null!;
		string v14 = null!;
		Resp_PostModel v15 = null!;
		long v16 = default;
		long v17 = default;
		bool v18 = default;
		bool v19 = default;
		bool v20 = default;
		bool v21 = default;
		bool v22 = default;
		bool v23 = default;
		bool v24 = default;
		bool v25 = default;
		long v26 = default;
		long v27 = default;
		long v28 = default;
		long v29 = default;
		string v30 = null!;
		long v31 = default;
		string v32 = null!;
		long v33 = default;
		long v34 = default;
		long v35 = default;
		List<long> v36 = null!;
		long v37 = default;
		long v38 = default;
		long v39 = default;
		long v40 = default;
		long v41 = default;
		double v42 = default;
		double? v43 = default;
		long v44 = default;
		long v45 = default;
		bool v46 = default;
		List<string> v47 = null!;
		long v48 = default;
		string v49 = null!;
		string v50 = null!;
		long v51 = default;
		string v52 = null!;
		string v53 = null!;
		long v54 = default;
		string v55 = null!;
		long v56 = default;
		bool? v57 = default;
		bool? v58 = default;
		Resp_ThreadModelVoteCounts? v59 = default;
		Resp_ForumModel? v60 = default;
		Resp_ThreadModelContest? v61 = default;
		Resp_PostModel? v62 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("avatar_url"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("bump"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v1 = Resp_ThreadModelBump.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("can_edit"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_hard_delete"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_reply"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_reply_anonymously"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_soft_delete"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view_moderator_actions"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_view_user_actions"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("can_watch"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("comment_ignore_group"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("discussion_open"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("discussion_state"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("discussion_type"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("first_post"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v15 = Resp_PostModel.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("first_post_id"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("first_post_reaction_score"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_bumped"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_hidden"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_hot"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_ignored"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_reacted_to"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_starred"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_unread"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_watched"u8))
			{
				reader.Read();
				v25 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_bump_date"u8))
			{
				reader.Read();
				v26 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_date"u8))
			{
				reader.Read();
				v27 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_id"u8))
			{
				reader.Read();
				v28 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_user_id"u8))
			{
				reader.Read();
				v29 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("last_post_username"u8))
			{
				reader.Read();
				v30 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("node_id"u8))
			{
				reader.Read();
				v31 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("node_title"u8))
			{
				reader.Read();
				v32 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("post_count"u8))
			{
				reader.Read();
				v33 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("post_date"u8))
			{
				reader.Read();
				v34 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("prefix_id"u8))
			{
				reader.Read();
				v35 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("prefix_ids"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<long>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						var __item = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
						__lst.Add(__item);
					}
					v36 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("reply_count"u8))
			{
				reader.Read();
				v37 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("reply_group_id"u8))
			{
				reader.Read();
				v38 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("review_negative_count"u8))
			{
				reader.Read();
				v39 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("review_paid_count"u8))
			{
				reader.Read();
				v40 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("review_positive_count"u8))
			{
				reader.Read();
				v41 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("review_score"u8))
			{
				reader.Read();
				v42 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("review_share"u8))
			{
				reader.Read();
				v43 = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader);
			}
			else if (reader.ValueTextEquals("review_total_count"u8))
			{
				reader.Read();
				v44 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("review_unproven_count"u8))
			{
				reader.Read();
				v45 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("sticky"u8))
			{
				reader.Read();
				v46 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("tags"u8))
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
					v47 = __lst;
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("thread_id"u8))
			{
				reader.Read();
				v48 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v49 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("title_en"u8))
			{
				reader.Read();
				v50 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_id"u8))
			{
				reader.Read();
				v51 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("username"u8))
			{
				reader.Read();
				v52 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("username_html"u8))
			{
				reader.Read();
				v53 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("view_count"u8))
			{
				reader.Read();
				v54 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("view_url"u8))
			{
				reader.Read();
				v55 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("visitor_post_count"u8))
			{
				reader.Read();
				v56 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("allow_ask_hidden_content"u8))
			{
				reader.Read();
				v57 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("hide_contacts"u8))
			{
				reader.Read();
				v58 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("vote_counts"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v59 = Resp_ThreadModelVoteCounts.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("forum"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v60 = Resp_ForumModel.ReadFromReader(ref reader);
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
					v61 = Resp_ThreadModelContest.ReadFromReader(ref reader);
				}
				else
				{
					reader.Skip();
				}
			}
			else if (reader.ValueTextEquals("last_post"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartObject)
				{
					v62 = Resp_PostModel.ReadFromReader(ref reader);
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
		return new Resp_ThreadModel(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23, v24, v25, v26, v27, v28, v29, v30, v31, v32, v33, v34, v35, v36, v37, v38, v39, v40, v41, v42, v43, v44, v45, v46, v47, v48, v49, v50, v51, v52, v53, v54, v55, v56, v57, v58, v59, v60, v61, v62);
	}
}

public sealed record Resp_ThreadModelBump(
	[property: JsonPropertyName("can")] bool Can,
	[property: JsonPropertyName("available_count")] long AvailableCount,
	[property: JsonPropertyName("error")] string? Error,
	[property: JsonPropertyName("next_available_time")] long? NextAvailableTime
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelBump ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelBump ReadFromReader(ref Utf8JsonReader reader)
	{
		bool v0 = default;
		long v1 = default;
		string? v2 = default;
		long? v3 = default;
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
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("next_available_time"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ThreadModelBump(v0, v1, v2, v3);
	}
}

public sealed record Resp_ThreadModelVoteCounts(
	[property: JsonPropertyName("count")] long Count,
	[property: JsonPropertyName("yes")] long Yes,
	[property: JsonPropertyName("no")] long No,
	[property: JsonPropertyName("selected")] long? Selected
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static Resp_ThreadModelVoteCounts ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static Resp_ThreadModelVoteCounts ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		long v1 = default;
		long v2 = default;
		long? v3 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("count"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("yes"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("no"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("selected"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else
			{
				reader.Read();
				reader.Skip();
			}
		}
		return new Resp_ThreadModelVoteCounts(v0, v1, v2, v3);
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
	[property: JsonPropertyName("can_participate_error")] string CanParticipateError,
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
		string v2 = null!;
		bool v3 = default;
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
			else if (reader.ValueTextEquals("can_participate_error"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("can_view_user_list"u8))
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
		return new Resp_ThreadModelContestPermissions(v0, v1, v2, v3);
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
	[property: JsonPropertyName("winners")] List<long>? Winners,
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
		List<long>? v17 = default;
		Resp_ThreadModelContestPermissions v18 = null!;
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
			else if (reader.ValueTextEquals("winners"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<long>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						var __item = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
						__lst.Add(__item);
					}
					v17 = __lst;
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
					v18 = Resp_ThreadModelContestPermissions.ReadFromReader(ref reader);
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
		return new Resp_ThreadModelContest(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18);
	}
}

public sealed record Resp_UserModel(
	[property: JsonPropertyName("user_id")] long UserId,
	[property: JsonPropertyName("username")] string Username,
	[property: JsonPropertyName("username_html")] string? UsernameHtml,
	[property: JsonPropertyName("user_message_count")] long? UserMessageCount,
	[property: JsonPropertyName("user_register_date")] long? UserRegisterDate,
	[property: JsonPropertyName("user_reaction_score")] long? UserReactionScore,
	[property: JsonPropertyName("contest_count")] long ContestCount,
	[property: JsonPropertyName("trophy_count")] long? TrophyCount,
	[property: JsonPropertyName("short_link")] string ShortLink,
	[property: JsonPropertyName("custom_title")] string? CustomTitle,
	[property: JsonPropertyName("is_banned")] bool IsBanned,
	[property: JsonPropertyName("display_banner_id")] long DisplayBannerId,
	[property: JsonPropertyName("display_icon_group_id")] long DisplayIconGroupId,
	[property: JsonPropertyName("is_moderator")] bool IsModerator,
	[property: JsonPropertyName("balance")] string? Balance,
	[property: JsonPropertyName("hold")] string? Hold,
	[property: JsonPropertyName("currency")] string? Currency,
	[property: JsonPropertyName("user_email")] string? UserEmail,
	[property: JsonPropertyName("user_unread_notification_count")] long? UserUnreadNotificationCount,
	[property: JsonPropertyName("user_unread_conversation_count")] long? UserUnreadConversationCount,
	[property: JsonPropertyName("conv_welcome_message")] string? ConvWelcomeMessage,
	[property: JsonPropertyName("show_dob_date")] bool? ShowDobDate,
	[property: JsonPropertyName("show_dob_year")] bool? ShowDobYear,
	[property: JsonPropertyName("user_title")] string UserTitle,
	[property: JsonPropertyName("user_deposit")] long? UserDeposit,
	[property: JsonPropertyName("user_is_valid")] bool? UserIsValid,
	[property: JsonPropertyName("user_is_verified")] bool? UserIsVerified,
	[property: JsonPropertyName("user_is_followed")] bool? UserIsFollowed,
	[property: JsonPropertyName("user_last_seen_date")] long? UserLastSeenDate,
	[property: JsonPropertyName("links")] Resp_UserModelLinks? Links,
	[property: JsonPropertyName("permissions")] Resp_UserModelPermissions? Permissions,
	[property: JsonPropertyName("user_is_ignored")] bool? UserIsIgnored,
	[property: JsonPropertyName("user_is_visitor")] bool? UserIsVisitor,
	[property: JsonPropertyName("user_group_id")] long? UserGroupId,
	[property: JsonPropertyName("curator_titles")] List<string>? CuratorTitles,
	[property: JsonPropertyName("user_groups")] List<Resp_UserModelUserGroups>? UserGroups,
	[property: JsonPropertyName("fields")] List<Resp_UserModelFields>? Fields,
	[property: JsonPropertyName("user_timezone_offset")] long? UserTimezoneOffset,
	[property: JsonPropertyName("user_external_authentications")] List<Resp_UserModelUserExternalAuthentications>? UserExternalAuthentications,
	[property: JsonPropertyName("self_permissions")] Resp_UserModelSelfPermissions? SelfPermissions,
	[property: JsonPropertyName("edit_permissions")] Resp_UserModelEditPermissions? EditPermissions,
	[property: JsonPropertyName("birthday")] Resp_UserModelBirthday? Birthday,
	[property: JsonPropertyName("secret_answer_rendered")] string? SecretAnswerRendered,
	[property: JsonPropertyName("secret_answer_first_letter")] string? SecretAnswerFirstLetter,
	[property: JsonPropertyName("user_following")] Resp_UserModelUserFollowing? UserFollowing,
	[property: JsonPropertyName("user_followers")] Resp_UserModelUserFollowers? UserFollowers,
	[property: JsonPropertyName("profile_threads")] List<Resp_ThreadModel>? ProfileThreads,
	[property: JsonPropertyName("banner")] string? Banner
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
		string? v2 = default;
		long? v3 = default;
		long? v4 = default;
		long? v5 = default;
		long v6 = default;
		long? v7 = default;
		string v8 = null!;
		string? v9 = default;
		bool v10 = default;
		long v11 = default;
		long v12 = default;
		bool v13 = default;
		string? v14 = default;
		string? v15 = default;
		string? v16 = default;
		string? v17 = default;
		long? v18 = default;
		long? v19 = default;
		string? v20 = default;
		bool? v21 = default;
		bool? v22 = default;
		string v23 = null!;
		long? v24 = default;
		bool? v25 = default;
		bool? v26 = default;
		bool? v27 = default;
		long? v28 = default;
		Resp_UserModelLinks? v29 = default;
		Resp_UserModelPermissions? v30 = default;
		bool? v31 = default;
		bool? v32 = default;
		long? v33 = default;
		List<string>? v34 = default;
		List<Resp_UserModelUserGroups>? v35 = default;
		List<Resp_UserModelFields>? v36 = default;
		long? v37 = default;
		List<Resp_UserModelUserExternalAuthentications>? v38 = default;
		Resp_UserModelSelfPermissions? v39 = default;
		Resp_UserModelEditPermissions? v40 = default;
		Resp_UserModelBirthday? v41 = default;
		string? v42 = default;
		string? v43 = default;
		Resp_UserModelUserFollowing? v44 = default;
		Resp_UserModelUserFollowers? v45 = default;
		List<Resp_ThreadModel>? v46 = default;
		string? v47 = default;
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
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("user_message_count"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("user_register_date"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("user_reaction_score"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("contest_count"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("trophy_count"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("short_link"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("custom_title"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("is_banned"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_banner_id"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("display_icon_group_id"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("is_moderator"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("balance"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("hold"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("currency"u8))
			{
				reader.Read();
				v16 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("user_email"u8))
			{
				reader.Read();
				v17 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("user_unread_notification_count"u8))
			{
				reader.Read();
				v18 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("user_unread_conversation_count"u8))
			{
				reader.Read();
				v19 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("conv_welcome_message"u8))
			{
				reader.Read();
				v20 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("show_dob_date"u8))
			{
				reader.Read();
				v21 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("show_dob_year"u8))
			{
				reader.Read();
				v22 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("user_title"u8))
			{
				reader.Read();
				v23 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("user_deposit"u8))
			{
				reader.Read();
				v24 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
			}
			else if (reader.ValueTextEquals("user_is_valid"u8))
			{
				reader.Read();
				v25 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("user_is_verified"u8))
			{
				reader.Read();
				v26 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("user_is_followed"u8))
			{
				reader.Read();
				v27 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("user_last_seen_date"u8))
			{
				reader.Read();
				v28 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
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
				v31 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("user_is_visitor"u8))
			{
				reader.Read();
				v32 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("user_group_id"u8))
			{
				reader.Read();
				v33 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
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
				v37 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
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
				v42 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
			}
			else if (reader.ValueTextEquals("secret_answer_first_letter"u8))
			{
				reader.Read();
				v43 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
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
				v47 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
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
	[property: JsonPropertyName("user_group_icon_class")] string? UserGroupIconClass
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
		string? v10 = default;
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
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader);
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
	[property: JsonPropertyName("editable")] bool? Editable,
	[property: JsonPropertyName("is_multi_choice")] bool? IsMultiChoice,
	[property: JsonPropertyName("choices")] List<Resp_UserModelFieldsChoices>? Choices,
	[property: JsonPropertyName("values")] List<JsonElement>? Values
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
		bool? v7 = default;
		bool? v8 = default;
		List<Resp_UserModelFieldsChoices>? v9 = default;
		List<JsonElement>? v10 = default;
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
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
			}
			else if (reader.ValueTextEquals("is_multi_choice"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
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

