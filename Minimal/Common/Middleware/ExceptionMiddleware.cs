namespace Minimal.Common.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 500;

            var result = System.Text.Json.JsonSerializer.Serialize(new
            {
                code = 500,
                message = ex.Message
            });

            await context.Response.WriteAsync(result);
        }
    }
}