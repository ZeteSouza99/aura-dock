using AuraDock.UseCases.Welcome;

namespace AuraDock.Tests.Welcome;

public sealed class WelcomeOpeningTests
{
    private readonly WelcomeStub stub = new();

    [Fact]
    public void OpensAfterTheInstall()
    {
        var opening = Create("0.1.0");

        Assert.True(opening.IsDue);
        Assert.False(opening.IsAfterUpdate);
    }

    [Fact]
    public void OpensOnceForEachVersion()
    {
        Create("0.1.0").MarkSeen();
        // Opening the app again must not repeat it.
        Assert.False(Create("0.1.0").IsDue);

        var updated = Create("0.2.0");
        Assert.True(updated.IsDue);
        Assert.True(updated.IsAfterUpdate);
    }

    [Fact]
    public void StaysClosedAfterThePersonAsksNotToSeeItAgain()
    {
        var opening = Create("0.1.0");
        opening.MarkSeen();
        opening.IsHidden = true;

        Assert.False(Create("0.2.0").IsDue);
    }

    [Fact]
    public void ComesBackWhenThePersonAsksForIt()
    {
        Create("0.1.0").IsHidden = true;
        var opening = Create("0.2.0");

        opening.IsHidden = false;

        Assert.True(opening.IsDue);
    }

    private WelcomeOpening Create(string version) => new(stub, version);
}
