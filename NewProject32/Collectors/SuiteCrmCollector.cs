using System.Text.Json;
using System.Text.Json.Serialization;
using NewProject32.Collectors.DTO;
using NewProject32.Collectors.Interfaces;

public class SuiteCrmCollector : IVersionCollector
{
    private readonly HttpClient _httpClient;
    public string ProductName => "SuiteCRM";

    public SuiteCrmCollector(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.github.com/repos/salesagility/SuiteCRM/");
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "VersionCollector");
    }

    public async Task<IReadOnlyCollection<CollectedVersion>> CollectAsync(CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync("releases", cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var releases = await JsonSerializer.DeserializeAsync<List<GitHubRelease>>(stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, cancellationToken);

        return releases?.Select(r => new CollectedVersion
        {
            Version = r.TagName?.TrimStart('v'),
            ReleaseDate = r.PublishedAt,
            SourceUrl = r.HtmlUrl
        }).ToList() ?? new List<CollectedVersion>();
    }

    private class GitHubRelease
    {
        [JsonPropertyName("tag_name")]
        public string? TagName { get; set; }

        [JsonPropertyName("published_at")]
        public DateTime PublishedAt { get; set; }

        [JsonPropertyName("html_url")]
        public string? HtmlUrl { get; set; }
    }
}
