using GateEngine.Application.Entities.ErrorLogs.Contracts;
using GateEngine.Application.Entities.ErrorLogs.Contracts.Dtos;
using GateEngine.Share.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;
using System.Net.Mime;
using System.Text.Json;

namespace GateEngine.API.Configurations.HandlerExceptions;

public static class ExceptionHandler
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
    {
        var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();
        var jsonOptions = app.ApplicationServices
            .GetService<IOptions<JsonOptions>>()?.Value.SerializerOptions ?? new JsonSerializerOptions();
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;
                var result = new ExceptionErrorDto();

                result.StatusCode=context.Response.StatusCode;

                if (environment.IsDevelopment())
                {
                    result.Error = exception?.GetType().Name.Replace("Exception", string.Empty);
                    result.Description = exception?.ToString();
                }
                else
                {
                    if (exception is CustomException)
                    {
                        result.Error = exception.GetType().Name.Replace("Exception", string.Empty);
                    }
                    else
                    {
                        result.Error = "UnknownError";

                        var log = new AddErrorLogDto()
                        {
                            ErrorLog_CreatedAt = DateTime.UtcNow,
                            ErrorLog_Message = exception?.Message,
                            ErrorLog_StackTrace = exception?.StackTrace,
                            ErrorLog_Path = context.Request.Path,
                            ErrorLog_StatusCode = 500,
                        };
                        var logger = context.RequestServices.GetRequiredService<IErrorLogService>();
                        await logger.Add(log);
                    }
                }

                context.Response.ContentType = MediaTypeNames.Application.Json;
                await context.Response.WriteAsync(JsonSerializer.Serialize(result, jsonOptions));

            });
        });

        if (!environment.IsDevelopment())
        {
            app.UseHsts(); // فقط در توسعه HSTS فعال است
        }
        return app;
    }
}


public class ExceptionErrorDto
{
    public string? Error { get; set; }
    public string? Description { get; set; }
    public int StatusCode { get; set; }
}
