var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
int globalRequestCounter = 0;
const string ServerApiKey = "my-secret-key-123";
app.MapGet("/", () => "Hello World!");
app.Use(async (context, next) =>
{
    Console.WriteLine($"[LOG] [{DateTime.Now:HH:mm:ss}] Method: {context.Request.Method} | Path: {context.Request.Path}");

    await next();
});

app.Use(async (context, next) =>
{
    if (context.Request.Query.ContainsKey("custom"))
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("You've hit a custom middleware!");

        return; 
    }
    await next(); 
});

app.Use(async (context, next) =>
{
    Interlocked.Increment(ref globalRequestCounter);
    if (context.Request.Path == "/count")
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync($"The amount of processed requests is {globalRequestCounter}.");
        return; 
    }
    await next();
});

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/secure"))
    {
        if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey) || extractedApiKey != ServerApiKey)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("403 Forbidden: API Key is missing or invalid.");
            return; 
        }
    }
    await next(); 
});
app.MapGet("/secure", () => "Success! You have accessed secure data using a valid API Key.");

app.Run();
