namespace ProjectName.Endpoints;

public static class StatusApiEndpoints
{
    public static void MapStatusApi(this WebApplication app)
    {
        var group = app.MapGroup("/api/status");

        group.MapGet("/", () => Results.Text("ProjectName is running"));
    }
}
