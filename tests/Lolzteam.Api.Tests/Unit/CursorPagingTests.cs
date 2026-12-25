using System.Text;
using FluentAssertions;
using Lolzteam.Api.Generated.Market;
using Xunit;

namespace Lolzteam.Api.Tests.Unit;

/// <summary>
/// The Market pages its searches by cursor: <c>nextCursor</c> of one response goes into <c>after</c>
/// of the next request, and the last page has <c>nextCursor: null</c>.
/// </summary>
public sealed class CursorPagingTests
{
    [Fact]
    public void NextCursor_is_read_from_a_page_in_the_middle()
    {
        var page = CategoryApiTypes.CategorySteamResponse.ReadFrom(
            Utf8("""{"items":[],"hasNextPage":true,"nextCursor":"eyJ2IjoyfQ==","perPage":40}""")
        );

        page.NextCursor.Should().Be("eyJ2IjoyfQ==");
        page.HasNextPage.Should().BeTrue();
        page.PerPage.Should().Be(40);
    }

    [Fact]
    public void NextCursor_is_null_on_the_last_page()
    {
        var page = CategoryApiTypes.CategorySteamResponse.ReadFrom(
            Utf8("""{"items":[],"hasNextPage":false,"nextCursor":null,"perPage":40}""")
        );

        page.NextCursor.Should().BeNull();
        page.PerPage.Should().Be(40);
    }

    private static ReadOnlyMemory<byte> Utf8(string json) => Encoding.UTF8.GetBytes(json).AsMemory();
}
