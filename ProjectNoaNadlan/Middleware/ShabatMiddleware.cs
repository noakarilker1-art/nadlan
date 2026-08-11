namespace ProjectNoaNadlan.Middleware
{
    public class ShabatMiddleware
    {
        private readonly RequestDelegate _next;
        public ShabatMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            if (DayOfWeek.Wednesday == DateTime.Now.DayOfWeek)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "text/plain; charset=utf-8";
                await context.Response.WriteAsync("שאבעססססס");
                return;
            }
            await _next(context);
        }
    }
}
