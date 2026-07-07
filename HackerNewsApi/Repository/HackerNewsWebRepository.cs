using HackerNewsApi.Models;
using Newtonsoft.Json;

namespace HackerNewsApi.Repository
{
    public class HackerNewsWebRepository : IHackerNewsWebRepository
    {
        private readonly ILogger<HackerNewsWebRepository> logger;
        private readonly HttpClient httpClient;

        public HackerNewsWebRepository(ILogger<HackerNewsWebRepository> logger, HttpClient httpClient)
        {
            this.logger = logger;
            this.httpClient = httpClient;
        }

        public async Task<HackerNews> GetHackerNewsAsync(int id)
        {
            logger.LogInformation("Fetching Hacker News API item with ID: {ItemId}", id);

            var response = await GetHttpResponse($"{Consts.HackerNewsApiBaseUrl}item/{id}.json");
            var hackerNewsJsonString = await response.Content.ReadAsStringAsync();
            var hackerNewsItem = JsonConvert.DeserializeObject<HackerNews>(hackerNewsJsonString);

            if (hackerNewsItem == null)
            {
                throw new Exception("Failed to deserialize Hacker News item.");
            }

            return hackerNewsItem;
        }

        public async Task<IList<HackerNews>> GetHackerNewsAsync(IList<int> ids)
        {
            IList<HackerNews> hackerNewsItems = new List<HackerNews>();

            foreach (var id in ids)
            {
                var item = await GetHackerNewsAsync(id);
                
                hackerNewsItems.Add(item);
            }

            return hackerNewsItems;
        }

        public async Task<IList<int>> GetTopStoriesAsync()
        {
            logger.LogInformation("Fetching top stories from Hacker News API.");

            var response = await GetHttpResponse($"{Consts.HackerNewsApiBaseUrl}beststories.json");

            var topStoriesJsonString = await response.Content.ReadAsStringAsync();
            var topStoriesIds = JsonConvert.DeserializeObject<List<int>>(topStoriesJsonString);

            if (topStoriesIds == null)
            {
                throw new Exception("Failed to deserialize best stories IDs.");
            }

            return topStoriesIds;
        }

        private async Task<HttpResponseMessage> GetHttpResponse(string url)
        {
            try
            {
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                return response;
            }
            catch (Exception e)
            {
                logger.LogError(e, "An error occurred while making HTTP request to {Url}", url);
                throw;
            }
        }
    }
}
