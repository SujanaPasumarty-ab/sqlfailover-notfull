using System.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

string? connectionString = builder.Configuration.GetConnectionString("SqlDb");

// /ping endpoint - test SQL and show which server we're connected to
app.MapGet("/ping", async () =>
{
    try
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT @@SERVERNAME AS ServerName, DB_NAME() AS DbName";
        using var reader = await cmd.ExecuteReaderAsync();

        string serverName = "unknown";
        string dbName = "unknown";

        if (await reader.ReadAsync())
        {
            serverName = reader["ServerName"]?.ToString() ?? "unknown";
            dbName = reader["DbName"]?.ToString() ?? "unknown";
        }

        return Results.Ok(new
        {
            Status = "OK",
            Message = "Query succeeded",
            ServerName = serverName,
            Database = dbName,
            TimeUtc = DateTime.UtcNow
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "SQL Connection Failed",
            detail: ex.Message,
            statusCode: 500
        );
    }
});

// /healthz endpoint - simple DB connectivity check
app.MapGet("/healthz", async () =>
{
    try
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();
        return Results.Ok(new { status = "Healthy" });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Unhealthy",
            detail: ex.Message,
            statusCode: 500
        );
    }
});

app.Run();
