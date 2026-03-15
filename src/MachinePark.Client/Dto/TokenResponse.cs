using System.Text.Json.Serialization;

namespace MachinePark.Client.Dto;

public record TokenResponse
{
    public required string Token { get; set; }

    [JsonPropertyName("refresh_token")]
    public required string RefreshToken { get; set; }
}
