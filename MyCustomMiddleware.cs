
namespace FirstAppUdemy
{
    public class MyCustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("My Custom");
            await next(context);
            await context.Response.WriteAsync("Ending Custom");
        }
    }

    public static class CustomMiddlewareExtension
    {
        public static IApplicationBuilder UseMyCustomMiddleware(this IApplicationBuilder app) { 
           return app.UseMiddleware<MyCustomMiddleware>();
        }


    }
}
