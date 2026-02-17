using System.Text.Json;
using System.Text.Json.Serialization;
using NewProject32.Collectors.DTO;
using NewProject32.Collectors.Interfaces;

namespace NewProject32.Collectors
{
    public class VaultwardenCollector : IVersionCollector
    {
        private readonly HttpClient _httpClient;
        public string ProductName => "Vaultwarden";

        public VaultwardenCollector (HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://api.github.com/repos/dani-garcia/vaultwarden/");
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
}
