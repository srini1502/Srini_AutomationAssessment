using RestSharp;

namespace AutomationExercise.Api;

public sealed class ProductApiClient
{
    private readonly RestClient _client;

    public ProductApiClient()
    {
        _client = new RestClient(Configuration.ApiBaseUrl);
    }

    public Task<RestResponse> GetProductsAsync() =>
        _client.ExecuteAsync(new RestRequest("productsList", Method.Get));

    public async Task<RestResponse> SearchProductAsync(string searchTerm)
    {
        var request = new RestRequest("searchProduct", Method.Post);
        request.AddParameter("search_product", searchTerm);
        return await _client.ExecuteAsync(request);
    }
}
