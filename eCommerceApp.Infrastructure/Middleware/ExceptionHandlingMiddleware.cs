using System;
using System.Threading.Tasks;
using eCommerceApp.Application.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace eCommerceApp.Infrastructure.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DbUpdateException ex)
            {
                await HandleDbUpdateExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                await HandleGenericExceptionAsync(context, ex);
            }
        }

        private static async Task HandleDbUpdateExceptionAsync(HttpContext context, DbUpdateException ex)
        {
            var logger = context.RequestServices.GetRequiredService<IAppLogger<ExceptionHandlingMiddleware>>();

            if (ex.InnerException is PostgresException innerException)
            {
                logger.LogError(innerException, "Postgres SQL Exception");

                if (!context.Response.HasStarted)
                {
                    context.Response.Clear();
                    context.Response.ContentType = "application/json";

                    switch (innerException.SqlState)
                    {
                        case PostgresErrorCodes.UniqueViolation: // 23505
                            context.Response.StatusCode = StatusCodes.Status409Conflict;
                            await context.Response.WriteAsJsonAsync(new { error = "Unique constraint violation" });
                            break;

                        case PostgresErrorCodes.NotNullViolation: // 23502
                            context.Response.StatusCode = StatusCodes.Status400BadRequest;
                            await context.Response.WriteAsJsonAsync(new { error = "Cannot insert null value" });
                            break;

                        default:
                            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                            await context.Response.WriteAsJsonAsync(new { error = "Database error occurred" });
                            break;
                    }
                }
            }
            else
            {
                logger.LogError(ex, "Entity Framework Core Exception");

                if (!context.Response.HasStarted)
                {
                    context.Response.Clear();
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new { error = "An unexpected EFCore error occurred" });
                }
            }
        }

        private static async Task HandleGenericExceptionAsync(HttpContext context, Exception ex)
        {
            var logger = context.RequestServices.GetRequiredService<IAppLogger<ExceptionHandlingMiddleware>>();
            logger.LogError(ex, "Unhandled Exception");

            if (!context.Response.HasStarted)
            {
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred" });
            }
        }
    }
}
