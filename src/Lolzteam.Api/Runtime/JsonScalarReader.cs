using System.Text.Json;

namespace Lolzteam.Api.Runtime;

/// <summary>
/// Reads scalar response values for the generated <c>ReadFromReader</c> methods.
/// The API sends values its schema does not mention: <c>null</c> in required numbers, fractions in
/// integers, <c>false</c> for a missing string. A value of another type is skipped and read as
/// <see langword="null"/>, like a missing key, so one odd field cannot fail the whole response.
/// </summary>
internal static class JsonScalarReader
{
    /// <summary>Read an integer. A fractional number loses its fraction.</summary>
    public static long? ReadInt64(ref Utf8JsonReader reader)
    {
        if (reader.TokenType == JsonTokenType.Number)
            return reader.TryGetInt64(out var value) ? value : (long)reader.GetDouble();

        reader.Skip();
        return null;
    }

    /// <summary>Read a floating-point number.</summary>
    public static double? ReadDouble(ref Utf8JsonReader reader)
    {
        if (reader.TokenType == JsonTokenType.Number)
            return reader.GetDouble();

        reader.Skip();
        return null;
    }

    /// <summary>Read a boolean.</summary>
    public static bool? ReadBoolean(ref Utf8JsonReader reader)
    {
        if (reader.TokenType is JsonTokenType.True or JsonTokenType.False)
            return reader.GetBoolean();

        reader.Skip();
        return null;
    }

    /// <summary>Read a string.</summary>
    public static string? ReadString(ref Utf8JsonReader reader)
    {
        if (reader.TokenType == JsonTokenType.String)
            return reader.GetString();

        reader.Skip();
        return null;
    }
}
