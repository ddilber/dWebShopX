namespace dWebShop.Web;

/// <summary>
/// Content-Security-Policy for the public site. The other security headers
/// (HSTS, nosniff, Referrer-Policy, Permissions-Policy) are added by nginx.
///
/// Keep the policy in step with what the pages load:
/// - script-src 'self' only: no inline scripts or inline event handlers
///   (onerror="" etc.). Put JS in wwwroot/js — see site-head.js / site.js.
/// - style-src allows 'unsafe-inline' because Razor markup uses style="" attributes.
/// - frame-src: Google Maps on /contact, TikTok/Instagram video embeds (Admin → Social).
///   Add a host here if Admin gets a new embed platform.
/// </summary>
public static class SecurityHeaders
{
    private static string BuildPolicy(bool isDevelopment)
    {
        var directives = new List<string>
        {
            "default-src 'self'",
            "script-src 'self'",
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com",
            "font-src 'self' https://fonts.gstatic.com data:",
            "img-src 'self' data: https:",
            // 'self' covers the Blazor WebSocket (wss:) in current browsers.
            "connect-src 'self'",
            "frame-src https://www.google.com https://www.tiktok.com https://www.instagram.com",
            "object-src 'none'",
            "base-uri 'self'",
            "form-action 'self'",
            "frame-ancestors 'self'",
        };

        if (isDevelopment)
        {
            // Hot reload / browser refresh inject a script and open a WebSocket on another port.
            directives[1] = "script-src 'self' http://localhost:*";
            directives[5] = "connect-src 'self' http://localhost:* ws://localhost:* wss://localhost:*";
        }
        else
        {
            directives.Add("upgrade-insecure-requests");
        }

        return string.Join("; ", directives);
    }

    public static IApplicationBuilder UseContentSecurityPolicy(this WebApplication app)
    {
        var policy = BuildPolicy(app.Environment.IsDevelopment());
        return app.Use(async (context, next) =>
        {
            context.Response.Headers.ContentSecurityPolicy = policy;
            await next();
        });
    }
}
