namespace dWebShop.Web.Services;

public sealed class PageStatus
{
    // The prerender uses the request scope. The interactive circuit has its
    // own scope and can display the same page without writing HTTP headers.
    private HttpResponse? Response { get; set; }

    public void NotFound()
    {
        if (Response is { HasStarted: false, StatusCode: StatusCodes.Status200OK } response)
        {
            response.StatusCode = StatusCodes.Status404NotFound;
        }
    }

    public static void UseForRequests(IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            var status = context.RequestServices.GetRequiredService<PageStatus>();
            status.Response = context.Response;
            try
            {
                await next(context);
            }
            finally
            {
                status.Response = null;
            }
        });
    }
}
