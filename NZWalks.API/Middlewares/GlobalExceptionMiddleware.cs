
using System.Net;

namespace NZWalks.API.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<GlobalExceptionMiddleware> logger;
        

        public GlobalExceptionMiddleware(RequestDelegate next,
            ILogger<GlobalExceptionMiddleware>logger)
        {
            this.next = next;
            this.logger = logger;
            
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid();
                //Log this exception
                logger.LogError(ex,$"{errorId}:{ex.Message}"); 

                //Return a custom error response
                httpContext.Response.StatusCode=(int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                var error = new
                {
                    Id = errorId,
                    errorMessage = "Something went wrong.we are looking the resolve this."
                };
                await httpContext.Response.WriteAsJsonAsync(error);
            
            }
        }
    }
}
