using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SharedCookbook.Application.Common.Behaviours;
using SharedCookbook.Application.Common.Security;
using SharedCookbook.Application.Notifications.FanOut;
using SharedCookbook.Application.Users;

namespace SharedCookbook.Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddScoped<INotificationFanOut, NotificationFanOut>();
        builder.Services.AddScoped<IDisplayNamePropagation, DisplayNamePropagation>();
        builder.Services.AddScoped<CookbookContext>();
        builder.Services.AddScoped<ICookbookContext>(provider => provider.GetRequiredService<CookbookContext>());
        builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Services.AddMediator(configuration =>
        {
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            configuration.AddOpenRequestPreProcessor(typeof(LoggingBehaviour<>));
            configuration.AddOpenBehavior(typeof(UnhandledExceptionBehaviour<,>));
            configuration.AddOpenBehavior(typeof(AuthorizationBehaviour<,>));
            configuration.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            configuration.AddOpenBehavior(typeof(CookbookAccessBehaviour<,>));
            configuration.AddOpenBehavior(typeof(PerformanceBehaviour<,>));
        });
    }
}
