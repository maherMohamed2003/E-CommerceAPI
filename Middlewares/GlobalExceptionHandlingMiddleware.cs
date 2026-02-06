namespace E_CommerceApi.Middlewares
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public GlobalExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext request)
        {
            try
            {
                await _next(request);
            }
            catch (Exception ex)
            {
                request.Response.StatusCode = 500;
                request.Response.ContentType = "application/json"; //type of response

                await request.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Something went wrong",
                    error = ex.Message
                });
            }

        }
    }
}
