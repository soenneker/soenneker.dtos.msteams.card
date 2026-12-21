using Soenneker.Tests.HostedUnit;

namespace Soenneker.Dtos.MsTeams.Card.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class MsTeamsCardTests : HostedUnitTest
{
    public MsTeamsCardTests(Host host) : base(host)
    {
    }

    [Test]
    public void DefaultListsAreIndependent()
    {
        var first = new MsTeamsCard();
        var second = new MsTeamsCard();
        if (!ReferenceEquals(first.Attachments, first.Attachments) || ReferenceEquals(first.Attachments, second.Attachments))
            throw new System.InvalidOperationException("Each instance must retain its own default list.");

        second.Attachments = first.Attachments;
        if (!ReferenceEquals(first.Attachments, second.Attachments))
            throw new System.InvalidOperationException("Replacing the list must preserve the supplied instance.");
    }

    [Test]
    public void ExplicitNullIsPreserved()
    {
        var value = System.Text.Json.JsonSerializer.Deserialize<MsTeamsCard>("""{"attachments":null}""")!;
        if (value.Attachments is not null)
            throw new System.InvalidOperationException("An explicit null should not create a list.");
    }
}
