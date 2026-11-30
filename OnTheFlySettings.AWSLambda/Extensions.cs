using Microsoft.Extensions.DependencyInjection;
using OnTheFlySettings.AWSSecretManager.Client;

namespace OnTheFlySettings.AWSLambda
{
    public static class Extensions
    {
        public static IServiceCollection AddOnTheFlySettingsLambdaClient(this IServiceCollection services,
                                                                    Action<ClientSettings> configure)
        {
            var settings = new ClientSettings();

            configure(settings);

            services.AddOnTheFlySettingsClient(configure);
            
            return services;
        }
    }
}
