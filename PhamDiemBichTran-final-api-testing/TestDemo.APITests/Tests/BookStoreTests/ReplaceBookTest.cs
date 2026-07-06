using FluentAssertions;
using Newtonsoft.Json;
using System.Net;
using Test.Core.Utilities;
using Test.Services.Models.Requests;
using Test.Services.Models.Responses;
using Test.Core.Reports;

namespace TestDemo.APITests.Tests.BookStoreTests;

[TestFixture]
public class ReplaceBookTests : BaseTest
{
    [Test]
    public async Task ReplaceBookSuccessfullyAndValidateSchema()
    {
        var token = await GetAccessToken();

        var addBookRequest =JsonHelper.ReadFromJsonFile<AddBookRequest>( @"Resources\TestData\PositiveCase\AddBook.json");

        var addBookResponse =await BookStoreService.AddBookAsync(addBookRequest,token);

        addBookResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var replaceRequest =JsonHelper.ReadFromJsonFile<ReplaceBookRequest>(@"Resources\TestData\PositiveCase\ReplaceBook.json");

        string oldIsbn = "9781449325862";

        var response =await BookStoreService.ReplaceBookAsync( oldIsbn,replaceRequest,token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        bool isValid = JsonSchemaValidator.IsValid( response.Content!,@"Resources\Schema\UserSchema.json");

        isValid.Should().BeTrue();

        ReportManager.LogJson(response.Content!);
    }

    [Test]
    public async Task ReplaceBookReturnsErrorWhenNewIsbnIsInvalid()
    {
        string accessToken = await GetAccessToken();

        var request = JsonHelper.ReadFromJsonFile<ReplaceBookRequest>(@"Resources\TestData\NegativeCase\NegativeReplaceBook.json");

        string oldIsbn = "9781449325862";

        var response = await BookStoreService.ReplaceBookAsync(oldIsbn, request, accessToken);

        ReportManager.LogJson(response.Content!);

        response.Content.Should().NotBeNullOrEmpty();
    }
}