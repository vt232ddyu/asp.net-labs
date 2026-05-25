using Microsoft.AspNetCore.Builder;
using System;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/who", () => new
{
    FirstName = "Іван",
    LastName = "Петров"
});

app.MapGet("/time", () => new
{
    CurrentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
});

app.Run();