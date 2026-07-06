using FluentAssertions;
using Newtonsoft.Json;
using System.Net;
using Test.Core.Utilities;
using Test.Services.Models.Responses;
using Test.Core.Reports;

namespace TestDemo.APITests.Tests.AccountTest;

[TestFixture]
public class GetUserTests : BaseTest
{
    [Test]
    public async Task GetUserSuccessfully()
    {
        string accessToken = await GetAccessToken();

        var userData = JsonHelper.ReadFromJsonFile<UserResponse>(@"Resources\TestData\PositiveCase\UserData.json");

        var response = await AccountService.GetUserAsync(userData.UserId, accessToken);

        var userResponse = JsonConvert.DeserializeObject<UserResponse>(response.Content!);

        bool isValid = JsonSchemaValidator.IsValid(response.Content!, @"Resources\Schema\UserSchema.json");

        isValid.Should().BeTrue();

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        userResponse.Should().NotBeNull();

        userResponse!.UserId.Should().Be(userData.UserId);

        userResponse.Username.Should().Be(userData.Username);

        userResponse.Username.Should().NotBeNullOrEmpty();

        userResponse.Books.Should().NotBeNull();

        ReportManager.LogInfo("API Response: " + response.Content);

        ReportManager.LogJson(response.Content!);
    }
    
    [Test]
    public async Task GetUserReturnsNotFoundForInvalidUserId()
    {
        string accessToken = await GetAccessToken();

        var negativeUserData = JsonHelper.ReadFromJsonFile<UserResponse>(@"Resources\TestData\NegativeCase/NegativeUserData.json");

        var response = await AccountService.GetUserAsync(negativeUserData.UserId, accessToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        ReportManager.LogInfo("API Response: " + response.Content);

        ReportManager.LogJson(response.Content!);
    }
}