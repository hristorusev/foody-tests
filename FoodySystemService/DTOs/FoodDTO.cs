using System.Text.Json.Serialization;

namespace FoodySystemService.DTOs
{
    public class FoodDTO
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string? Url { get; set; }

    }
}
