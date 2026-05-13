// Anti-pattern sample. DO NOT use as a template.
//
// Violations:
// - new HttpClient() per call (socket exhaustion)
// - .Result on async (deadlock + thread starvation)
// - sync EF query in async-friendly context
// - returns the EF Core tracked entity directly (change-tracker overhead, exposes internal model)
// - JsonConvert.SerializeObject
// - hardcoded secret in a const
// - IActionResult return type loses OpenAPI typing
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase {
    private const string StripeKey = "sk_live_HARDCODED_BAD";

    private readonly AppDb _db;
    public OrdersController(AppDb db) { _db = db; }

    [HttpGet("{id}")]
    public IActionResult Get(int id) {
        var order = _db.Orders.FirstOrDefault(o => o.Id == id);
        var http = new HttpClient();
        var enrichment = http.GetStringAsync("https://api.example.com/x").Result;
        return Ok(JsonConvert.SerializeObject(new { order, enrichment }));
    }
}
