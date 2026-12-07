using System.Net;

namespace DemoZoo.Net.Tests;

/// <summary>
/// Tests <see cref="DemozooClient"/> against canned API responses.
/// </summary>
public sealed class DemozooClientTests
{
    /******************************************************************************************
     * FIELDS
     * ***************************************************************************************/
    const string Api = "https://demozoo.org/api/v1/";

    /******************************************************************************************
     * METHODS
     * ***************************************************************************************/
    [Fact]
    public async Task GetProduction_SendsApiKeyHeader()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture($"{Api}productions/401699/?format=json", "production-401699.json");

        await handler.CreateClient(" secret \n").GetProductionAsync(401699);

        var authorization = handler.Requests.Single().Headers.Authorization!;
        authorization.Scheme.ShouldBe("Api-Key");
        authorization.Parameter.ShouldBe("secret");
    }

    [Fact]
    public async Task GetProduction_MapsCreditsPlacingsLinksAndTags()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture($"{Api}productions/401699/?format=json", "production-401699.json");

        var production = (await handler.CreateClient().GetProductionAsync(401699)).ShouldNotBeNull();

        production.Title.ShouldBe("Raster Magic");
        production.ReleaseDate.ShouldBe("2026-12-05");
        production.Credits.Count.ShouldBe(4);
        production.Credits[0].Nick.Name.ShouldBe("Opus 5.5");
        production.Credits[0].Category.ShouldBe("Code");
        production.Credits.ShouldContain(c => c.Role == "Concept, Prompt");
        production.Tags.ShouldContain("ai-oneshot");
        production.ExternalLinks.ShouldContain(l => l.LinkClass == "PouetProduction");
        production.DownloadLinks.Count.ShouldBe(2);
        production.Screenshots[0].ThumbnailUrl.ShouldNotBeNull();
    }

    [Fact]
    public async Task GetProduction_KeepsEmptyRankingAsText()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture($"{Api}productions/401699/?format=json", "production-401699.json");

        var placing = (await handler.CreateClient().GetProductionAsync(401699))!.CompetitionPlacings.Single();

        placing.Position.ShouldBe(9);
        placing.Ranking.ShouldBe("");
        placing.Competition.Name.ShouldBe("AI Showcase");
        placing.Competition.Party!.Name.ShouldBe("Inércia 2026");
    }

    [Fact]
    public async Task GetProduction_ReturnsNullForUnknownId()
    {
        var handler = new FakeDemozooHandler().WithResponse($"{Api}productions/1/?format=json",
            HttpStatusCode.NotFound, """{"detail":"No Production matches the given query."}""");

        (await handler.CreateClient().GetProductionAsync(1)).ShouldBeNull();
    }

    [Fact]
    public async Task Search_ThrowsWithDetailWhenForbidden()
    {
        var handler = new FakeDemozooHandler().WithResponse($"{Api}releasers/?format=json&name=x",
            HttpStatusCode.Forbidden, """{"detail":"Authentication credentials were not provided."}""");

        var error = await Should.ThrowAsync<DemozooApiException>(
            () => handler.CreateClient(null).SearchReleasersAsync("x"));

        error.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        error.Detail.ShouldBe("Authentication credentials were not provided.");
        handler.Requests.Single().Headers.Authorization.ShouldBeNull();
    }

    [Fact]
    public async Task SearchProductions_BuildsQueryFromSetFiltersOnly()
    {
        var url = $"{Api}productions/?format=json&title=Second%20Reality&platform=4&author=50750"
                  + "&ordering=-release_date_date&page=2";
        var handler = new FakeDemozooHandler().WithFixture(url, "productions-search.json");
        var query = new ProductionQuery
        {
            Title = "Second Reality", Platform = 4, Author = 50750, Ordering = "-release_date_date", Page = 2
        };

        var page = await handler.CreateClient().SearchProductionsAsync(query);

        page.Count.ShouldBe(7);
        page.Results.Count.ShouldBe(3);
        page.Results[0].ReleaseDate.ShouldBe("2015-11");
    }

    [Fact]
    public async Task SearchReleasers_FormatsBooleanFilterInLowerCase()
    {
        var handler = new FakeDemozooHandler().WithFixture(
            $"{Api}releasers/?format=json&name=Future%20Crew&is_group=true", "releasers-search.json");

        var page = await handler.CreateClient().SearchReleasersAsync("Future Crew", isGroup: true);

        page.Results[0].Id.ShouldBe(50750);
        page.Results[0].IsGroup.ShouldBe(true);
    }

    [Fact]
    public async Task GetReleaser_MapsNicksAndMembers()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture($"{Api}releasers/50750/?format=json", "releaser-50750.json");

        var releaser = (await handler.CreateClient().GetReleaserAsync(50750)).ShouldNotBeNull();

        releaser.IsGroup.ShouldBe(true);
        releaser.Nicks[0].IsPrimaryNick.ShouldBe(true);
        releaser.Members[0].Member.Name.ShouldBe("EGR General Programming");
        releaser.Members[0].Member.IsGroup.ShouldBeNull();
        releaser.Members[0].IsCurrent.ShouldBeTrue();
    }

    [Fact]
    public async Task GetReleaserProductions_ReadsUnpagedArray()
    {
        var handler = new FakeDemozooHandler().WithFixture(
            $"{Api}releasers/50750/productions/?format=json&ordering=-release_date_date",
            "releaser-productions.json");

        var productions = await handler.CreateClient().GetReleaserProductionsAsync(50750, "-release_date_date");

        productions.Count.ShouldBe(1);
        productions[0].ReleaseDate.ShouldBe("1988");
    }

    [Fact]
    public async Task GetParty_MapsSeriesAndCompetitionResults()
    {
        var handler = new FakeDemozooHandler().WithFixture($"{Api}parties/4569/?format=json", "party-4569.json");

        var party = (await handler.CreateClient().GetPartyAsync(4569)).ShouldNotBeNull();

        party.PartySeries!.Name.ShouldBe("Revision");
        party.Latitude.ShouldNotBeNull();
        party.Competitions[0].Name.ShouldBe("256 Byte Intro");
        party.Competitions[0].Platform!.Name.ShouldBe("MS-Dos");
        party.Competitions[0].Results[0].Ranking.ShouldBe("1");
        party.Competitions[0].Results[0].Production.Title.ShouldBe("GAIA - Poetry Of Life");
    }

    [Fact]
    public async Task GetPartySeries_MapsParties()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture($"{Api}party_series/10/?format=json", "party-series-10.json");

        var series = (await handler.CreateClient().GetPartySeriesAsync(10)).ShouldNotBeNull();

        series.Parties.Count.ShouldBe(3);
        series.Parties[0].Name.ShouldBe("Revision 2011");
    }

    [Fact]
    public async Task GetPlatforms_FollowsNextPages()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture($"{Api}platforms/?format=json", "platforms-page1.json")
            .WithFixture($"{Api}platforms/?format=json&page=2", "platforms-page2.json");

        var platforms = await handler.CreateClient().GetPlatformsAsync();

        platforms.Count.ShouldBe(3);
        handler.Requests.Count.ShouldBe(2);
    }

    [Fact]
    public async Task LiveSearch_ParsesIdsAndAbsoluteUrls()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture("https://demozoo.org/search/live/?q=second%20reality&category=music", "live-search.json");

        var hits = await handler.CreateClient(null).LiveSearchAsync("second reality", "music");

        hits.Count.ShouldBe(10);
        hits[0].ShouldBe(new LiveSearchResult("production", 201063, "Second Reality AY - Gemba Boys",
            "https://demozoo.org/productions/201063/", "https://media.demozoo.org/screens/t/a1/c5/de94.182166.jpg"));
        hits.ShouldContain(h => h.Type == "bbs" && h.Id == 14291);
    }

    [Fact]
    public async Task Requests_CarryLibraryUserAgent()
    {
        var handler = new FakeDemozooHandler()
            .WithFixture("https://demozoo.org/search/live/?q=x", "live-search.json");

        await handler.CreateClient(null).LiveSearchAsync("x");

        handler.Requests.Single().Headers.UserAgent.ToString().ShouldStartWith("DemoZoo.Net/");
    }
}
