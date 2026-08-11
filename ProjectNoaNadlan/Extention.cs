using ProjectNoaNadlan.Middleware;

namespace ProjectNoaNadlan
{
    public static class Extention
    {
        public static IApplicationBuilder UseShbbatMiddleware(this IApplicationBuilder b)
        {
            return b.UseMiddleware<ShabatMiddleware>();
        }
    }
}
