# OnTheFlySettings.AWSLambda

[![.NET Build & Test](https://github.com/VeritasSoftware/OnTheFlySettings/actions/workflows/dotnet.yml/badge.svg)](https://github.com/VeritasSoftware/OnTheFlySettings/actions/workflows/dotnet.yml)

|**Packages**|Version|Downloads|
|---------------------------|:---:|:---:|
|*OnTheFlySettings*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings)](https://www.nuget.org/packages/OnTheFlySettings)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings)](https://www.nuget.org/packages/OnTheFlySettings)|
|*OnTheFlySettings.Client*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.Client)](https://www.nuget.org/packages/OnTheFlySettings.Client)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.Client)](https://www.nuget.org/packages/OnTheFlySettings.Client)|
|*OnTheFlySettings.AzureKeyVault.Client*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AzureKeyVault.Client)](https://www.nuget.org/packages/OnTheFlySettings.AzureKeyVault.Client)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AzureKeyVault.Client)](https://www.nuget.org/packages/OnTheFlySettings.AzureKeyVault.Client)|
|*OnTheFlySettings.AWSSecretManager.Client*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AWSSecretManager.Client)](https://www.nuget.org/packages/OnTheFlySettings.AWSSecretManager.Client)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AWSSecretManager.Client)](https://www.nuget.org/packages/OnTheFlySettings.AWSSecretManager.Client)|
|*OnTheFlySettings.AzureFunctions*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AzureFunctions)](https://www.nuget.org/packages/OnTheFlySettings.AzureFunctions)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AzureFunctions)](https://www.nuget.org/packages/OnTheFlySettings.AzureFunctions)|
|*OnTheFlySettings.AWSLambda*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AWSLambda)](https://www.nuget.org/packages/OnTheFlySettings.AWSLambda)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AWSLambda)](https://www.nuget.org/packages/OnTheFlySettings.AWSLambda)|

![On The Fly Settings](https://raw.githubusercontent.com/VeritasSoftware/OnTheFlySettings/master/Images/OnTheFlySettings.jpg)

The .NET AWS Lambda Client library allows you to fully automate the update of the target API/App setting when the underlying secret in AWS Secret Manager is updated.

## Step 1: Add the library to your AWS Lambda App project.

You add the library from Nuget to your Lambda App project and in your `Program.cs` or `Startup.cs`:

```csharp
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
```

If you are LambdaBootstrapBuilder, your `function-handler` should be the name of your project's assembly in the `aws-lambda-tools-defaults.json` file.

Sample:

```json
{
  "Information": [
    "My lambda function."
  ],
  "profile": "default",
  "region": "ap-southeast-2",
  "configuration": "Release",
  "template": "serverless.template",
  "function-architecture": "x86_64",
  "function-runtime": "dotnet10",
  "function-memory-size": 512,
  "function-timeout": 30,
  "function-handler": "OnTheFlySettings.AWSLambda.Demo"
}
```

Deploy the AWS Lambda function to AWS with the appropriate IAM role that has permissions to read from AWS Secrets Manager.

## Step 2: Create an `Event Bridge`

Create an `Event Bridge Rule` in your AWS account.

Create an `Event Pattern` that matches the `AWS Secrets Manager` events for the secret you want to monitor.

Sample Event Pattern for AWS Secrets Manager:

```json
{
  "source": ["aws.secretsmanager"],
  "detail-type": ["AWS API Call via CloudTrail"],
  "detail": {
    "eventSource": ["secretsmanager.amazonaws.com"]
  }
}
```

![AWS Event Bridge Rule Triggering Event](https://raw.githubusercontent.com/VeritasSoftware/OnTheFlySettings/master/Images/AWSSecretsManager_EventBridgeRule_TriggeringEvent.png)

Create a target for the Event Bridge Rule that points to the deployed AWS Lambda function.

![AWS Event Bridge Rule Triggering Event](https://raw.githubusercontent.com/VeritasSoftware/OnTheFlySettings/master/Images/AWSSecretsManager_EventBridgeRule_Target.png)

## Step 3: Create an `Event Bridge Trigger` in your AWS Lambda function

Navigate to your AWS Lambda function and add an `Event Bridge Trigger` that points to the Event Bridge Rule you created in Step 2.

![AWS Event Bridge Trigger](https://raw.githubusercontent.com/VeritasSoftware/OnTheFlySettings/master/Images/AWSSecretsManager_EventBridgeTrigger.png)

So, your Lambda function with the Event Bridge trigger is as follows:

![AWS Lambda Function](https://raw.githubusercontent.com/VeritasSoftware/OnTheFlySettings/master/Images/AWSSecretsManager_LambdaWithEventBridgeTrigger.png)

That's it! Now your AWS Lambda function is ready to receive the event from AWS Secrets Manager when the secret is updated.

## Usage: Update underlying secret in AWS Secrets Manager

Let us say you update the secret `HealthCheckIntervalCronExpression` (for eg.) in AWS Secrets Manager and create a new version.

This will trigger the AWS Lambda function which will fetch the secret value from Secrets Manager 

and call the target API/App endpoint to update the setting.

Complete automation of the setting update is achieved without any manual intervention.

![AWS Secret Update](https://raw.githubusercontent.com/VeritasSoftware/OnTheFlySettings/master/Images/AWSSecretsManager_Secrets_Update.png)

### Documentation

[Documentation](https://github.com/VeritasSoftware/OnTheFlySettings)

[Demo Lambda App](https://github.com/VeritasSoftware/OnTheFlySettings/blob/master/OnTheFlySettings.AWSLambda.Demo)