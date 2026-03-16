using Microsoft.Extensions.Primitives;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

app.Run(async (HttpContext context) =>
{
    System.IO.StreamReader reader = new StreamReader(context.Request.Body);
    string body = await reader.ReadToEndAsync();
    
    Dictionary<string,StringValues>query=Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(body);





});


app.Run();
