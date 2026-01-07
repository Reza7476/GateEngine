using Autofac;
using Autofac.Extensions.DependencyInjection;
using GateEngine.Application;
using GateEngine.Infrastructure;
using GateEngine.Share;

namespace GateEngine.API.Configurations.AutofacSettings;

public static class AutoFacSetting
{
    public static ConfigureHostBuilder AddAutoFac(this ConfigureHostBuilder builder)
    {

        builder.UseServiceProviderFactory(new AutofacServiceProviderFactory());
        builder.ConfigureContainer<ContainerBuilder> ((context, containerBuilder) =>
        {
            var env = context.HostingEnvironment.EnvironmentName;
            var contentRoot=context.HostingEnvironment.ContentRootPath;
            containerBuilder.RegisterModule(new AutoFacModule(env, contentRoot));       
        });

        return builder;
    }
}


public class AutoFacModule : Module
{


    private readonly string _env;
    private readonly string _contentRootPath;
    public AutoFacModule(string env, string contentRootPath)
    {
        _env = env;
        _contentRootPath = contentRootPath;
    }


    protected override void Load(ContainerBuilder builder)
    {

        var applicationAssembly = typeof(ApplicationAssembly).Assembly;
        var infrastructureAssembly = typeof(InfrastructureAssembly).Assembly;
        var sharedAssembly = typeof(SharedAssembly).Assembly;
        var apiAssembly = typeof(AutoFacSetting).Assembly;


        builder.RegisterAssemblyTypes(applicationAssembly, infrastructureAssembly, sharedAssembly, apiAssembly)
            .AsSelf()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        base.Load(builder);
    }
}
