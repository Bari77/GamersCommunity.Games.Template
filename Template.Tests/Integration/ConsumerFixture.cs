using GamersCommunity.Core.Tests;
using Template.Database.Context;

namespace Template.Tests.Integration;

public sealed class ConsumerFixture() : ConsumerFixture<TemplateDbContext>(Consumer.Program.Main);
