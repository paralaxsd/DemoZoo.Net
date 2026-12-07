namespace DemoZoo.Net.Tests;

/// <summary>
/// A fact that runs only when <c>DEMOZOO_API_KEY</c> is set, so CI without a key skips it.
/// </summary>
sealed class LiveApiFactAttribute : FactAttribute
{
    /******************************************************************************************
     * CONSTRUCTORS
     * ***************************************************************************************/
    public LiveApiFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(LiveApiTests.ApiKeyVariable)))
            Skip = $"{LiveApiTests.ApiKeyVariable} is not set.";
    }
}

/// <summary>
/// Integration tests against the real demozoo.org API.
/// </summary>
public sealed class LiveApiTests
{
    /******************************************************************************************
     * FIELDS
     * ***************************************************************************************/
    internal const string ApiKeyVariable = "DEMOZOO_API_KEY";

    /******************************************************************************************
     * METHODS
     * ***************************************************************************************/
    [LiveApiFact]
    public async Task GetProduction_ReturnsKnownProduction()
    {
        var client = DemozooClient.Create(Environment.GetEnvironmentVariable(ApiKeyVariable));

        var production = (await client.GetProductionAsync(401699)).ShouldNotBeNull();

        production.Title.ShouldBe("Raster Magic");
        production.CompetitionPlacings.ShouldNotBeEmpty();
    }

    [LiveApiFact]
    public async Task LiveSearch_WorksWithoutKey()
    {
        var hits = await DemozooClient.Create().LiveSearchAsync("second reality");

        hits.ShouldContain(h => h.Id > 0);
    }
}
