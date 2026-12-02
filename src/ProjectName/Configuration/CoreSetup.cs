using Terp.Hosting;

namespace ProjectName.Configuration;

public sealed class CoreSetup : ISetup<IServiceCollection>
{
    public void Setup(IServiceCollection services, SetupContext context) =>
        services.AddSingleton(TimeProvider.System);
}
