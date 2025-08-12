using System.Net;
using System.Text.Json;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace E_Commerce.web.Middlewares
{
    public class CustomExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionHandlerMiddleware> _logger;
        public CustomExceptionHandlerMiddleware(RequestDelegate next, 
            ILogger<CustomExceptionHandlerMiddleware> logger) 
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpcontext)
        {
            try
            {
                await _next.Invoke(httpcontext);

                await HandleNotFoundPathAsync(httpcontext);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Something Went Wrong");
                await HandleExceptionAsync(httpcontext, ex);
            }

        }

        private static async Task HandleExceptionAsync(HttpContext httpcontext, Exception ex)
        {
            //Set Status Code       For The Response
            //httpcontext.Response.StatusCode = (int) HttpStatusCode.InternalServerError;
            //Set Content Type      For The Response
            httpcontext.Response.ContentType = "application/json";
            //Response Object
            var response = new ErrorDetails
            {
                //StatusCode = (int)HttpStatusCode.InternalServerError,
                ErrorMessage = ex.Message
            };

            response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                BadRequestException badRequestException => GetValidationErrors(response, badRequestException),
                _ => StatusCodes.Status500InternalServerError
            };

            //Return Response As Json
            //var jsonResult = JsonSerializer.Serialize(response);
            //await httpcontext.Response.WriteAsync(jsonResult);
            httpcontext.Response.StatusCode = response.StatusCode;
            await httpcontext.Response.WriteAsJsonAsync(response);
        }

        private static int GetValidationErrors(ErrorDetails response, BadRequestException badRequestException)
        {
            response.Errors = badRequestException.Errors;
            return StatusCodes.Status400BadRequest;
        }

        private static async Task HandleNotFoundPathAsync(HttpContext httpcontext)
        {
            if (httpcontext.Response.StatusCode == (int)HttpStatusCode.NotFound)
            {
                httpcontext.Response.ContentType = "application/json";

                var response = new ErrorDetails
                {
                    ErrorMessage = $"End Point {httpcontext.Request.Path} Not Found",
                    StatusCode = StatusCodes.Status404NotFound
                };
                await httpcontext.Response.WriteAsJsonAsync(response);
            }
        }
    }

    public static class CustomExceptionHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<CustomExceptionHandlerMiddleware>();
            return app;
        }
    }
}
