---
name: aspnet-migrate-to-9
description: "Migrate an older ASP.NET Core project to .NET 9: Startup.cs to top-level Program.cs, sync to async, new HttpClient to IHttpClientFactory, Newtonsoft.Json to System.Text.Json, Swashbuckle to Microsoft.AspNetCore.OpenApi, hand-rolled JWT to AddJwtBearer."
---

# Migrate ASP.NET Core to .NET 9

## When to Use

When inheriting a .NET 6/7/8 project, or modernising AI-generated ASP.NET Core code that uses pre-template patterns.

## Instructions

Apply in order. Build after each step.

### Step 1: Bump TFM

`*.csproj`:

```xml
<PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
</PropertyGroup>
```

Update package references to versions compatible with .NET 9 (`Microsoft.AspNetCore.*` 9.x, `Microsoft.EntityFrameworkCore.*` 9.x, etc).

### Step 2: Startup.cs to top-level Program.cs

Delete `Startup.cs`. Rewrite `Program.cs`:

```csharp
// BEFORE (Startup.cs)
public class Startup {
    public void ConfigureServices(IServiceCollection services) {
        services.AddControllers().AddNewtonsoftJson();
        services.AddSwaggerGen();
        services.AddDbContext<AppDb>(o => o.UseNpgsql(...));
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env) {
        app.UseRouting();
        app.UseAuthorization();
        app.UseEndpoints(e => e.MapControllers());
    }
}

// AFTER (Program.cs)
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();   // or skip if migrating to Minimal APIs
builder.Services.AddOpenApi();        // replaces AddSwaggerGen
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AppDb>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Db")));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi();
app.MapControllers();
app.Run();
```

### Step 3: Newtonsoft.Json to System.Text.Json

Remove the package:

```bash
dotnet remove package Microsoft.AspNetCore.Mvc.NewtonsoftJson
dotnet remove package Newtonsoft.Json
```

Find every `JsonConvert.SerializeObject` / `JsonConvert.DeserializeObject` and replace:

```csharp
// BEFORE
var json = JsonConvert.SerializeObject(dto);
var dto = JsonConvert.DeserializeObject<UserDto>(json);

// AFTER
var json = JsonSerializer.Serialize(dto);
var dto = JsonSerializer.Deserialize<UserDto>(json);
```

For controllers, remove `.AddNewtonsoftJson()` from the chain.

Watch for behavioral differences:
- Newtonsoft is case-insensitive by default; STJ is case-sensitive. Set `PropertyNameCaseInsensitive = true` or use source-gen.
- Newtonsoft accepts trailing commas in JSON; STJ requires `AllowTrailingCommas = true`.
- Polymorphic serialization differs - STJ uses `[JsonDerivedType]`; Newtonsoft uses `[JsonSubtype]`.

### Step 4: new HttpClient() to IHttpClientFactory

Find every `new HttpClient(...)`:

```csharp
// BEFORE
public class PaymentService {
    private readonly HttpClient _http = new();
    public async Task ChargeAsync() { ... }
}

// AFTER
// In Program.cs
builder.Services.AddHttpClient<PaymentService>(c => c.BaseAddress = new Uri("https://api.payments.com"));

// Service
public sealed class PaymentService(HttpClient http) {
    public async Task ChargeAsync() { ... }
}
```

### Step 5: Sync to async

```csharp
// BEFORE
public IActionResult Get(int id) {
    var user = _db.Users.FirstOrDefault(u => u.Id == id);
    return user is null ? NotFound() : Ok(user);
}

// AFTER (controller)
public async Task<ActionResult<UserDto>> Get(int id, CancellationToken ct) {
    var user = await _db.Users.AsNoTracking()
        .Where(u => u.Id == id)
        .Select(u => new UserDto(u.Id, u.Email))
        .FirstOrDefaultAsync(ct);
    return user is null ? NotFound() : Ok(user);
}
```

Search for `.Result` and `.Wait()`:

```bash
grep -rnE '\.Result\b|\.Wait\(\)' --include='*.cs' .
```

Each match is a candidate for `await` conversion.

### Step 6: Swashbuckle to AddOpenApi

```bash
dotnet remove package Swashbuckle.AspNetCore
```

```csharp
// BEFORE
builder.Services.AddSwaggerGen();
app.UseSwagger();
app.UseSwaggerUI();

// AFTER
builder.Services.AddOpenApi();
app.MapOpenApi();   // serves /openapi/v1.json
```

If you want a UI, add Scalar or Swashbuckle's UI package back:

```bash
dotnet add package Scalar.AspNetCore
```

```csharp
app.MapScalarApiReference();   // /scalar/v1
```

### Step 7: Tracking queries to AsNoTracking + projection

For every read path:

```csharp
// BEFORE
var users = await db.Users.Where(u => u.Active).ToListAsync(ct);

// AFTER
var users = await db.Users.AsNoTracking()
    .Where(u => u.Active)
    .Select(u => new UserDto(u.Id, u.Email))
    .ToListAsync(ct);
```

### Step 8: Hand-rolled auth to AddJwtBearer / MapIdentityApi

```csharp
// BEFORE - manual HMAC
var token = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), payload);

// AFTER - real IdP
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => {
        o.Authority = builder.Configuration["Auth:Authority"];
        o.Audience = "api";
    });
```

For first-party SPA/mobile clients consider `MapIdentityApi<TUser>()` instead.

### Step 9: Verify

```bash
dotnet build
dotnet test
dotnet run
```

Visit `/openapi/v1.json` to confirm OpenAPI generates correctly. Visit `/healthz` if you wired health checks.
