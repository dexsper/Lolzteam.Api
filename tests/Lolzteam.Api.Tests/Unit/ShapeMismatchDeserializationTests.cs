using System.Text;
using FluentAssertions;
using Lolzteam.Api.Generated.Market;
using Xunit;

namespace Lolzteam.Api.Tests.Unit;

/// <summary>
/// The API is PHP and sends an empty object as <c>[]</c>. A value whose shape differs from the schema
/// must be skipped as a whole, or the reader treats its contents as the parent's properties and loses
/// the following siblings: in a search page, whole accounts.
/// </summary>
public sealed class ShapeMismatchDeserializationTests
{
    [Fact]
    public void Steam_search_keeps_every_item_when_a_nested_object_arrives_as_an_empty_array()
    {
        var json = $$"""
        {
            "items": [
                {{SteamItem(1, """{"list":[],"total":0}""")}},
                {{SteamItem(2, """{"list":{},"total":0}""")}},
                {{SteamItem(3, """{"list":[],"total":2}""")}}
            ],
            "hasNextPage": true,
            "perPage": 40
        }
        """;

        var result = CategoryApiTypes.CategorySteamResponse.ReadFrom(Utf8(json));

        result.Items.Select(item => item.ItemId).Should().Equal(1, 2, 3);
        result.Items.Select(item => item.Title).Should().Equal("item 1", "item 2", "item 3");
        result.Items[0].SteamFullGames.List.Should().BeNull();
        result.Items[2].SteamFullGames.Total.Should().Be(2);
        result.HasNextPage.Should().BeTrue();
        result.PerPage.Should().Be(40);
    }

    [Fact]
    public void Nested_object_arriving_as_a_scalar_is_skipped()
    {
        var json = $$"""{"items":[{{SteamItem(7, "\"oops\"")}}],"hasNextPage":true}""";

        var result = CategoryApiTypes.CategorySteamResponse.ReadFrom(Utf8(json));

        result.Items.Should().ContainSingle().Which.ItemId.Should().Be(7);
        result.Items[0].SteamFullGames.Should().BeNull();
        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void List_arriving_as_an_object_is_skipped()
    {
        var json = """{"items":{"0":{"item_id":1}},"hasNextPage":true,"perPage":40}""";

        var result = CategoryApiTypes.CategorySteamResponse.ReadFrom(Utf8(json));

        result.Items.Should().BeNull();
        result.HasNextPage.Should().BeTrue();
        result.PerPage.Should().Be(40);
    }

    private static string SteamItem(long itemId, string steamFullGames)
    {
        return $$"""{"item_id":{{itemId}},"steam_full_games":{{steamFullGames}},"title":"item {{itemId}}"}""";
    }

    private static ReadOnlyMemory<byte> Utf8(string json) => Encoding.UTF8.GetBytes(json).AsMemory();
}
