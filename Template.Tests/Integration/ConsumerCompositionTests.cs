using GamersCommunity.Core.Tests;
using Template.Database.Context;
using Xunit;

namespace Template.Tests.Integration;

[Collection(ConsumerCollection.Name)]
public class ConsumerCompositionTests() : ConsumerCompositionTests<TemplateDbContext>(Consumer.Program.Main);
