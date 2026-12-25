using System.Text;
using System.Text.Json;
using FluentAssertions;
using Lolzteam.Api.Generated.Market;
using Lolzteam.Api.Runtime;
using Xunit;

namespace Lolzteam.Api.Tests.Unit;

/// <summary>
/// A scalar of another type than the schema says must read as missing instead of throwing, or one odd
/// field of one account loses the whole search page.
/// </summary>
public sealed class ScalarMismatchDeserializationTests
{
    [Theory]
    [InlineData("null", 0)]
    [InlineData("\"12\"", 0)]
    [InlineData("""{"a":[1,{"b":2}]}""", 0)]
    [InlineData("[1,2]", 0)]
    [InlineData("12.9", 12)]
    [InlineData("12", 12)]
    public void Required_integer_never_fails_the_page(string value, long expected)
    {
        var page = Read($$"""{"items":[{"view_count":{{value}},"item_id":7}],"hasNextPage":true}""");

        page.Items.Should().ContainSingle().Which.ItemId.Should().Be(7);
        page.Items[0].ViewCount.Should().Be(expected);
        page.HasNextPage.Should().BeTrue();
    }

    [Theory]
    [InlineData("false")]
    [InlineData("null")]
    [InlineData("""{"title":"inner"}""")]
    public void Required_string_never_fails_the_page(string value)
    {
        var page = Read($$"""{"items":[{"title":{{value}},"item_id":7}],"hasNextPage":true}""");

        page.Items[0].Title.Should().BeNull();
        page.Items[0].ItemId.Should().Be(7);
        page.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void Required_boolean_and_number_never_fail_the_page()
    {
        var page = Read("""{"items":[{"price":null,"item_id":7}],"hasNextPage":null,"perPage":40}""");

        page.Items[0].Price.Should().Be(0);
        page.Items[0].ItemId.Should().Be(7);
        page.HasNextPage.Should().BeFalse();
        page.PerPage.Should().Be(40);
    }

    [Fact]
    public void StringOrLong_skips_an_object_as_a_whole()
    {
        var reader = new Utf8JsonReader("""{"id":{"id":1},"next":2}"""u8);
        reader.Read();
        reader.Read();
        reader.Read();

        StringOrLong.ReadFrom(ref reader).Should().Be(default(StringOrLong));

        reader.Read();
        reader.GetString().Should().Be("next");
    }

    private static CategoryApiTypes.CategorySteamResponse Read(string json)
    {
        return CategoryApiTypes.CategorySteamResponse.ReadFrom(Encoding.UTF8.GetBytes(json).AsMemory());
    }
}
