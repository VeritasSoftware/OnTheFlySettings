using Amazon.Lambda.Annotations;
using Microsoft.Extensions.DependencyInjection;

namespace OnTheFlySettings.AWSLambda.Demo
{
    [LambdaStartup]
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Register custom services
            services.AddOnTheFlySettingsLambdaClient(settings =>
            {
                // Url of target API/App whose settings you want to update 
                // when the underlying secret in Azure Key Vault is updated.
                settings.BaseUrl = "https://localhost:7277";
                settings.TimeoutMilliseconds = 1000 * 60 * 5;

                settings.AWS.SecretId = "MyHealthCheckBasicSettings";

                settings.AWS.UseDefaultAWSCredentialChain = true;
                //settings.AWS.Region = Environment.GetEnvironmentVariable("AWS_REGION");
                //settings.AWS.Credentials.AccessKeyId = Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID");
                //settings.AWS.Credentials.SecretAccessKey = Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY");
            });
        }
    }
}
