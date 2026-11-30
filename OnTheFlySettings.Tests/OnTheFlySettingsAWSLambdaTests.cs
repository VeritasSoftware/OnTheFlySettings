using Amazon.Lambda.CloudWatchEvents;
using Amazon.Lambda.TestUtilities;
using Moq;
using OnTheFlySettings.AWSLambda;
using OnTheFlySettings.AWSSecretManager.Client;
using System.Text.Json;

namespace OnTheFlySettings.Tests
{
    public class OnTheFlySettingsAWSLambdaTests
    {
        [Fact]
        public async Task FunctionHandler_ShouldSyncSecret_WhenSecretIsUpdated()
        {
            // Arrange
            var strCloudWatchEvent = @"
                {
                    ""Version"": ""0"",
                    ""Account"": ""021860012098"",
                    ""Region"": ""ap-southeast-2"",
                    ""Detail"": {
                        ""eventSource"": ""secretsmanager.amazonaws.com"",
                        ""eventName"": ""PutSecretValue"",
                        ""requestParameters"": {
                            ""secretId"": ""arn:aws:secretsmanager:ap-southeast-2:021860012098:secret:MyHealthCheckBasicSettings-ShKkRK""
                        },
                        ""responseElements"": {
                            ""arn"": ""arn:aws:secretsmanager:ap-southeast-2:021860012098:secret:MyHealthCheckBasicSettings-ShKkRK"",
                            ""name"": null
                        }
                    },
                    ""detail-type"": ""AWS API Call via CloudTrail"",
                    ""Source"": ""aws.secretsmanager"",
                    ""Time"": ""2026-11-30T04:28:57Z"",
                    ""Id"": ""ff608ba5-b078-8667-eff7-1f23d3289656"",
                    ""Resources"": []
                }
                ";            


            var cloudWatchEvent = JsonSerializer.Deserialize<CloudWatchEvent<SecretsManagerCloudTrailDetail>>(strCloudWatchEvent);

            var context = new TestLambdaContext();

            var onTheFlySettingsClientMock = new Mock<IOnTheFlySettingsClient>();
            onTheFlySettingsClientMock.Setup(x => x.GetAllAWSSecretManagerSecretsAsync())
            .ReturnsAsync(new Dictionary<string, string>
            {
                { "HealthCheckIntervalCronExpression", "*/60 * * * *" },
                { "HealthCheckServerHubUrl", "https://localhost:5001/newlivehealthcheckshub" },
                { "HealthCheckIntervalInMinutes", "60" },
                { "PublishOnlyWhenNotHealthy", "true"},
                { "AddHealthCheckMiddleware", "true"}
            });
            onTheFlySettingsClientMock.Setup(x => x.ReplaceSettingsAsync(It.IsAny<IDictionary<string, string>>()))
                                      .ReturnsAsync(true);

            var clientSettings = new ClientSettings
            { 
                BaseUrl = "https://localhost:7277",
                AWS = new AWS
                {
                    SecretId = "MyHealthCheckBasicSettings",
                    Region = "ap-southeast-2",
                    UseDefaultAWSCredentialChain = true
                }
            };

            var lambdaFunction = new OnTheFlySettingsAWSLambda(onTheFlySettingsClientMock.Object, clientSettings);

            // Act
            await lambdaFunction.FunctionHandler(cloudWatchEvent!, context);

            // Assert
            onTheFlySettingsClientMock.Verify(c => c.GetAllAWSSecretManagerSecretsAsync(), Times.Once);
            onTheFlySettingsClientMock.Verify(c => c.ReplaceSettingsAsync(It.IsAny<IDictionary<string, string>>()), Times.Once);
        }

        // Only update when secret name in event matches configured secret name
        // Event secret name is TestSecret while configured is MyHealthCheckBasicSettings
        // Do not sync
        [Fact]
        public async Task FunctionHandler_ShouldNotSyncSecret_WhenSecretIsUpdated_DifferentSecretName()
        {            
            // Arrange
            var strCloudWatchEvent = @"
                {
                    ""Version"": ""0"",
                    ""Account"": ""021860012098"",
                    ""Region"": ""ap-southeast-2"",
                    ""Detail"": {
                        ""eventSource"": ""secretsmanager.amazonaws.com"",
                        ""eventName"": ""PutSecretValue"",
                        ""requestParameters"": {
                            ""secretId"": ""arn:aws:secretsmanager:ap-southeast-2:021860012098:secret:TestSecret-KG4S9x""
                        },
                        ""responseElements"": {
                            ""arn"": ""arn:aws:secretsmanager:ap-southeast-2:021860012098:secret:TestSecret-KG4S9x"",
                            ""name"": null
                        }
                    },
                    ""detail-type"": ""AWS API Call via CloudTrail"",
                    ""Source"": ""aws.secretsmanager"",
                    ""Time"": ""2026-11-30T04:29:10Z"",
                    ""Id"": ""4b94339a-7e0c-3dda-99a3-9982ee9f03cf"",
                    ""Resources"": []
                }
                ";

            var cloudWatchEvent = JsonSerializer.Deserialize<CloudWatchEvent<SecretsManagerCloudTrailDetail>>(strCloudWatchEvent);

            var context = new TestLambdaContext();

            var onTheFlySettingsClientMock = new Mock<IOnTheFlySettingsClient>();            

            var clientSettings = new ClientSettings
            {
                BaseUrl = "https://localhost:7277",
                AWS = new AWS
                {      
                    // Configured secret name
                    SecretId = "MyHealthCheckBasicSettings",
                    Region = "ap-southeast-2",
                    UseDefaultAWSCredentialChain = true
                }
            };

            var lambdaFunction = new OnTheFlySettingsAWSLambda(onTheFlySettingsClientMock.Object, clientSettings);

            // Act
            await lambdaFunction.FunctionHandler(cloudWatchEvent!, context);

            // Assert
            onTheFlySettingsClientMock.Verify(c => c.GetAllAWSSecretManagerSecretsAsync(), Times.Never);
            onTheFlySettingsClientMock.Verify(c => c.ReplaceSettingsAsync(It.IsAny<IDictionary<string, string>>()), Times.Never);
        }
    }
}