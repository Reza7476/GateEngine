//using GateEngine.Application.Entities.ErrorLogs.Contracts;
//using GateEngine.Application.Entities.ErrorLogs.Contracts.Dtos;
//using GateEngine.Domain.Exceptions;
//using GateEngine.Share.Exceptions;
//using Microsoft.AspNetCore.Diagnostics;
//using Microsoft.AspNetCore.Http.Json;
//using Microsoft.Extensions.Options;
//using System.ComponentModel.DataAnnotations;
//using System.Net;
//using System.Net.Mime;
//using System.Text.Json;

//namespace GateEngine.API.Configurations.HandlerExceptions;

//public static class ExceptionHandler
//{
//    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
//    {
//        var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();
//        var jsonOptions = app.ApplicationServices
//            .GetService<IOptions<JsonOptions>>()?.Value.SerializerOptions ?? new JsonSerializerOptions();
//        app.UseExceptionHandler(errorApp =>
//        {
//            errorApp.Run(async context =>
//            {
//                var exception = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;
//                var result = new ExceptionErrorDto();

//                result.StatusCode=context.Response.StatusCode;

//                if (environment.IsDevelopment())
//                {
//                    result.Error = exception?.GetType().Name.Replace("Exception", string.Empty);
//                    result.Description = exception?.ToString();
//                }
//                else
//                {
//                    if (exception is CustomException)
//                    {
//                        result.Error = exception.GetType().Name.Replace("Exception", string.Empty);
//                    }
//                    else
//                    {
//                        result.Error = "UnknownError";

//                        var log = new AddErrorLogDto()
//                        {
//                            ErrorLog_CreatedAt = DateTime.UtcNow,
//                            ErrorLog_Message = exception?.Message,
//                            ErrorLog_StackTrace = exception?.StackTrace,
//                            ErrorLog_Path = context.Request.Path,
//                            ErrorLog_StatusCode = 500,
//                        };
//                        var logger = context.RequestServices.GetRequiredService<IErrorLogService>();
//                        await logger.Add(log);
//                    }
//                }

//                context.Response.ContentType = MediaTypeNames.Application.Json;
//                await context.Response.WriteAsync(JsonSerializer.Serialize(result, jsonOptions));

//            });
//        });

//        if (!environment.IsDevelopment())
//        {
//            app.UseHsts(); // فقط در توسعه HSTS فعال است
//        }
//        return app;
//    }
//}





using GateEngine.Application.Entities.ErrorLogs.Contracts;
using GateEngine.Application.Entities.ErrorLogs.Contracts.Dtos;
using GateEngine.Domain.Entities.Users.Exceptions;
using GateEngine.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net;
using System.Net.Mime;
using System.Text.Json;

namespace GateEngine.API.Configurations.HandlerExceptions;

public static class ExceptionHandler
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
    {
        var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();

        var jsonOptions = app.ApplicationServices
            .GetService<IOptions<JsonOptions>>()?.Value.SerializerOptions
            ?? new JsonSerializerOptions(JsonSerializerDefaults.Web);

        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;

                var response = new ExceptionErrorDto();

                var statusCode = exception switch
                {
                    NotFoundException => HttpStatusCode.NotFound,
                    ValidationException => HttpStatusCode.BadRequest,
                    UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                    //ForbiddenException => HttpStatusCode.Forbidden,
                    // BusinessRuleException => HttpStatusCode.Conflict,
                    DomainException => HttpStatusCode.BadRequest,
                    _ => HttpStatusCode.InternalServerError
                };

                context.Response.StatusCode = (int)statusCode;
                response.StatusCode = (int)statusCode;

                if (!environment.IsDevelopment())
                {
                    response.Error = exception?.GetType().Name.Replace("Exception", "");
                    response.Description = exception?.ToString();
                    if (exception is InvalidPasswordException invalidPass)
                        response.RemainingAttempts = invalidPass.RemainingAttempts;
                    if (exception is AccountLockedException locked)
                        response.LockUntil = locked.LockUnit;

                }
                else
                {
                    if (exception is DomainException ||
                      exception is NotFoundException)
                    {
                        response.Error = exception.GetType().Name.Replace("Exception", "");

                        if (exception is InvalidPasswordException invalidPass)
                            response.RemainingAttempts = invalidPass.RemainingAttempts;
                        
                        if (exception is AccountLockedException locked)
                            response.LockUntil = locked.LockUnit;

                    }
                    else
                    {
                        response.Error = "InternalServerError";

                        var log = new AddErrorLogDto
                        {
                            ErrorLog_CreatedAt = DateTime.UtcNow,
                            ErrorLog_Message = exception?.Message,
                            ErrorLog_StackTrace = exception?.StackTrace,
                            ErrorLog_Path = context.Request.Path,
                            ErrorLog_StatusCode = (int)statusCode,
                        };

                        var logger = context.RequestServices.GetRequiredService<IErrorLogService>();
                        await logger.Add(log);
                    }
                }

                context.Response.ContentType = MediaTypeNames.Application.Json;
                await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
            });
        });

        if (!environment.IsDevelopment())
            app.UseHsts();

        return app;
    }
}
public class ExceptionErrorDto
{
    public string? Error { get; set; }
    public int StatusCode { get; set; }
    public string? Description { get; set; }
    public int RemainingAttempts { get; set; }
    public DateTime? LockUntil { get; set; }
}