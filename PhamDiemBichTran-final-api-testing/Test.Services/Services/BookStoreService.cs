using RestSharp;
using Test.Core.API;
using Test.Core.Utilities;
using Test.Services.Models.Requests;

namespace Test.Services.Services;

public class BookStoreService
{
    private readonly APIClient _apiClient;

    public BookStoreService()
    {
        _apiClient = new APIClient(ConfigReader.BaseUrl);
    }

    public async Task<RestResponse> AddBookAsync(AddBookRequest request, string token=null)
    {
        return await _apiClient.ExecuteRequestAsync("/BookStore/v1/Books", Method.Post, request, token);
    }

    public async Task<RestResponse> DeleteBookAsync(DeleteBookRequest request, string token)
    {
        return await _apiClient.ExecuteRequestAsync("/BookStore/v1/Book", Method.Delete, request, token);
    }

    public async Task<RestResponse> ReplaceBookAsync(string oldIsbn, ReplaceBookRequest request, string token)
    {
        return await _apiClient.ExecuteRequestAsync($"/BookStore/v1/Books/{oldIsbn}", Method.Put, request, token);
    }
}