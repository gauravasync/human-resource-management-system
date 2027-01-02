using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebAppCore.Middlewares
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthMiddleware> _logger;

        public AuthMiddleware(RequestDelegate next, ILogger<AuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? string.Empty;
            var method = context.Request.Method?.ToLower() ?? "get";

            _logger.LogInformation("[AuthMiddleware] Path={Path} Method={Method} SessionUserId={UserId}",
                path, method, context.Session.GetInt32("USERID"));

            
            if ((path == "/login" || path == "/login/login" || path == "/login/loginpost" ) &&
                (method == "get" || method == "post"))
            {
                await _next(context);
                return;
            }

           
            if (context.Session.GetInt32("USERID") == null)
            {
                _logger.LogInformation("[AuthMiddleware] No session — redirecting to /Login/Login");
                context.Response.Redirect("/Login/Login");
                return;
            }

            await _next(context);
        }


    }
}
