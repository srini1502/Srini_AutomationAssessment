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
        _client.ExecuteAsync(new RestRequest("/products", Method.Get));

    public Task<RestResponse> SearchProductAsync(string searchTerm)
    {
        var request = new RestRequest("/search", Method.Post);
        request.AddParameter("search_product", searchTerm);
        return _client.ExecuteAsync(request);
    }
}
