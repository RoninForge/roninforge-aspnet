// Anti-pattern sample. DO NOT use as a template.
//
// Violations:
// - Uses Startup.cs / UseStartup (obsolete since .NET 6 templates)
// - WebHost.CreateDefaultBuilder old style
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

public class Program {
    public static void Main(string[] args) {
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(web => web.UseStartup<Startup>())
            .Build()
            .Run();
    }
}
