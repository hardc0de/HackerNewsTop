
using HackerNewsApi.Controllers;
using HackerNewsApi.Models;
using HackerNewsApi.DTOs;
using HackerNewsApi.Repository;
using Microsoft.Extensions.Options;

namespace HackerNewsApi.Services
{
    public class HackerNewsService
    {
        private readonly IHackerNewsWebRepository webRepository;
        private readonly ILogger<HackerNewsController> logger;

        public HackerNewsService(IHackerNewsWebRepository webRepository,
            ILogger<HackerNewsController> logger)
        {
            this.webRepository = webRepository;
            this.logger = logger;
        }

        public async Task<IEnumerable<HackerNewsDTO>> GetTopStoriesAsync(int? count)
        {
            //var result = new List<HackerNews>();
            int storyCount = Math.Min(Math.Max(count ?? 10, 1), 50);

            var initialIds = await webRepository.GetTopStoriesAsync();
            var ids = initialIds.Take(storyCount).ToList();

            var result = await webRepository.GetHackerNewsAsync(ids);

            return [.. result.OrderByDescending(x => x.Score).Select(x => new HackerNewsDTO
            {
                Title = x.Title,
                Uri = x.Uri,
                PostedBy = x.PostedBy,
                Time = x.Time?.ToLocalTime().ToString("O"),
                Score = x.Score,
                CommentCount = x.CommentCount
            })];
        }
    }
}
