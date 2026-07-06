using RestSharp;
using Test.Core.API;
using Test.Core.Utilities;

namespace Test.Services.Services;

public class AccountService
{
    private readonly APIClient _apiClient;

    public AccountService()
    {
        _apiClient = new APIClient( ConfigReader.BaseUrl);
    }

    public async Task<RestResponse> GenerateTokenAsync(object requestBody)
    {
        return await _apiClient.ExecuteRequestAsync("/Account/v1/GenerateToken",Method.Post,requestBody);
    }

    public async Task<RestResponse> GetUserAsync(string userId,string token)
    {
        return await _apiClient.ExecuteRequestAsync( $"/Account/v1/User/{userId}",Method.Get,token: token);
    }
}