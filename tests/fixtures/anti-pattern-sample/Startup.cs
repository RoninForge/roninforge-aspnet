// Anti-pattern sample. DO NOT use as a template.
//
// Violations:
// - Startup class instead of top-level Program.cs
// - AddNewtonsoftJson
// - AddSwaggerGen (no longer in the .NET 9 webapi template)
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class Startup {
    public Startup(IConfiguration config) { Configuration = config; }
    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services) {
        services.AddControllers().AddNewtonsoftJson();
        services.AddSwaggerGen();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env) {
        app.UseRouting();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseEndpoints(e => e.MapControllers());
    }
}
