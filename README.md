# OnTheFlySettings

[![.NET Build & Test](https://github.com/VeritasSoftware/OnTheFlySettings/actions/workflows/dotnet.yml/badge.svg)](https://github.com/VeritasSoftware/OnTheFlySettings/actions/workflows/dotnet.yml)

|**Packages**|Version|Downloads|
|---------------------------|:---:|:---:|
|*OnTheFlySettings*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings)](https://www.nuget.org/packages/OnTheFlySettings)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings)](https://www.nuget.org/packages/OnTheFlySettings)|
|*OnTheFlySettings.Client*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.Client)](https://www.nuget.org/packages/OnTheFlySettings.Client)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.Client)](https://www.nuget.org/packages/OnTheFlySettings.Client)|
|*OnTheFlySettings.AzureKeyVault.Client*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AzureKeyVault.Client)](https://www.nuget.org/packages/OnTheFlySettings.AzureKeyVault.Client)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AzureKeyVault.Client)](https://www.nuget.org/packages/OnTheFlySettings.AzureKeyVault.Client)|
|*OnTheFlySettings.AWSSecretManager.Client*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AWSSecretManager.Client)](https://www.nuget.org/packages/OnTheFlySettings.AWSSecretManager.Client)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AWSSecretManager.Client)](https://www.nuget.org/packages/OnTheFlySettings.AWSSecretManager.Client)|
|*OnTheFlySettings.AzureFunctions*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AzureFunctions)](https://www.nuget.org/packages/OnTheFlySettings.AzureFunctions)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AzureFunctions)](https://www.nuget.org/packages/OnTheFlySettings.AzureFunctions)|
|*OnTheFlySettings.AWSLambda*|[![Nuget Version](https://img.shields.io/nuget/v/OnTheFlySettings.AWSLambda)](https://www.nuget.org/packages/OnTheFlySettings.AWSLambda)|[![Downloads count](https://img.shields.io/nuget/dt/OnTheFlySettings.AWSLambda)](https://www.nuget.org/packages/OnTheFlySettings.AWSLambda)|

### Supports .NET 6/7/8/9/10.

![On The Fly Settings](/Images/OnTheFlySettings.jpg)

This project is a AspNetCore library that provides a way to `update API/App settings on-the-fly`.

### Zero downtime! At runtime! No need to restart your API/App!

You can keep your settings in `appsettings.json` **or** as `secrets` in `Azure Key Vault`, `AWS Secret Manager`.

There are .NET clients provided to get your secrets and update the settings in your API/App.

It supports `various settings sources`.

### Demo application is available [here](/OnTheFlySettings.Demo).

## Table of Contents

- [Plugging in the framework](#plugging-in-the-framework)
- [Plugging in the Azure framework](#plugging-in-the-azure-framework)
- [Plugging in the AWS framework](#plugging-in-the-aws-framework)
- [Usage in your API/App](#usage-in-your-apiapp)
    - [Accessing Current Settings](#accessing-current-settings)
        - [Using IOptionsSnapshot\<T\>](#using-ioptionssnapshott)
        - [Using IOnTheFlySettings\<TSettings\>](#using-iontheflysettingstsettings)
    - [Events](#events)
    - [Map](#map)
- [Endpoints - read/update settings on-the-fly](#endpoints---readupdate-settings-on-the-fly)
- [Clients for endpoints](#clients-for-endpoints)
    - [.NET Client for endpoints](#net-client-for-endpoints)
    - [.NET Azure Client for endpoints](#net-azure-client-for-endpoints)
    - [.NET AWS Client for endpoints](#net-aws-client-for-endpoints)
    - [Azure Functions Client for endpoints](#azure-functions-client-for-endpoints)
    - [AWS Lambda Client for endpoints](#aws-lambda-client-for-endpoints)

## Plugging in the framework

You may keep your `settings in your application's appsettings.json`.

### Create settings section

Create a section in your `appsettings.json` for the settings that you want to update on-the-fly:

```json
{
  "MyHealthCheckBasicSettings": {
    "HealthCheckIntervalInMinutes": 15,
    "HealthCheckIntervalCronExpression": "* * * * *",
    "HealthCheckServerHubUrl": "https://localhost:5001/livehealthcheckshub",
    "PublishOnlyWhenNotHealthy": false,
    "AddHealthCheckMiddleware": false
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Create settings class

Create a settings class called `MyHealthCheckBasicSettings` (for eg.) in your application:

```csharp
public class MyHealthCheckBasicSettings
{
    public int HealthCheckIntervalInMinutes { get; set; }
    public string HealthCheckIntervalCronExpression { get; set; }
    public string HealthCheckServerHubUrl { get; set; }
    public bool PublishOnlyWhenNotHealthy { get; set; }
    public bool AddHealthCheckMiddleware { get; set; }
}
```

### Configuring the library

Then you can configure the library in your `Startup.cs` or `Program.cs` file.

Bind the section to the settings class & add to OnTheFlySettings framework:

```csharp
using OnTheFlySettings;
```

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Configuration
       .SetBasePath(Directory.GetCurrentDirectory())
       .AddJsonFile("appsettings.json", false, true);

var appBasicSettings = builder.Configuration.GetSection("MyHealthCheckBasicSettings")
                                            .Get<MyHealthCheckBasicSettings>();

if (appBasicSettings == null)
    throw new ApplicationException("Settings not found.");

// Add the settings to the OnTheFlySettings framework
builder.Services.AddOnTheFlySettings(appBasicSettings);
```

Library provides Minimal API endpoints for reading and updating settings. Read [more](#endpoints-readupdate-settings-on-the-fly).

Add the endpoints to your application:

```csharp
app.MapGetOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.   

app.MapPutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.   
```

Thats it!

[Table of Contents](#table-of-contents)

## Plugging in the Azure framework

You may keep your `settings as secrets in the Azure Key Vault`. 

The Key Vault name can be anything you want.

![Azure Secrets](/Images/AzureKeyVaultSecrets.png)

In that case, you can do as shown below.

### Create settings class

Create a settings class called `MyHealthCheckBasicSettings` (for eg.) in your application:

```csharp
public class MyHealthCheckBasicSettings
{
    public int HealthCheckIntervalInMinutes { get; set; }
    public string HealthCheckIntervalCronExpression { get; set; }
    public string HealthCheckServerHubUrl { get; set; }
    public bool PublishOnlyWhenNotHealthy { get; set; }
    public bool AddHealthCheckMiddleware { get; set; }
}
```

### Configuring the library

Then you can configure the library in your `Startup.cs` or `Program.cs` file.

Fetch the settings from `Azure Key Vault` & add to OnTheFlySettings framework:

```csharp
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using OnTheFlySettings;
```

```csharp
var builder = WebApplication.CreateBuilder(args);

string keyVaultName = "ontheflysettings";
var kvUri = "https://" + keyVaultName + ".vault.azure.net";

var credential = new ClientSecretCredential("<<your tenantId here>>",
                                            "<<your clientId here>>",
                                            "<<your clientSecret here>>");

var client = new SecretClient(new Uri(kvUri), credential);

var appBasicSettings = new MyHealthCheckBasicSettings
{
    HealthCheckIntervalInMinutes = int.Parse((await client.GetSecretAsync("HealthCheckIntervalInMinutes")).Value.Value),
    HealthCheckIntervalCronExpression = (await client.GetSecretAsync("HealthCheckIntervalCronExpression")).Value.Value,
    HealthCheckServerHubUrl = (await client.GetSecretAsync("HealthCheckServerHubUrl")).Value.Value,
    PublishOnlyWhenNotHealthy = bool.Parse((await client.GetSecretAsync("PublishOnlyWhenNotHealthy")).Value.Value),
    AddHealthCheckMiddleware = bool.Parse((await client.GetSecretAsync("AddHealthCheckMiddleware")).Value.Value)
};

// Add the settings to the OnTheFlySettings framework
builder.Services.AddOnTheFlySettings(appBasicSettings);
```

Library provides Minimal API endpoints for reading and updating settings. Read [more](#endpoints-readupdate-settings-on-the-fly).

Add the endpoints to your application:

```csharp
app.MapGetOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapPutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.   

app.MapAzurePutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.
```

Thats it!

[Table of Contents](#table-of-contents)

## Plugging in the AWS framework

You may keep your `settings as secrets in the AWS Secret Manager`. 

The Secret Id can be anything you want.

![AWS Secrets](/Images/AWSSecretManagerSecrets.png)

In that case, you can do as shown below.

### Create settings class

Create a settings class called `MyHealthCheckBasicSettings` (for eg.) in your application:

```csharp
public class MyHealthCheckBasicSettings
{
    public int HealthCheckIntervalInMinutes { get; set; }
    public string HealthCheckIntervalCronExpression { get; set; }
    public string HealthCheckServerHubUrl { get; set; }
    public bool PublishOnlyWhenNotHealthy { get; set; }
    public bool AddHealthCheckMiddleware { get; set; }
}
```

### Configuring the library

Then you can configure the library in your `Startup.cs` or `Program.cs` file.

Fetch the settings from `AWS Secret Manager` & add to OnTheFlySettings framework:

```csharp
using Amazon.Runtime;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using OnTheFlySettings;
```

```csharp
var builder = WebApplication.CreateBuilder(args);

var credentials = new BasicAWSCredentials("<<Your access key id here>>", "<<Your secret access key here>>");
var client = new AmazonSecretsManagerClient(credentials, Amazon.RegionEndpoint.APSoutheast2); // RegionEndpoint as per your regiom

var secretRequest = new GetSecretValueRequest
{
    SecretId = "MyHealthCheckBasicSettings", // Your secret id here
    VersionStage = "AWSCURRENT"
};

var secretResponse = await client.GetSecretValueAsync(secretRequest);

var appBasicSettingsDictionary = JsonSerializer.Deserialize<IDictionary<string, string>>(secretResponse.SecretString);

if (appBasicSettingsDictionary == null)
    throw new ApplicationException("Settings not found");

var appBasicSettings = new MyHealthCheckBasicSettings
{
    HealthCheckIntervalInMinutes = int.Parse(appBasicSettingsDictionary["HealthCheckIntervalInMinutes"]),
    HealthCheckIntervalCronExpression = appBasicSettingsDictionary["HealthCheckIntervalCronExpression"],
    HealthCheckServerHubUrl = appBasicSettingsDictionary["HealthCheckServerHubUrl"],
    PublishOnlyWhenNotHealthy = bool.Parse(appBasicSettingsDictionary["PublishOnlyWhenNotHealthy"]),
    AddHealthCheckMiddleware = bool.Parse(appBasicSettingsDictionary["AddHealthCheckMiddleware"])
};

// Add the settings to the OnTheFlySettings framework
builder.Services.AddOnTheFlySettings(appBasicSettings);
```

Library provides Minimal API endpoints for reading and updating settings. Read [more](#endpoints-readupdate-settings-on-the-fly).

Add the endpoints to your application:

```csharp
app.MapGetOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.


app.MapPutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapAWSPutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.
```

Thats it!

[Table of Contents](#table-of-contents)

## Usage in your API/App

### Accessing Current Settings

#### Using IOptionsSnapshot\<T\>

The library supports AspNetCore's `IOptionsSnapshot<T>` for accessing the current settings in your API/App.

```csharp
private readonly MyHealthCheckBasicSettings _basicSettings;

// Constructor
public MyService(
                    IOptionsSnapshot<MyHealthCheckBasicSettings> settings
                )
{            
    _basicSettings = settings.Value;
}
```

[Table of Contents](#table-of-contents)

#### Using IOnTheFlySettings\<TSettings\>

The library provides a `IOnTheFlySettings<TSettings>` interface that you use in your API/App.

![IOnTheFlySettings](Images/IOnTheFlySettings.png)

The interface has `Current` & `Old` properties to access the current & previous settings.

##### Using dependency injection

You can also use the interface to access the current settings at any time:

```csharp
var basicSettings = _serviceProvider.GetRequiredService<IOnTheFlySettings<MyHealthCheckBasicSettings>>().Current;
```

or

via constructor injection in your class:

```csharp
private readonly MyHealthCheckBasicSettings _basicSettings;

// Constructor
public MyService(
                    IOnTheFlySettings<MyHealthCheckBasicSettings> settingsHolder
                )
{            
    _basicSettings = settingsHolder.Current;
}
```

##### Using global variable

Create a static Globals class in your application.

```csharp
public static class Globals
{
    public static MyHealthCheckBasicSettings? BasicSettings { get; set; }
}
```

Then, subscribe to `OnSettingsChanged` event in your `Program.cs` or `Startup.cs`.

Update the Globals property in the event handler.

```csharp
var settingsHolder = app.Services.GetRequiredService<IOnTheFlySettings<MyHealthCheckBasicSettings>>();

settingsHolder.OnSettingsChanged += async (oldSettings, newSettings) =>
{
    lock(_lockObj)
    {
        Globals.BasicSettings = newSettings;
    }
};
```

Use `Globals.BasicSettings` in your code.

[Table of Contents](#table-of-contents)

### Events

The interface has an event `OnSettingsChanged`.

You can subscribe to the event in your own class, for example in a service class.

Just inject the `IOnTheFlySettings<TSettings>` interface into your class and subscribe to the event:

```csharp
private readonly IOnTheFlySettings<MyHealthCheckBasicSettings> _settingsHolder;

// Constructor
public MyService(
                    IOnTheFlySettings<MyHealthCheckBasicSettings> settingsHolder
                )
{            
    _settingsHolder = settingsHolder;
    _settingsHolder.OnSettingsChanged += SettingsHolder_OnSettingsChanged;
}

private async Task SettingsHolder_OnSettingsChanged(MyHealthCheckBasicSettings? oldSettings, MyHealthCheckBasicSettings newSettings)
{
    // Handle the settings change event here
}
```

or

you can also subscribe to the event in your `Startup.cs` or `Program.cs` file:

```csharp
var settingsHolder = app.Services.GetRequiredService<IOnTheFlySettings<MyHealthCheckBasicSettings>>();

settingsHolder.OnSettingsChanged += async (oldSettings, newSettings) =>
{
    // Handle the settings change event here
};
```

[Table of Contents](#table-of-contents)

### Map

If you want to have different names for your settings than the property names in your class, 

you can use the `map` overload to map your settings to properties in you class.

```csharp
// Add the settings to the OnTheFlySettings framework
builder.Services.AddOnTheFlySettings(appBasicSettings, Map);


static void Map (IDictionary<string, string> dictionary, MyHealthCheckBasicSettings settings)
{
    settings.HealthCheckIntervalInMinutes = int.Parse(dictionary["intervalInMinutes"]);
    settings.HealthCheckIntervalCronExpression = dictionary["intervalCronExpression"];
    settings.HealthCheckServerHubUrl = dictionary["serverHubUrl"];
    settings.PublishOnlyWhenNotHealthy = bool.Parse(dictionary["onlyWhenNotHealthy"]);
    settings.AddHealthCheckMiddleware = bool.Parse(dictionary["addMiddleware"]);
}
```

[Table of Contents](#table-of-contents)

## Endpoints - read/update settings on-the-fly

Library provides Minimal API endpoints for managing settings, including reading, and updating settings.

You can secure these endpoints using authentication and authorization mechanisms provided by ASP.NET Core.

To add the endpoints to your application, you can use the following code in your `Startup.cs` or `Program.cs` file:

```csharp
app.MapGetOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapPutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapAzurePutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapAWSPutReplaceOnTheFlySettings()
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.
```

Default routes to the endpoints are:

- GET /settings

- PUT /settings/replace

- PUT /settings/azure/replace

- PUT /settings/aws/replace

but you can customize the routes by providing your own route templates:

```csharp
app.MapGetOnTheFlySettings("/my-custom-route")
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapPutReplaceOnTheFlySettings("/my-custom-route/replace")
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapAzurePutReplaceOnTheFlySettings("/my-custom-route/azure/replace")
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.

app.MapAWSPutReplaceOnTheFlySettings("/my-custom-route/aws/replace")
   .RequireAuthorization(); // Provide your own authorization policy here
                            // or remove this line to allow anonymous access.
```

### Get settings

![Sample Screenshot](Images/GetSettings.png)

### Replace settings

![Sample Screenshot](Images/PutSettings.png)

When using the Azure/AWS PUT endpoint, all setting values must be strings.

These endpoints are meant to automate fetching and updating settings from Azure Key Vault/AWS Secret Manager which store string values.

![Sample Screenshot](Images/PutSettings_Azure_AWS.png)

[Table of Contents](#table-of-contents)

## Clients for endpoints

Clients are provided for interacting with the endpoints.

### .NET Client for endpoints

A .NET Client library is provided for interacting with the endpoints.

Read [more](/OnTheFlySettings.Client).

[Client tests](/OnTheFlySettings.Tests/OnTheFlySettingsClientTests.cs)

### .NET Azure Client for endpoints

A .NET Azure Client library is provided for interacting with the endpoints.

Read [more](/OnTheFlySettings.AzureKeyVault.Client).

[Client tests](/OnTheFlySettings.Tests/OnTheFlySettingsAzureClientTests.cs)

### .NET AWS Client for endpoints

A .NET AWS Client library is provided for interacting with the endpoints.

Read [more](/OnTheFlySettings.AWSSecretManager.Client).

[Client tests](/OnTheFlySettings.Tests/OnTheFlySettingsAWSClientTests.cs)

[Table of Contents](#table-of-contents)

### Azure Functions Client for endpoints

A .NET Azure Functions Client library is provided for updating the target API/App settings when the underlying secret in Azure Key Vault is updated.

Read [more](/OnTheFlySettings.AzureFunctions).

[Table of Contents](#table-of-contents)

### AWS Lambda Client for endpoints

A .NET AWS Lambda Client library is provided for updating the target API/App settings when the underlying secret in AWS Secrets Manager is updated.

Read [more](/OnTheFlySettings.AWSLambda).

[Table of Contents](#table-of-contents)