using AuraDock.Tests.Common;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Tests.AppUpdates;

public sealed class UpdateSearchTests
{
    private readonly ManualClock clock = new(new DateTime(2026, 12, 23, 9, 0, 0));

    [Theory]
    [InlineData("0.1.0")]
    [InlineData("0.0.9")]
    [InlineData(null)]
    public async Task FindsNothingWhenThisIsTheNewest(string? latest) =>
        Assert.Null(await Create(latest).FindNewerAsync());

    [Fact]
    public async Task FindsANewerVersion()
    {
        var release = await Create("0.2.0").FindNewerAsync();

        Assert.Equal("0.2.0", release!.Version.ToString());
    }

    [Fact]
    public async Task KeepsTheNewerVersionAfterTheAnswerGetsOld()
    {
        var search = Create("0.2.0");
        Assert.Null(search.Newer);
        Assert.False(search.HasRecentAnswer);

        await search.FindNewerAsync();
        Assert.True(search.HasRecentAnswer);

        clock.Advance(TimeSpan.FromHours(1));
        Assert.False(search.HasRecentAnswer);
        Assert.Equal("0.2.0", search.Newer!.Version.ToString());
    }

    private UpdateSearch Create(string? latest) => new(new UpdateStub { Latest = latest }, "0.1.0", clock);
}
