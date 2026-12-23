using GamersCommunity.Core.Tests;
using Xunit;

namespace Template.Tests.Integration;

[Collection(ConsumerCollection.Name)]
public class ItemsTests(ConsumerFixture consumer)
{
    [IntegrationFact]
    public async Task List_then_get_returns_the_seeded_item()
    {
        var first = (await consumer.SendAsync("Items", "List"))[0];

        var item = await consumer.SendAsync("Items", "Get", id: first.GetProperty("id").GetInt32());

        Assert.Equal(first.GetProperty("entitled").GetString(), item.GetProperty("entitled").GetString());
    }
}
