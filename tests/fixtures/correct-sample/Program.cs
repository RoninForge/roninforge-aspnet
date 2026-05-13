// Correct sample. Demonstrates:
// - top-level Program.cs
// - AddOpenApi (not Swashbuckle)
// - AddProblemDetails + UseExceptionHandler
// - AddHttpClient typed client
// - AddJwtBearer (not hand-rolled)
// - Minimal API with MapGroup + TypedResults
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDb>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Db")));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddHttpClient<EnrichmentClient>(c => c.BaseAddress = new Uri("https://api.example.com"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi();

var orders = app.MapGroup("/api/orders").RequireAuthorization().WithTags("Orders");
orders.MapGet("/{id:int}", GetOrder);

app.Run();

static async Task<Results<Ok<OrderDto>, NotFound>> GetOrder(
        int id, AppDb db, EnrichmentClient enrichment, CancellationToken ct) {
    var order = await db.Orders.AsNoTracking()
        .Where(o => o.Id == id)
        .Select(o => new OrderDto(o.Id, o.Total, o.Status))
        .FirstOrDefaultAsync(ct);
    return order is null ? TypedResults.NotFound() : TypedResults.Ok(order);
}

public sealed record OrderDto(int Id, decimal Total, string Status);

public partial class Program;
