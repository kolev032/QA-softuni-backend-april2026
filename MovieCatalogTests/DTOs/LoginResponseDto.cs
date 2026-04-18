using System.Text.Json.Serialization;

namespace MovieCatalogTests.DTOs
{
    public class LoginResponseDto
    {
        [JsonPropertyName("accessToken")]
        public string AccessToken { get; set; }
    }
}
