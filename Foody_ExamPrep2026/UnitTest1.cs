using Foody_ExamPrep2026.DTOs;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;

namespace Foody_ExamPrep2026
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:81";
        private const string Username = "MPashova";
        private const string Password = "mihaela123";

        private static RestClient? client = null;
        public static string? CreatedFoodId { get; private set; }

        [OneTimeSetUp]

        public async Task Authenticate()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new 
            { 
              username = Username, 
              password = Password 
            });
            RestResponse<AuthenticationDTO> loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);
            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to authenticate");
            Assert.That(loginResponse.Data.AccessToken, Is.Not.Null.And.Not.Empty, "Access token is null or empty");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(loginResponse.Data.AccessToken)
            });
        }

        [OneTimeTearDown]

        public void DisposeClient()
        {
            client?.Dispose();
        }


        [Test, Order(1)]
        public async Task CreateNewFood_WithRequiredFields_ShouldSucceed()
        {
            var request = new RestRequest("/api/Food/Create", Method.Post);
            request.AddJsonBody(new FoodDTO
            {
                Name = "Test Food",
                Description = "Food created by the automated test",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), response.Content);
            Assert.That(response.Data?.FoodId, Is.Not.Null.And.Not.Empty);
            CreatedFoodId = response.Data!.FoodId;
        }

        [Test, Order(2)]
        public async Task EditCreatedFoodTitle_ShouldSucceed()
        {
            var request = new RestRequest("/api/Food/Edit/{foodId}", Method.Patch)
                .AddUrlSegment("foodId", CreatedFoodId!);
            request.AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Updated Test Food"
                }
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public async Task GetAllFoods()
        {
            var request = new RestRequest("/api/Food/All", Method.Get);

            RestResponse<List<FoodDTO>> response = await client!.ExecuteAsync<List<FoodDTO>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data, Is.Not.Null, "The response body should contain an array of foods");
            Assert.That(response.Data!.Count, Is.GreaterThan(0), "The foods array should contain at least one item");
        }

        [Test, Order(4)]
        public async Task DeleteEditedFood_ShouldSucceed()
        {
            var request = new RestRequest("/api/Food/Delete/{foodId}", Method.Delete)
                .AddUrlSegment("foodId", CreatedFoodId!);

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public async Task CreateFoodWithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Food/Create", Method.Post);
            request.AddJsonBody(new { url = "" });

            RestResponse response = await client!.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        }

        [Test, Order(6)]
        public async Task EditNonExistingFood_ShouldReturnNotFound()
        {
            var request = new RestRequest("/api/Food/Edit/{foodId}", Method.Patch)
                .AddUrlSegment("foodId", Guid.NewGuid().ToString());
            request.AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Updated Non-existing Food"
                }
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("No food revues..."));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingFood_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Food/Delete/{foodId}", Method.Delete)
                .AddUrlSegment("foodId", Guid.NewGuid().ToString());

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Unable to delete this food revue!"));
        }
    }
}
