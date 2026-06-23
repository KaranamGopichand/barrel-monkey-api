using BarrelMonkeyApi.Models;
using BarrelMonkeyApi.Storage;

var builder = WebApplication.CreateBuilder(args);

// Standalone console app, self-hosted on a high, non-elevated port.
builder.WebHost.UseUrls("http://localhost:5080");

builder.Services.AddSingleton<BarrelRepository>();
builder.Services.AddSingleton<MonkeyRepository>();
builder.Services.AddHealthChecks();

var app = builder.Build();

// ---- Request logging middleware (logs every request + response status/time) ----
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    var start = DateTime.UtcNow;
    await next();
    var elapsedMs = (DateTime.UtcNow - start).TotalMilliseconds;
    logger.LogInformation(
        "{Method} {Path} -> {StatusCode} ({ElapsedMs} ms)",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode,
        elapsedMs.ToString("0.0"));
});

app.MapHealthChecks("/health");

// =====================================================================
// Barrel endpoints
// =====================================================================
app.MapGet("/barrels", (BarrelRepository repo) => Results.Ok(repo.GetAll()));

app.MapGet("/barrels/{id:guid}", (Guid id, BarrelRepository repo) =>
{
    var barrel = repo.GetById(id);
    return barrel is null ? Results.NotFound() : Results.Ok(barrel);
});

app.MapGet("/barrels/{id:guid}/monkeys", (Guid id, BarrelRepository barrelRepo, MonkeyRepository monkeyRepo) =>
{
    if (!barrelRepo.Exists(id))
    {
        return Results.NotFound();
    }

    return Results.Ok(monkeyRepo.GetByBarrelId(id));
});

app.MapPost("/barrels", (BarrelCreateDto dto, BarrelRepository repo) =>
{
    var barrel = new Barrel { Name = dto.Name, Capacity = dto.Capacity };
    repo.Add(barrel);
    return Results.Created($"/barrels/{barrel.Id}", barrel);
});

app.MapPut("/barrels/{id:guid}", (Guid id, BarrelUpdateDto dto, BarrelRepository repo) =>
{
    var updated = new Barrel { Name = dto.Name, Capacity = dto.Capacity };
    return repo.Update(id, updated) ? Results.Ok(updated) : Results.NotFound();
});

app.MapDelete("/barrels/{id:guid}", (Guid id, BarrelRepository barrelRepo, MonkeyRepository monkeyRepo) =>
{
    if (!barrelRepo.Exists(id))
    {
        return Results.NotFound();
    }

    // Assumption: deleting a barrel also removes the monkeys living in it.
    monkeyRepo.DeleteByBarrelId(id);
    barrelRepo.Delete(id);
    return Results.NoContent();
});

// =====================================================================
// Monkey endpoints
// =====================================================================
app.MapGet("/monkeys", (MonkeyRepository repo) => Results.Ok(repo.GetAll()));

app.MapGet("/monkeys/{id:guid}", (Guid id, MonkeyRepository repo) =>
{
    var monkey = repo.GetById(id);
    return monkey is null ? Results.NotFound() : Results.Ok(monkey);
});

app.MapPost("/monkeys", (MonkeyCreateDto dto, MonkeyRepository repo, BarrelRepository barrelRepo) =>
{
    if (!barrelRepo.Exists(dto.BarrelId))
    {
        return Results.BadRequest(new { error = $"Barrel '{dto.BarrelId}' does not exist." });
    }

    var monkey = new Monkey { Name = dto.Name, BarrelId = dto.BarrelId };
    repo.Add(monkey);
    return Results.Created($"/monkeys/{monkey.Id}", monkey);
});

app.MapPut("/monkeys/{id:guid}", (Guid id, MonkeyUpdateDto dto, MonkeyRepository repo, BarrelRepository barrelRepo) =>
{
    if (!barrelRepo.Exists(dto.BarrelId))
    {
        return Results.BadRequest(new { error = $"Barrel '{dto.BarrelId}' does not exist." });
    }

    var updated = new Monkey { Name = dto.Name, BarrelId = dto.BarrelId };
    return repo.Update(id, updated) ? Results.Ok(updated) : Results.NotFound();
});

app.MapDelete("/monkeys/{id:guid}", (Guid id, MonkeyRepository repo) =>
{
    return repo.Delete(id) ? Results.NoContent() : Results.NotFound();
});

app.Logger.LogInformation("Barrel/Monkey API starting on http://localhost:5080 (health check at /health)");

app.Run();
