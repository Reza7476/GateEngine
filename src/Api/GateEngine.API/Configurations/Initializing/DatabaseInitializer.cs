using GateEngine.Application.Entities.Users.Contracts;
using GateEngine.Application.Entities.Users.Contracts.Dtos;
using GateEngine.Application.UseCases.Contracts.Dtos;
using GateEngine.Application.UseCases.Users.Contracts;

namespace GateEngine.API.Configurations.Initializing;

public static class DatabaseInitializer
{

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var env = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();

        var adminNationalId = string.Empty;
        var adminPassword = string.Empty;

        if (env.IsDevelopment())
        {
            adminNationalId = Environment.GetEnvironmentVariable("GateEngine_Admin_UserName");
            adminPassword = Environment.GetEnvironmentVariable("GateEngine_Admin_Password");
        }


        var userServcice = scope.ServiceProvider.GetRequiredService<IRegisterInitialAdminHandler>();
        await userServcice.HandlerAsync(new AddInitialAdminHandlerDto
        {
            NationalId = adminNationalId!,// باید از متغییر محلی در محیط توسعه بگبرم یا از فایل پرایویت در محیط پروداکشن 
            CategoryId = "57b33224-5221-4671-83dd-5e1c859afe1a",
            Email = "rdehghani.akorn@gmail.com",
            FatherName = "خسرو",
            FirstName = "رضا",
            LastName = "دهقانی",
            Mobile = "09174367476",
            Password = adminPassword //باید از متغیر محلی ئدر محیط توسعه و فایل پرایویت در محیط پروداکشن بگیرم 
        });
    }
}
