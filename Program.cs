using FirstAppUdemy;
using Microsoft.Extensions.Primitives;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<MyCustomMiddleware>();
var app = builder.Build();

app.Use(async (HttpContext context, RequestDelegate next) => {
    await context.Response.WriteAsync("hello");
    await next(context);

});
app.Use(async (HttpContext context, RequestDelegate next) => {
    await context.Response.WriteAsync("hello again");
    await next(context);
});

//app.UseMiddleware<MyCustomMiddleware>();
app.UseMyCustomMiddleware();
app.Run();
