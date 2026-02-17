using System.Text.Json;
using System.Text.Json.Serialization;
using NewProject32.Collectors.DTO;
using NewProject32.Collectors.Interfaces;

namespace NewProject32.Collectors
{
    public class FreepbxCollector : IVersionCollector
    {
        private readonly HttpClient _httpClient;
        public string ProductName => "FreePBX";

        public FreepbxCollector(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://api.github.com/repos/FreePBX/");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "VersionCollector");
        }

        public async Task<IReadOnlyCollection<CollectedVersion>> CollectAsync(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync("framework", cancellationToken);
            response.EnsureSuccessStatusCode();

            var releasesinfo = await _httpClient.GetAsync("framework/tags", cancellationToken);
            
            releasesinfo.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var releasesDateAndURL = await JsonSerializer.DeserializeAsync<InfoAboutUrlAndPushed>(stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, cancellationToken);

            await using var streamVersion = await releasesinfo.Content.ReadAsStreamAsync(cancellationToken);
            
            var releasesVersion = await JsonSerializer.DeserializeAsync<List<InfoAboutVersion>>(streamVersion,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, cancellationToken);

            return releasesVersion?.Select(r => new CollectedVersion
            {
                Version = r.Name,
                ReleaseDate = releasesDateAndURL.PushedAt,
                SourceUrl = releasesDateAndURL.Url
            }).ToList() ?? new List<CollectedVersion>();
        }

        private class InfoAboutUrlAndPushed
        {
            [JsonPropertyName("url")]
            public string? Url { get; set; }

            [JsonPropertyName("pushed_at")]
            public DateTime PushedAt { get; set; }
        }

        private class InfoAboutVersion
        {
            [JsonPropertyName("name")]
            public string? Name { get; set; }
        }
    }
}
