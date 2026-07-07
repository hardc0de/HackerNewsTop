using HackerNewsApi.DTOs;
using HackerNewsApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HackerNewsApi.Controllers
{
    [ApiController]
    [Route("HackerNews")]
    public class HackerNewsController : ControllerBase
    {
        private readonly HackerNewsService hackerNewsService;
        private readonly ILogger<HackerNewsController> logger;

        public HackerNewsController(HackerNewsService hackerNewsService, ILogger<HackerNewsController> logger)
        {
            this.hackerNewsService = hackerNewsService;
            this.logger = logger;
        }

        [HttpGet]
        [Route("{count?}")]
        public async Task<ActionResult<IEnumerable<HackerNewsDTO>>> Get(int? count)
        {
            try
            {
                var stories = await hackerNewsService.GetTopStoriesAsync(count);
                return Ok(stories);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error fetching top stories");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
