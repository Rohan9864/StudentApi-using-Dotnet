using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Text;

namespace StudentApi.Middleware
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public BasicAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Get the Authorization header safely
            context.Request.Headers.TryGetValue("Authorization", out var authHeaderValue);
            var authHeaderString = authHeaderValue.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(authHeaderString))
            {
                context.Response.StatusCode = 401;
                context.Response.Headers.Append("WWW-Authenticate", "Basic realm=\"StudentApi\"");
                await context.Response.WriteAsync("Authorization header missing");
                return;
            }

            try
            {
                var authHeader = AuthenticationHeaderValue.Parse(authHeaderString);
                if (string.IsNullOrEmpty(authHeader.Parameter))
                {
                    throw new Exception("Invalid Authorization header");
                }

                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
                var username = credentials[0];
                var password = credentials[1];

                // Hardcoded user
                if (username != "admin" || password != "password123")
                {
                    context.Response.StatusCode = 401;
                    context.Response.Headers.Append("WWW-Authenticate", "Basic realm=\"StudentApi\"");
                    await context.Response.WriteAsync("Invalid username or password");
                    return;
                }

                // Authentication successful
                await _next(context);
            }
            catch
            {
                context.Response.StatusCode = 401;
                context.Response.Headers.Append("WWW-Authenticate", "Basic realm=\"StudentApi\"");
                await context.Response.WriteAsync("Invalid Authorization header");
            }
        }
    }
}
