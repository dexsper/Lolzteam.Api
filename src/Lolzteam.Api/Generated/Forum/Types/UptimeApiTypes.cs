// Auto-generated. Do not edit manually.
#nullable enable
#pragma warning disable CS1591, CA1707

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lolzteam.Api.Generated.Forum;

public static class UptimeApiTypes
{
	public sealed record UptimeInfoResponse(
		[property: JsonPropertyName("config")] UptimeInfoResponseConfig Config,
		[property: JsonPropertyName("incidents")] List<UptimeInfoResponseIncidents>? Incidents,
		[property: JsonPropertyName("publicGroupList")] List<UptimeInfoResponsePublicGroupList> PublicGroupList,
		[property: JsonPropertyName("maintenanceList")] List<UptimeInfoResponseMaintenanceList>? MaintenanceList
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static UptimeInfoResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static UptimeInfoResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			UptimeInfoResponseConfig v0 = null!;
			List<UptimeInfoResponseIncidents>? v1 = default;
			List<UptimeInfoResponsePublicGroupList> v2 = null!;
			List<UptimeInfoResponseMaintenanceList>? v3 = default;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("config"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						v0 = UptimeInfoResponseConfig.ReadFromReader(ref reader);
					}
					else
					{
						reader.Skip();
					}
				}
				else if (reader.ValueTextEquals("incidents"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<UptimeInfoResponseIncidents>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							UptimeInfoResponseIncidents __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = UptimeInfoResponseIncidents.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("publicGroupList"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<UptimeInfoResponsePublicGroupList>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							UptimeInfoResponsePublicGroupList __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = UptimeInfoResponsePublicGroupList.ReadFromReader(ref reader);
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
				else if (reader.ValueTextEquals("maintenanceList"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartArray)
					{
						var __lst = new List<UptimeInfoResponseMaintenanceList>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
						{
							UptimeInfoResponseMaintenanceList __item = null!;
							if (reader.TokenType == JsonTokenType.StartObject)
							{
								__item = UptimeInfoResponseMaintenanceList.ReadFromReader(ref reader);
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
			return new UptimeInfoResponse(v0, v1, v2, v3);
		}
	}

public sealed record UptimeInfoResponseConfig(
	[property: JsonPropertyName("slug")] string Slug,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("description")] string Description,
	[property: JsonPropertyName("icon")] string Icon,
	[property: JsonPropertyName("autoRefreshInterval")] long AutoRefreshInterval,
	[property: JsonPropertyName("theme")] string Theme,
	[property: JsonPropertyName("published")] bool Published,
	[property: JsonPropertyName("showTags")] bool ShowTags,
	[property: JsonPropertyName("customCSS")] string CustomCSS,
	[property: JsonPropertyName("footerText")] string FooterText,
	[property: JsonPropertyName("showPoweredBy")] bool ShowPoweredBy,
	[property: JsonPropertyName("analyticsId")] long AnalyticsId,
	[property: JsonPropertyName("analyticsScriptUrl")] string AnalyticsScriptUrl,
	[property: JsonPropertyName("analyticsType")] string AnalyticsType,
	[property: JsonPropertyName("showCertificateExpiry")] bool ShowCertificateExpiry,
	[property: JsonPropertyName("showOnlyLastHeartbeat")] bool ShowOnlyLastHeartbeat,
	[property: JsonPropertyName("rssTitle")] string RssTitle
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static UptimeInfoResponseConfig ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static UptimeInfoResponseConfig ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		long v4 = default;
		string v5 = null!;
		bool v6 = default;
		bool v7 = default;
		string v8 = null!;
		string v9 = null!;
		bool v10 = default;
		long v11 = default;
		string v12 = null!;
		string v13 = null!;
		bool v14 = default;
		bool v15 = default;
		string v16 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("slug"u8))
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
			else if (reader.ValueTextEquals("icon"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("autoRefreshInterval"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("theme"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("published"u8))
			{
				reader.Read();
				v6 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("showTags"u8))
			{
				reader.Read();
				v7 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("customCSS"u8))
			{
				reader.Read();
				v8 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("footerText"u8))
			{
				reader.Read();
				v9 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("showPoweredBy"u8))
			{
				reader.Read();
				v10 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("analyticsId"u8))
			{
				reader.Read();
				v11 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("analyticsScriptUrl"u8))
			{
				reader.Read();
				v12 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("analyticsType"u8))
			{
				reader.Read();
				v13 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("showCertificateExpiry"u8))
			{
				reader.Read();
				v14 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("showOnlyLastHeartbeat"u8))
			{
				reader.Read();
				v15 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("rssTitle"u8))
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
		return new UptimeInfoResponseConfig(v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16);
	}
}

public sealed record UptimeInfoResponseIncidents(
	[property: JsonPropertyName("id")] long Id,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("content")] string Content,
	[property: JsonPropertyName("style")] string Style,
	[property: JsonPropertyName("createdDate")] string CreatedDate,
	[property: JsonPropertyName("lastUpdatedDate")] string LastUpdatedDate,
	[property: JsonPropertyName("pin")] bool Pin
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static UptimeInfoResponseIncidents ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static UptimeInfoResponseIncidents ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		string v4 = null!;
		string v5 = null!;
		bool v6 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("title"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("content"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("style"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("createdDate"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("lastUpdatedDate"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("pin"u8))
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
		return new UptimeInfoResponseIncidents(v0, v1, v2, v3, v4, v5, v6);
	}
}

public sealed record UptimeInfoResponsePublicGroupListMonitorList(
	[property: JsonPropertyName("id")] long Id,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("sendUrl")] long SendUrl,
	[property: JsonPropertyName("type")] string Type
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static UptimeInfoResponsePublicGroupListMonitorList ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static UptimeInfoResponsePublicGroupListMonitorList ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		long v2 = default;
		string v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("name"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("sendUrl"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("type"u8))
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
		return new UptimeInfoResponsePublicGroupListMonitorList(v0, v1, v2, v3);
	}
}

public sealed record UptimeInfoResponsePublicGroupList(
	[property: JsonPropertyName("id")] long Id,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("weight")] long Weight,
	[property: JsonPropertyName("monitorList")] List<UptimeInfoResponsePublicGroupListMonitorList> MonitorList
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static UptimeInfoResponsePublicGroupList ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static UptimeInfoResponsePublicGroupList ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		long v2 = default;
		List<UptimeInfoResponsePublicGroupListMonitorList> v3 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("name"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("weight"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("monitorList"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<UptimeInfoResponsePublicGroupListMonitorList>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						UptimeInfoResponsePublicGroupListMonitorList __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = UptimeInfoResponsePublicGroupListMonitorList.ReadFromReader(ref reader);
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
		return new UptimeInfoResponsePublicGroupList(v0, v1, v2, v3);
	}
}

public sealed record UptimeInfoResponseMaintenanceListTimeslotList(
	[property: JsonPropertyName("startDate")] string StartDate,
	[property: JsonPropertyName("endDate")] string EndDate
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static UptimeInfoResponseMaintenanceListTimeslotList ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static UptimeInfoResponseMaintenanceListTimeslotList ReadFromReader(ref Utf8JsonReader reader)
	{
		string v0 = null!;
		string v1 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("startDate"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("endDate"u8))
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
		return new UptimeInfoResponseMaintenanceListTimeslotList(v0, v1);
	}
}

public sealed record UptimeInfoResponseMaintenanceList(
	[property: JsonPropertyName("id")] long Id,
	[property: JsonPropertyName("title")] string Title,
	[property: JsonPropertyName("description")] string Description,
	[property: JsonPropertyName("strategy")] string Strategy,
	[property: JsonPropertyName("active")] bool Active,
	[property: JsonPropertyName("status")] string Status,
	[property: JsonPropertyName("timeslotList")] List<UptimeInfoResponseMaintenanceListTimeslotList> TimeslotList
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static UptimeInfoResponseMaintenanceList ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static UptimeInfoResponseMaintenanceList ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		string v3 = null!;
		bool v4 = default;
		string v5 = null!;
		List<UptimeInfoResponseMaintenanceListTimeslotList> v6 = null!;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("id"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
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
			else if (reader.ValueTextEquals("strategy"u8))
			{
				reader.Read();
				v3 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("active"u8))
			{
				reader.Read();
				v4 = Lolzteam.Api.Runtime.JsonScalarReader.ReadBoolean(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("status"u8))
			{
				reader.Read();
				v5 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("timeslotList"u8))
			{
				reader.Read();
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					var __lst = new List<UptimeInfoResponseMaintenanceListTimeslotList>();
					while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
					{
						UptimeInfoResponseMaintenanceListTimeslotList __item = null!;
						if (reader.TokenType == JsonTokenType.StartObject)
						{
							__item = UptimeInfoResponseMaintenanceListTimeslotList.ReadFromReader(ref reader);
						}
						else
						{
							reader.Skip();
						}
						__lst.Add(__item);
					}
					v6 = __lst;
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
		return new UptimeInfoResponseMaintenanceList(v0, v1, v2, v3, v4, v5, v6);
	}
}

	public sealed record UptimeHeartbeatResponse(
		[property: JsonPropertyName("heartbeatList")] Dictionary<string, List<UptimeHeartbeatResponseHeartbeatList>> HeartbeatList,
		[property: JsonPropertyName("uptimeList")] Dictionary<string, double> UptimeList
	)
	{

		/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
		public static UptimeHeartbeatResponse ReadFrom(ReadOnlyMemory<byte> json)
		{
			var reader = new Utf8JsonReader(json.Span);
			reader.Read(); // advance to StartObject
			return ReadFromReader(ref reader);
		}

		internal static UptimeHeartbeatResponse ReadFromReader(ref Utf8JsonReader reader)
		{
			Dictionary<string, List<UptimeHeartbeatResponseHeartbeatList>> v0 = null!;
			Dictionary<string, double> v1 = null!;
			while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
			{
				if (reader.TokenType != JsonTokenType.PropertyName) continue;

				if (reader.ValueTextEquals("heartbeatList"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						var __dict = new Dictionary<string, List<UptimeHeartbeatResponseHeartbeatList>>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
						{
							if (reader.TokenType != JsonTokenType.PropertyName) continue;
							var __key = reader.GetString()!;
							reader.Read();
							var __val = new List<UptimeHeartbeatResponseHeartbeatList>();
							if (reader.TokenType == JsonTokenType.StartArray)
							{
								while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
								{
									UptimeHeartbeatResponseHeartbeatList __item1 = null!;
									if (reader.TokenType == JsonTokenType.StartObject)
									{
										__item1 = UptimeHeartbeatResponseHeartbeatList.ReadFromReader(ref reader);
									}
									else
									{
										reader.Skip();
									}
									__val.Add(__item1);
								}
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
				else if (reader.ValueTextEquals("uptimeList"u8))
				{
					reader.Read();
					if (reader.TokenType == JsonTokenType.StartObject)
					{
						var __dict = new Dictionary<string, double>();
						while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
						{
							if (reader.TokenType != JsonTokenType.PropertyName) continue;
							var __key = reader.GetString()!;
							reader.Read();
							var __val = Lolzteam.Api.Runtime.JsonScalarReader.ReadDouble(ref reader).GetValueOrDefault();
							__dict[__key] = __val;
						}
						v1 = __dict;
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
			return new UptimeHeartbeatResponse(v0, v1);
		}
	}

public sealed record UptimeHeartbeatResponseHeartbeatList(
	[property: JsonPropertyName("status")] long Status,
	[property: JsonPropertyName("time")] string Time,
	[property: JsonPropertyName("msg")] string Msg,
	[property: JsonPropertyName("ping")] double Ping
)
{

	/// <summary>Deserialize from raw UTF-8 JSON bytes — no JsonDocument, no reflection.</summary>
	public static UptimeHeartbeatResponseHeartbeatList ReadFrom(ReadOnlyMemory<byte> json)
	{
		var reader = new Utf8JsonReader(json.Span);
		reader.Read(); // advance to StartObject
		return ReadFromReader(ref reader);
	}

	internal static UptimeHeartbeatResponseHeartbeatList ReadFromReader(ref Utf8JsonReader reader)
	{
		long v0 = default;
		string v1 = null!;
		string v2 = null!;
		double v3 = default;
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.TokenType != JsonTokenType.PropertyName) continue;

			if (reader.ValueTextEquals("status"u8))
			{
				reader.Read();
				v0 = Lolzteam.Api.Runtime.JsonScalarReader.ReadInt64(ref reader).GetValueOrDefault();
			}
			else if (reader.ValueTextEquals("time"u8))
			{
				reader.Read();
				v1 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("msg"u8))
			{
				reader.Read();
				v2 = Lolzteam.Api.Runtime.JsonScalarReader.ReadString(ref reader)!;
			}
			else if (reader.ValueTextEquals("ping"u8))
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
		return new UptimeHeartbeatResponseHeartbeatList(v0, v1, v2, v3);
	}
}

}
