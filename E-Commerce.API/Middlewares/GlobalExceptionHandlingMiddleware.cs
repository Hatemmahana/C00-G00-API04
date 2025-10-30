using Domain.Exceptions;
using Shared.ErrorModels;
using System.Net;

namespace E_Commerce.API.Middlewares
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
        private readonly RequestDelegate _next;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next,ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                await HandleNotFoundApiAsync(context);
            }
            catch (Exception ex)
            {
              _logger.LogError($"Something went wrong: {ex}");

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleNotFoundApiAsync(HttpContext context)
        {
        context.Response.ContentType= "application/json";
            var response = new ErrorDetails()
            {
                StatusCode =StatusCodes.Status404NotFound,
                ErrorMessage = $"The EndPoint with Url{context.Request.Path}"
            }.ToString();
            await context.Response.WriteAsync(response);
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            //context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                (_)=> StatusCodes.Status500InternalServerError

            };
            //Change COntent Type to application/json
            context.Response.ContentType = "application/json";
            var response=new ErrorDetails()
            {
                StatusCode= context.Response.StatusCode,
                ErrorMessage = ex.Message
            }.ToString();
            await context.Response.WriteAsync(response);
        }
       

    }
}
