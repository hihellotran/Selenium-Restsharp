

using RestSharp;
namespace Test.Core.API
{
    public class APIClient
    {
        private readonly RestClient _client;
        public APIClient(string baseUrl)
        {
            var options = new RestClientOptions(baseUrl);
            _client = new RestClient(options);
        }

        public async Task<RestResponse> ExecuteRequestAsync(string endpoint, Method method, object body = null, string token = null)
        {
            var request = new RestRequest(endpoint, method);
            request.AddHeader("Accept", "application/json");

            if (body != null) request.AddJsonBody(body);
            if (!string.IsNullOrEmpty(token)) request.AddHeader("Authorization", $"Bearer {token}");

            return await _client.ExecuteAsync(request);
        }

    }
}