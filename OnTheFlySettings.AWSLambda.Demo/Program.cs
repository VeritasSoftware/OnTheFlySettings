using Amazon.Lambda.CloudWatchEvents;
using Amazon.Lambda.RuntimeSupport;
using Amazon.Lambda.Serialization.SystemTextJson;
using Microsoft.Extensions.DependencyInjection;

using OnTheFlySettings.AWSLambda;

// 1. Configure DI once during cold start
var services = new ServiceCollection();
services.AddOnTheFlySettingsLambdaClient(settings =>
{
    // Url of target API/App whose settings you want to update 
    // when the underlying secret in AWS Secrets Manager is updated.
    settings.BaseUrl = "https://localhost:7277";
    settings.TimeoutMilliseconds = 1000 * 60 * 5;

    settings.AWS.SecretId = "MyHealthCheckBasicSettings";

    settings.AWS.Region = "ap-southeast-2";
    settings.AWS.UseDefaultAWSCredentialChain = true;
});

services.AddSingleton<OnTheFlySettingsAWSLambda>();

var serviceProvider = services.BuildServiceProvider();

var function = serviceProvider.GetRequiredService<OnTheFlySettingsAWSLambda>();

// 3. Build and run the Lambda runtime loop
await LambdaBootstrapBuilder.Create<CloudWatchEvent<SecretsManagerCloudTrailDetail>>(function.FunctionHandler, new DefaultLambdaJsonSerializer())
    .Build()
    .RunAsync();