using Microsoft.Extensions.Caching.Distributed;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "redis:6379";
    options.InstanceName = "BankApp:";
});

builder.Services.AddSingleton<IMongoClient>(
    _ => new MongoClient("mongodb://mongo:27017")
);
builder.WebHost.UseUrls("http://0.0.0.0:8080");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/balance", async (
    IDistributedCache cache,
    IMongoClient mongoClient) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();

    var cached = await cache.GetStringAsync("balance");

    if (cached != null)
    {
        sw.Stop();
        return Results.Ok(new
        {
            source = "Redis",
            elapsedMs = sw.ElapsedMilliseconds,
            data = cached
        });
    }

    // MongoDB
    var db = mongoClient.GetDatabase("bankdb");
    var col = db.GetCollection<dynamic>("accounts");

    // Simülasyon: yavaþ DB
    await Task.Delay(300);

    var balance = new
    {
        account = "TR123",
        amount = 15000
    };

    var json = System.Text.Json.JsonSerializer.Serialize(balance);

    await cache.SetStringAsync("balance", json,
        new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
        });

    sw.Stop();

    return Results.Ok(new
    {
        source = "MongoDB",
        elapsedMs = sw.ElapsedMilliseconds,
        data = balance
    });
});

app.Run();
