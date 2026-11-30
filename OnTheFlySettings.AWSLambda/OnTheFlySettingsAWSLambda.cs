using Amazon.Lambda.CloudWatchEvents;
using Amazon.Lambda.Core;
using OnTheFlySettings.AWSSecretManager.Client;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace OnTheFlySettings.AWSLambda;

public class OnTheFlySettingsAWSLambda
{
    private readonly IOnTheFlySettingsClient _onTheFlySettingsClient;
    private readonly ClientSettings _clientSettings;

    public OnTheFlySettingsAWSLambda(IOnTheFlySettingsClient onTheFlySettingsClient, ClientSettings clientSettings)
    {
        _onTheFlySettingsClient = onTheFlySettingsClient ?? throw new ArgumentNullException(nameof(onTheFlySettingsClient));
        _clientSettings = clientSettings ?? throw new ArgumentNullException(nameof(clientSettings));
    }

    public async Task FunctionHandler(CloudWatchEvent<SecretsManagerCloudTrailDetail> evnt, ILambdaContext context)
    {
        context.Logger.LogInformation($"Received CloudWatch event: {JsonSerializer.Serialize(evnt)}");
        context.Logger.LogInformation($"Event Source: {evnt.Source}");
        context.Logger.LogInformation($"Detail Type: {evnt.DetailType}");

        if (evnt.Detail == null)
        {
            context.Logger.LogWarning("Event detail was null.");
            return;
        }

        var eventName = evnt.Detail.EventName;
        var secretId = evnt.Detail.RequestParameters?.SecretId
                       ?? evnt.Detail.ResponseElements?.Arn
                       ?? "Unknown";

        context.Logger.LogInformation($"Secrets Manager Action: {eventName} | Secret: {secretId}");

        switch (eventName)
        {
            case "PutSecretValue":
            case "UpdateSecret":
                context.Logger.LogInformation($"Secret '{secretId}' was updated. Triggering downstream sync...");
                await SyncSecretToOnTheFlySettingsAsync(secretId, context);
                break;
        }
    }

    private async Task SyncSecretToOnTheFlySettingsAsync(string secretId, ILambdaContext context)
    {
        try
        {
            context.Logger.LogInformation($"Syncing secret '{secretId}' to OnTheFlySettings...");

            var secretName = Regex.Match(secretId, @"^.*?secret\:(?<name>.*)\-.*$").Groups["name"].Value;

            context.Logger.LogInformation($"Extracted secret name: {secretName}");

            if (!string.Equals(secretName, _clientSettings.AWS.SecretId, StringComparison.OrdinalIgnoreCase))
            {
                context.Logger.LogInformation($"Secret '{secretName}' does not match configured SecretId '{_clientSettings.AWS.SecretId}'. Skipping sync...");
                return;
            }

            context.Logger.LogInformation($"Fetching all secrets from AWS Secrets Manager for secret '{secretId}'...");

            var settings = await _onTheFlySettingsClient.GetAllAWSSecretManagerSecretsAsync();

            context.Logger.LogInformation($"Retrieved {settings.Count} secrets for '{secretId}'.");

            if (settings != null)
            {
                context.Logger.LogInformation($"Successfully retrieved secrets for '{secretId}'. Updating OnTheFlySettings...");
                context.Logger.LogInformation($"Secrets: {settings.Count}");
                await _onTheFlySettingsClient.ReplaceSettingsAsync(settings);
                context.Logger.LogInformation($"OnTheFlySettings updated successfully for '{secretId}'.");
            }
            else
            {
                context.Logger.LogWarning($"No secrets found for '{secretId}'.");
            }
        }
        catch (Exception ex)
        {
            context.Logger.LogError($"Error syncing secret '{secretId}' to OnTheFlySettings: {ex.ToString()}");
        }
    }
}

public class SecretsManagerCloudTrailDetail
{
    [JsonPropertyName("eventSource")]
    public string? EventSource { get; set; }

    [JsonPropertyName("eventName")]
    public string? EventName { get; set; }

    [JsonPropertyName("requestParameters")]
    public SecretRequestParameters? RequestParameters { get; set; }

    [JsonPropertyName("responseElements")]
    public SecretResponseElements? ResponseElements { get; set; }
}

public class SecretRequestParameters
{
    [JsonPropertyName("secretId")]
    public string? SecretId { get; set; }
}

public class SecretResponseElements
{
    [JsonPropertyName("arn")]
    public string? Arn { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}