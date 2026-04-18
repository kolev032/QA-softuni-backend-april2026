using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using MovieCatalogTests.DTOs;
using System.Net;

namespace MovieCatalogTests.Tests
{
    [TestFixture]
    public class MovieTests
    {
        private RestClient _client;
        private static string CreatedMovieId;

        private const string BaseUrl = "http://144.91.123.158:5000/api";
        private const string Email = "kolev@abv.bg";
        private const string Password = "123456";

        [OneTimeSetUp]
        public void Setup()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new { email = Email, password = Password });
            var loginResponse = loginClient.Execute<LoginResponseDto>(loginRequest);
            var token = loginResponse.Data.AccessToken;

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };
            _client = new RestClient(options);
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _client.Dispose();
        }

        [Test, Order(1)]
        public void CreateMovie_WithValidData_ReturnsSuccess()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);
            request.AddJsonBody(new
            {
                title = "Test Movie",
                description = "Test Description"
            });
            var response = _client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data.Movie, Is.Not.Null);
            Assert.That(response.Data.Movie.Id, Is.Not.Null.And.Not.Empty);
            Assert.That(response.Data.Msg, Is.EqualTo("Movie created successfully!"));

            CreatedMovieId = response.Data.Movie.Id;
        }

        [Test, Order(2)]
        public void EditMovie_WithValidId_ReturnsSuccess()
        {
            var request = new RestRequest("/Movie/Edit", Method.Put);
            request.AddQueryParameter("movieId", CreatedMovieId);
            request.AddJsonBody(new
            {
                title = "Edited Movie",
                description = "Edited Description"
            });
            var response = _client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data.Msg, Is.EqualTo("Movie edited successfully!"));
        }

        [Test, Order(3)]
        public void GetAllMovies_ReturnsNonEmptyList()
        {
            var request = new RestRequest("/Catalog/All", Method.Get);
            var response = _client.Execute<List<MovieDto>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteMovie_WithValidId_ReturnsSuccess()
        {
            var request = new RestRequest("/Movie/Delete", Method.Delete);
            request.AddQueryParameter("movieId", CreatedMovieId);
            var response = _client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data.Msg, Is.EqualTo("Movie deleted successfully!"));
        }

        [Test, Order(5)]
        public void CreateMovie_WithMissingFields_ReturnsBadRequest()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);
            request.AddJsonBody(new { });
            var response = _client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditMovie_WithNonExistingId_ReturnsBadRequest()
        {
            var request = new RestRequest("/Movie/Edit", Method.Put);
            request.AddQueryParameter("movieId", "nonexistentid123");
            request.AddJsonBody(new
            {
                title = "Nonexistent Movie",
                description = "Nonexistent Description"
            });
            var response = _client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data.Msg, Is.EqualTo("Unable to edit the movie! Check the movieId parameter or user verification!"));
        }

        [Test, Order(7)]
        public void DeleteMovie_WithNonExistingId_ReturnsBadRequest()
        {
            var request = new RestRequest("/Movie/Delete", Method.Delete);
            request.AddQueryParameter("movieId", "nonexistentid123");
            var response = _client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data.Msg, Is.EqualTo("Unable to delete the movie! Check the movieId parameter or user verification!"));
        }
    }
}
