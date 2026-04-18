using System.Text.Json.Serialization;

namespace MovieCatalogTests.DTOs
{
    public class ApiResponseDto
    {
        [JsonPropertyName("msg")]
        public string Msg { get; set; }
        [JsonPropertyName("movie")]
        public MovieDto Movie { get; set; }
    }
}
