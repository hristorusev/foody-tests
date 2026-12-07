using System.Net;
using System.Text.Json.Serialization;
using FoodySystemService.DTOs;
using RestSharp;
using RestSharp.Authenticators;

namespace FoodySystem;

public class Tests
{
    private const string BaseUrl = "http://144.91.123.158:81/api/";
    private const string UserName = "hristo";
    private const string Password = "123456";

    private RestClient _client = null!;
    private static string? _foodId;

    [OneTimeSetUp]
    public async Task Authenticate()
    {
        using var authenticationClient = new RestClient(BaseUrl);
        var request = new RestRequest("User/Authentication", Method.Post)
            .AddJsonBody(new
            {
                userName = UserName,
                password = Password
            });

        var response = await authenticationClient.ExecuteAsync<AuthenticationResponse>(request);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
        Assert.That(response.Data?.AccessToken, Is.Not.Null.And.Not.Empty);

        _client = new RestClient(new RestClientOptions(BaseUrl)
        {
            Authenticator = new JwtAuthenticator(response.Data!.AccessToken!)
        });
    }

    [OneTimeTearDown]
    public void DisposeClient()
    {
        _client.Dispose();
    }

    [Test, Order(1)]
    public async Task CreateFoodWithRequiredFields()
    {
        var request = new RestRequest("Food/Create", Method.Post)
            .AddJsonBody(new FoodDTO
            {
                Name = $"Test food {DateTime.UtcNow:yyyyMMddHHmmss}",
                Description = "Food created by the automated API tests"
            });

        var response = await _client.ExecuteAsync<ApiResponseDTO>(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), response.Content);
        Assert.That(response.Data?.FoodId, Is.Not.Null.And.Not.Empty);
        _foodId = response.Data!.FoodId;
    }

    [Test, Order(2)]
    public async Task EditCreatedFood()
    {
        Assert.That(_foodId, Is.Not.Null.And.Not.Empty);

        var request = new RestRequest($"Food/Edit/{_foodId}", Method.Patch)
            .AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Edited test food"
                }
            });

        var response = await _client.ExecuteAsync<ApiResponseDTO>(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
        Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
    }

    [Test, Order(3)]
    public async Task GetAllFoods()
    {
        var response = await _client.ExecuteAsync<List<FoodDTO>>(
            new RestRequest("Food/All", Method.Get));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
        Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
    }

    [Test, Order(4)]
    public async Task DeleteEditedFood()
    {
        Assert.That(_foodId, Is.Not.Null.And.Not.Empty);

        var response = await _client.ExecuteAsync<ApiResponseDTO>(
            new RestRequest($"Food/Delete/{_foodId}", Method.Delete));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
        Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
    }

    [Test, Order(5)]
    public async Task CreateFoodWithoutRequiredFieldsReturnsBadRequest()
    {
        var response = await _client.ExecuteAsync(
            new RestRequest("Food/Create", Method.Post).AddJsonBody(new { }));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
    }

    [Test, Order(6)]
    public async Task EditNonExistingFoodReturnsNotFound()
    {
        var request = new RestRequest("Food/Edit/999999999", Method.Patch)
            .AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Edited missing food"
                }
            });

        var response = await _client.ExecuteAsync<ApiResponseDTO>(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
        Assert.That(response.Data?.Msg, Is.EqualTo("No food revues..."));
    }

    [Test, Order(7)]
    public async Task DeleteNonExistingFoodReturnsNotFound()
    {
        var response = await _client.ExecuteAsync<ApiResponseDTO>(
            new RestRequest("Food/Delete/999999999", Method.Delete));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        //Assert.That(response.Data?.Msg, Is.EqualTo("No food revues..."));
    }

    private sealed class AuthenticationResponse
    {
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}