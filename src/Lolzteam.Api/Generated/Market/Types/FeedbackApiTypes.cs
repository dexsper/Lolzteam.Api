// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Market;

public static class FeedbackApiTypes
{
	public sealed record FeedbackListParams
	{
		/// <summary>
		/// Seller ID.
		/// </summary>
		[JsonPropertyName("user_id")]
		public required long? UserId { get; init; }
		/// <summary>
		/// Category ID. Feedback from all categories is returned if not specified.
		/// </summary>
		[JsonPropertyName("category_id")]
		public CategoryId? CategoryId { get; init; }
		/// <summary>
		/// Item ID. Feedback for this item is pinned to the top of the first page and marked with <c>is_for_this_item: true</c> (the first page may contain <c>limit + 1</c> entries in this case).
		/// </summary>
		[JsonPropertyName("item_id")]
		public long? ItemId { get; init; }
		/// <summary>
		/// Feedback type.
		/// <para/>
		/// Default: <c>all</c>
		/// </summary>
		[JsonPropertyName("type")]
		public FeedbackType? Type { get; init; } = FeedbackType.All;
		/// <summary>
		/// Exclude automatic feedback (left by the system 30 days after the purchase).
		/// <para/>
		/// Default: <c>false</c>
		/// </summary>
		[JsonPropertyName("exclude_automatic")]
		public bool? ExcludeAutomatic { get; init; } = false;
		/// <summary>
		/// The number of the page to display results from.
		/// </summary>
		[JsonPropertyName("page")]
		public long? Page { get; init; }
		/// <summary>
		/// Number of feedback per page.
		/// <para/>
		/// Default: <c>5</c>
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; } = 5;

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (UserId is not null)
			{
				writer.WritePropertyName("user_id"u8);
				writer.WriteNumberValue(UserId.Value);
			}
			if (CategoryId is not null)
			{
				writer.WritePropertyName("category_id"u8);
				writer.WriteNumberValue((long)CategoryId.Value);
			}
			if (ItemId is not null)
			{
				writer.WritePropertyName("item_id"u8);
				writer.WriteNumberValue(ItemId.Value);
			}
			if (Type is not null)
			{
				writer.WritePropertyName("type"u8);
				writer.WriteStringValue(Type.Value.ToJsonValue());
			}
			if (ExcludeAutomatic is not null)
			{
				writer.WritePropertyName("exclude_automatic"u8);
				writer.WriteBooleanValue(ExcludeAutomatic.Value);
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

	public sealed record FeedbackListResponse(
		[property: JsonPropertyName("feedbacks")] List<FeedbackModel> Feedbacks,
		[property: JsonPropertyName("pagination")] FeedbackPaginationModel Pagination,
		[property: JsonPropertyName("counts")] FeedbackCountsModel? Counts,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<FeedbackModel> v0 = null!;
			FeedbackPaginationModel v1 = null!;
			FeedbackCountsModel? v2 = default;
			Resp_SystemInfo? v3 = default;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("feedbacks"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<FeedbackModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							FeedbackModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = FeedbackModel.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("pagination"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = FeedbackPaginationModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("counts"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v2 = FeedbackCountsModel.ReadFromReader(ref reader);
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
			return new FeedbackListResponse(v0, v1, v2, v3);
		}
	}

	public sealed record FeedbackCreateBody
	{
		/// <summary>
		/// Item id.
		/// </summary>
		[JsonPropertyName("item_id")]
		public required long? ItemId { get; init; }
		/// <summary>
		/// Is the rating positive?
		/// </summary>
		[JsonPropertyName("is_positive")]
		public required bool? IsPositive { get; init; }
		/// <summary>
		/// Feedback message.
		/// </summary>
		[JsonPropertyName("message")]
		public string? Message { get; init; }
		/// <summary>
		/// HTML formated feedback message.
		/// </summary>
		[JsonPropertyName("message_html")]
		public string? MessageHtml { get; init; }
		/// <summary>
		/// JSON formated feedback message.
		/// </summary>
		[JsonPropertyName("message_json")]
		public string? MessageJson { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (ItemId is not null)
			{
				writer.WritePropertyName("item_id"u8);
				writer.WriteNumberValue(ItemId.Value);
			}
			if (IsPositive is not null)
			{
				writer.WritePropertyName("is_positive"u8);
				writer.WriteBooleanValue(IsPositive.Value);
			}
			if (Message is not null)
			{
				writer.WritePropertyName("message"u8);
				writer.WriteStringValue(Message);
			}
			if (MessageHtml is not null)
			{
				writer.WritePropertyName("message_html"u8);
				writer.WriteStringValue(MessageHtml);
			}
			if (MessageJson is not null)
			{
				writer.WritePropertyName("message_json"u8);
				writer.WriteStringValue(MessageJson);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record FeedbackCreateResponse(
		[property: JsonPropertyName("feedback")] FeedbackModel Feedback,
		[property: JsonPropertyName("counts")] FeedbackCountsModel Counts,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackModel v0 = null!;
			FeedbackCountsModel v1 = null!;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("feedback"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("counts"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = FeedbackCountsModel.ReadFromReader(ref reader);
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
			return new FeedbackCreateResponse(v0, v1, v2);
		}
	}

	public sealed record FeedbackGetParams
	{
		/// <summary>
		/// Translate the message into selected language.
		/// </summary>
		[JsonPropertyName("language_id")]
		public LanguageId? LanguageId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (LanguageId is not null)
			{
				writer.WritePropertyName("language_id"u8);
				writer.WriteNumberValue((long)LanguageId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record FeedbackGetResponse(
		[property: JsonPropertyName("feedback")] FeedbackModel Feedback,
		[property: JsonPropertyName("can_view_deleted")] bool? CanViewDeleted,
		[property: JsonPropertyName("translated_to")] long? TranslatedTo,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackModel v0 = null!;
			bool? v1 = default;
			long? v2 = default;
			Resp_SystemInfo? v3 = default;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("feedback"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("can_view_deleted"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader);
				}
				else if (reader.ValueTextEquals("translated_to"u8))
				{
					reader.Read();
					v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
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
			return new FeedbackGetResponse(v0, v1, v2, v3);
		}
	}

	public sealed record FeedbackEditBody
	{
		/// <summary>
		/// Is the rating positive?
		/// </summary>
		[JsonPropertyName("is_positive")]
		public bool? IsPositive { get; init; }
		/// <summary>
		/// Feedback message.
		/// </summary>
		[JsonPropertyName("message")]
		public string? Message { get; init; }
		/// <summary>
		/// HTML formated feedback message.
		/// </summary>
		[JsonPropertyName("message_html")]
		public string? MessageHtml { get; init; }
		/// <summary>
		/// JSON formated feedback message.
		/// </summary>
		[JsonPropertyName("message_json")]
		public string? MessageJson { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (IsPositive is not null)
			{
				writer.WritePropertyName("is_positive"u8);
				writer.WriteBooleanValue(IsPositive.Value);
			}
			if (Message is not null)
			{
				writer.WritePropertyName("message"u8);
				writer.WriteStringValue(Message);
			}
			if (MessageHtml is not null)
			{
				writer.WritePropertyName("message_html"u8);
				writer.WriteStringValue(MessageHtml);
			}
			if (MessageJson is not null)
			{
				writer.WritePropertyName("message_json"u8);
				writer.WriteStringValue(MessageJson);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record FeedbackEditResponse(
		[property: JsonPropertyName("feedback")] FeedbackModel Feedback,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackEditResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackEditResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("feedback"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackModel.ReadFromReader(ref reader);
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
			return new FeedbackEditResponse(v0, v1);
		}
	}

	public sealed record FeedbackDeleteBody
	{
		/// <summary>
		/// Delete reason.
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

	public sealed record FeedbackDeleteResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("feedback")] FeedbackModel? Feedback,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			FeedbackModel? v1 = default;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("status"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("feedback"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = FeedbackModel.ReadFromReader(ref reader);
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
			return new FeedbackDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record FeedbackRestoreResponse(
		[property: JsonPropertyName("feedback")] FeedbackModel Feedback,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackRestoreResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackRestoreResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("feedback"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackModel.ReadFromReader(ref reader);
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
			return new FeedbackRestoreResponse(v0, v1);
		}
	}

	public sealed record FeedbackReportBody
	{
		/// <summary>
		/// Reason for reporting the feedback.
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

	public sealed record FeedbackReportResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackReportResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackReportResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new FeedbackReportResponse(v0, v1, v2);
		}
	}

	public sealed record FeedbackCommentsListParams
	{
		/// <summary>
		/// Return only comments posted before this date (unix timestamp).
		/// </summary>
		[JsonPropertyName("before_date")]
		public long? BeforeDate { get; init; }
		/// <summary>
		/// Return only comments with ID less than this comment ID.
		/// </summary>
		[JsonPropertyName("before_comment")]
		public long? BeforeComment { get; init; }
		/// <summary>
		/// Number of comments to return.
		/// <para/>
		/// Default: <c>20</c>
		/// </summary>
		[JsonPropertyName("limit")]
		public long? Limit { get; init; } = 20;

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (BeforeDate is not null)
			{
				writer.WritePropertyName("before_date"u8);
				writer.WriteNumberValue(BeforeDate.Value);
			}
			if (BeforeComment is not null)
			{
				writer.WritePropertyName("before_comment"u8);
				writer.WriteNumberValue(BeforeComment.Value);
			}
			if (Limit is not null)
			{
				writer.WritePropertyName("limit"u8);
				writer.WriteNumberValue(Limit.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record FeedbackCommentsListResponse(
		[property: JsonPropertyName("comments")] List<FeedbackCommentModel> Comments,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCommentsListResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCommentsListResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			List<FeedbackCommentModel> v0 = null!;
			Resp_SystemInfo? v1 = default;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comments"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<FeedbackCommentModel>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							FeedbackCommentModel __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = FeedbackCommentModel.ReadFromReader(ref reader);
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
			return new FeedbackCommentsListResponse(v0, v1);
		}
	}

	public sealed record FeedbackCommentsCreateBody
	{
		/// <summary>
		/// Comment message.
		/// </summary>
		[JsonPropertyName("message")]
		public string? Message { get; init; }
		/// <summary>
		/// HTML formated message.
		/// </summary>
		[JsonPropertyName("message_html")]
		public string? MessageHtml { get; init; }
		/// <summary>
		/// JSON formated message.
		/// </summary>
		[JsonPropertyName("message_json")]
		public string? MessageJson { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Message is not null)
			{
				writer.WritePropertyName("message"u8);
				writer.WriteStringValue(Message);
			}
			if (MessageHtml is not null)
			{
				writer.WritePropertyName("message_html"u8);
				writer.WriteStringValue(MessageHtml);
			}
			if (MessageJson is not null)
			{
				writer.WritePropertyName("message_json"u8);
				writer.WriteStringValue(MessageJson);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record FeedbackCommentsCreateResponse(
		[property: JsonPropertyName("comment")] FeedbackCommentModel Comment,
		[property: JsonPropertyName("feedback")] FeedbackModel Feedback,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCommentsCreateResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCommentsCreateResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackCommentModel v0 = null!;
			FeedbackModel v1 = null!;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackCommentModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("feedback"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = FeedbackModel.ReadFromReader(ref reader);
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
			return new FeedbackCommentsCreateResponse(v0, v1, v2);
		}
	}

	public sealed record FeedbackCommentsGetParams
	{
		/// <summary>
		/// Translate the message into selected language.
		/// </summary>
		[JsonPropertyName("language_id")]
		public LanguageId? LanguageId { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (LanguageId is not null)
			{
				writer.WritePropertyName("language_id"u8);
				writer.WriteNumberValue((long)LanguageId.Value);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record FeedbackCommentsGetResponse(
		[property: JsonPropertyName("comment")] FeedbackCommentModel Comment,
		[property: JsonPropertyName("translated_to")] long? TranslatedTo,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo? SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCommentsGetResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCommentsGetResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackCommentModel v0 = null!;
			long? v1 = default;
			Resp_SystemInfo? v2 = default;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackCommentModel.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("translated_to"u8))
				{
					reader.Read();
					v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader);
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
			return new FeedbackCommentsGetResponse(v0, v1, v2);
		}
	}

	public sealed record FeedbackCommentsEditBody
	{
		/// <summary>
		/// Comment message.
		/// </summary>
		[JsonPropertyName("message")]
		public string? Message { get; init; }
		/// <summary>
		/// HTML formated message.
		/// </summary>
		[JsonPropertyName("message_html")]
		public string? MessageHtml { get; init; }
		/// <summary>
		/// JSON formated message.
		/// </summary>
		[JsonPropertyName("message_json")]
		public string? MessageJson { get; init; }

		/// <summary>Serialize directly via Utf8JsonWriter, no JsonSerializer, no reflection.</summary>
		public void WriteTo(Utf8JsonWriter writer)
		{
			writer.WriteStartObject();
			if (Message is not null)
			{
				writer.WritePropertyName("message"u8);
				writer.WriteStringValue(Message);
			}
			if (MessageHtml is not null)
			{
				writer.WritePropertyName("message_html"u8);
				writer.WriteStringValue(MessageHtml);
			}
			if (MessageJson is not null)
			{
				writer.WritePropertyName("message_json"u8);
				writer.WriteStringValue(MessageJson);
			}
			writer.WriteEndObject();
		}
	}

	public sealed record FeedbackCommentsEditResponse(
		[property: JsonPropertyName("comment")] FeedbackCommentModel Comment,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCommentsEditResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCommentsEditResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackCommentModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackCommentModel.ReadFromReader(ref reader);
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
			return new FeedbackCommentsEditResponse(v0, v1);
		}
	}

	public sealed record FeedbackCommentsDeleteBody
	{
		/// <summary>
		/// Delete reason.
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

	public sealed record FeedbackCommentsDeleteResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("comment")] FeedbackCommentModel? Comment,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCommentsDeleteResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCommentsDeleteResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			string v0 = null!;
			FeedbackCommentModel? v1 = default;
			Resp_SystemInfo v2 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("status"u8))
				{
					reader.Read();
					v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
				}
				else if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v1 = FeedbackCommentModel.ReadFromReader(ref reader);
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
			return new FeedbackCommentsDeleteResponse(v0, v1, v2);
		}
	}

	public sealed record FeedbackCommentsRestoreResponse(
		[property: JsonPropertyName("comment")] FeedbackCommentModel Comment,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCommentsRestoreResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCommentsRestoreResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			FeedbackCommentModel v0 = null!;
			Resp_SystemInfo v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("comment"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = FeedbackCommentModel.ReadFromReader(ref reader);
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
			return new FeedbackCommentsRestoreResponse(v0, v1);
		}
	}

	public sealed record FeedbackCommentsReportBody
	{
		/// <summary>
		/// Reason for reporting the comment.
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

	public sealed record FeedbackCommentsReportResponse(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("message")] string Message,
		[property: JsonPropertyName("system_info")] Resp_SystemInfo SystemInfo
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static FeedbackCommentsReportResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static FeedbackCommentsReportResponse ReadFromReader(ref Utf8JsonReader reader)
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
			return new FeedbackCommentsReportResponse(v0, v1, v2);
		}
	}

}
