using FluentAssertions;
using Newtonsoft.Json;
using System.Net;
using Test.Core.Utilities;
using Test.Services.Models.Requests;
using Test.Services.Models.Responses;
using Test.Core.Reports;

namespace TestDemo.APITests.Tests.AccountTests;

[TestFixture]
public class GenerateTokenTests : BaseTest
{
    [Test]
    public async Task GenerateTokenShouldTokenSuccessfully()
    {
        var generateTokenRequest =JsonHelper.ReadFromJsonFile<GenerateTokenRequest>( @"Resources\TestData\GenerateToken.json");

        var response = await AccountService.GenerateTokenAsync(generateTokenRequest);

        var generateTokenResponse = JsonConvert.DeserializeObject<GenerateTokenResponse>(response.Content!);
        
        ReportManager.LogInfo("API Response: " + response.Content); 
        
        ReportManager.LogJson(response.Content!);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        generateTokenResponse.Should().NotBeNull();

        generateTokenResponse!.Token.Should().NotBeNullOrEmpty();

        generateTokenResponse.Status.Should().Be("Success");
    }
}