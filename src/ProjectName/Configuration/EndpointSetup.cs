using ProjectName.Endpoints;
using Terp.Hosting;

namespace ProjectName.Configuration;

public sealed class EndpointSetup : ISetup<WebApplication>
{
    public void Setup(WebApplication app, SetupContext context) => app.MapStatusApi();
}
