using HackerNewsApi.Models;

namespace HackerNewsApi.Repository
{
    public interface IHackerNewsWebRepository
    {
        Task<HackerNews> GetHackerNewsAsync(int id);

        Task<IList<HackerNews>> GetHackerNewsAsync(IList<int> ids);

        Task<IList<int>> GetTopStoriesAsync();
    }
}
