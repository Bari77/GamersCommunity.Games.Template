using GamersCommunity.Core.Rabbit;
using Microsoft.Extensions.Options;
using Serilog.Core;
using Template.Consumer;
using Template.Consumer.Integration;

namespace Template.Tests.Integration;

public class GameManifestTests() : GamersCommunity.Core.Tests.GameManifestTests("Template.Front", "src/app/template.routes.ts")
{
    protected override string MicroserviceId => PlatformEventsSubscriber.MicroserviceId;

    protected override string Queue => new TemplateServiceConsumer(
        Options.Create(new RabbitMQSettings { Hostname = "", Username = "", Password = "", Timeout = 1 }),
        null!,
        Logger.None).QUEUE;
}
