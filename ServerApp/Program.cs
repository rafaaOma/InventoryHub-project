using Microsoft.Extensions.Caching.Memory;
var builder = WebApplication.CreateBuilder(args);
// Memory cache
builder.Services.AddMemoryCache();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientPolicy", policy =>
        policy.WithOrigins("http://localhost:5219")
              .AllowAnyHeader()
              .AllowAnyMethod());
});
var app = builder.Build();

app.UseCors("ClientPolicy");

app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    const string cacheKey = "productlist_v1";//cache key
   //implement caching logic with copilot to avoid rebuilding the product list on every request 
    var products = cache.GetOrCreate(cacheKey, entry =>
    {
        //cache timeout
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
        entry.SlidingExpiration = TimeSpan.FromSeconds(10);

        Console.WriteLine("Cache MISS: building product list...");//for testing requests
        //json data
        return new[]
        {
            new
            {
                Id = 1,
                Name = "Laptop",
                Price = 1200.50,
                Stock = 25,
                Category = new { Id = 101, Name = "Electronics" }
            },
            new
            {
                Id = 2,
                Name = "Headphones",
                Price = 50.00,
                Stock = 100,
                Category = new { Id = 102, Name = "Accessories" }
            }
        };
    });

    return Results.Ok(products);
});
app.Run();