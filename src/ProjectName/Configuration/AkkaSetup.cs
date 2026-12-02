using Akka.Hosting;
using ProjectName.Core;
using Terp.Akka.Hosting;

namespace ProjectName.Configuration;

public sealed class AkkaSetup : ActorSystemSetup
{
    protected override string ActorSystemName =>
        ActorSystemNaming.FromAssemblyName(typeof(AkkaSetup).Assembly.GetName().Name ?? "ProjectName");

    protected override void BuildSystem(AkkaConfigurationBuilder builder, IServiceProvider serviceProvider)
    {
        // Register persistence, clustering and remoting here, then declare actors via IActorRegistration.
        builder.ApplyRegistrations(serviceProvider);
    }
}
