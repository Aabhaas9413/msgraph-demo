using System;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Graph;


var scopes = new[] { "User.Read" };
var tenantId = "31fc60b9-2e39-45a7-af13-1a7d0c093080";
var clientId = "2b26ccd0-258d-4ef5-9618-053e056a94b0"; // Application (client) ID

var options = new DeviceCodeCredentialOptions
{
    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud,
    TenantId = tenantId,
    ClientId = clientId,
    DeviceCodeCallback = (code, cancel) =>
    {
        Console.WriteLine(code.Message);
        return Task.CompletedTask;
    }
};

var deviceCodeCredential = new DeviceCodeCredential(options); //authenticate user via device code flow
var graphClient = new GraphServiceClient(deviceCodeCredential, scopes);

var user = await graphClient.Me.GetAsync();
Console.WriteLine($"Hello, {user.DisplayName}");