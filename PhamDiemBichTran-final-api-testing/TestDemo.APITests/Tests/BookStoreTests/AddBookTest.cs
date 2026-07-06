using FluentAssertions;
using Newtonsoft.Json;
using System.Net;
using Test.Core.Utilities;
using Test.Services.Models.Requests;
using Test.Services.Models.Responses;
using Test.Core.Reports;

namespace TestDemo.APITests.Tests.BookStoreTests;

[TestFixture]
public class AddBookTest : BaseTest
{
    [Test]
    public async Task AddBookSuccessfully()
    {
        string accessToken = await GetAccessToken();

        var addBookRequest =JsonHelper.ReadFromJsonFile<AddBookRequest>(@"Resources\TestData\PositiveCase\AddBook.json");


        var response =await BookStoreService.AddBookAsync(addBookRequest,accessToken);

        var addBookResponse =JsonConvert.DeserializeObject<AddBookResponse>(response.Content!);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        addBookResponse.Should().NotBeNull();

        addBookResponse!.Books.Should().NotBeEmpty();

        addBookResponse.Books[0].Isbn.Should().Be("9781449325862");
        
        ReportManager.LogInfo("API Response: " + response.Content);
        
        ReportManager.LogJson(response.Content!);
    }

    [Test]
    public async Task AddBookReturnsBadRequestWhenIsbnIsInvalid()
    {
        string accessToken = await GetAccessToken();

        var addBookRequest = JsonHelper.ReadFromJsonFile<AddBookRequest>(@"Resources\TestData\NegativeCase\NegativeAddBook.json");

        var response = await BookStoreService.AddBookAsync(addBookRequest, accessToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        response.Content.Should().NotBeNullOrEmpty();

        ReportManager.LogJson(response.Content!);
    }
    
}