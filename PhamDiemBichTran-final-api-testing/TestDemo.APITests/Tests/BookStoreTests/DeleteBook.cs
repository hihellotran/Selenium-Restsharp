using FluentAssertions;
using Newtonsoft.Json;
using System.Net;
using Test.Core.Utilities;
using Test.Services.Models.Requests;
using Test.Services.Models.Responses;
using Test.Core.Reports;
namespace TestDemo.APITests.Tests.BookStoreTests;

[TestFixture]
public class DeleteBookTests : BaseTest
{
    [Test]
    public async Task DeleteBookSuccessfully()
    {
        var request = JsonHelper.ReadFromJsonFile<DeleteBookRequest>(@"Resources\TestData\PositiveCase\DeleteBook.json");

        var token = await GetAccessToken();

        var response = await BookStoreService.DeleteBookAsync(request, token);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        ReportManager.LogInfo("API Response: " + response.Content);

        ReportManager.LogJson(response.Content!);
    }

    [Test]
    public async Task DeleteBookReturnsBadRequestWhenIsbnIsInvalid()
    {
        string accessToken = await GetAccessToken();

        var deleteBookRequest = JsonHelper.ReadFromJsonFile<DeleteBookRequest>(@"Resources\TestData\NegativeCase\NegativeDeleteBook.json");

        var response = await BookStoreService.DeleteBookAsync(deleteBookRequest,accessToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        response.Content.Should().NotBeNullOrEmpty();

        ReportManager.LogJson(response.Content!);
    }
}