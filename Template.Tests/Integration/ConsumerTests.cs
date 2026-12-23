using GamersCommunity.Core.Tests;
using Template.Database.Context;
using Xunit;

namespace Template.Tests.Integration;

[Collection(ConsumerCollection.Name)]
public class ConsumerTests(ConsumerFixture consumer) : ConsumerTests<TemplateDbContext>(consumer)
{
    // Items has no PublicId. A game whose entities have one removes this line.
    protected override (int? Id, Guid? PublicId) UnknownIds => (int.MaxValue, null);
}
