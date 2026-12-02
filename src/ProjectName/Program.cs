using ProjectName.Configuration;
using Terp.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Setups()
    .Add<CoreSetup>()
    .Add<AkkaSetup>();

var app = builder.Build();

app.Setups().Add<EndpointSetup>();

await app.RunAsync().ConfigureAwait(false);
