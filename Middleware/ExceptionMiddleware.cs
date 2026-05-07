namespace PruebaTecnicaBackend.Middleware
{
    public class ExceptionMiddleware (RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ocurrió un error no controlado.");
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(new
                {
                    Error = "Ocurrió un error interno en el servidor.",
                    Detalle = ex.Message
                });
            }
        }
    }
}
