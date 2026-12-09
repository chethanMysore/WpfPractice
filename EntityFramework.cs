using System.Text.Json.Serialization;

public class PlainResponse
{
    public string? Message { get; set; }
}

public class EdgeBoundaryRequest
{
    [JsonPropertyName("img_data")]
    public required string ImgData { get; set; }

    [JsonPropertyName("img_mime_type")]
    public required string ImgMimeType { get; set; }
}

public class EdgeBoundaryResponse
{
    [JsonPropertyName("op_img")]
    public string? OpImg { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

public enum ImgSource
{
    Uri,
    Base64Str,
}
