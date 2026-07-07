using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace HackerNewsApi.Models
{
    public class HackerNews
    {
        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("url")]
        public string? Uri { get; set; }

        [JsonProperty("by")]
        public string? PostedBy { get; set; }

        [JsonProperty("time")]
        [JsonConverter(typeof(UnixDateTimeConverter))]
        public DateTime? Time { get; set; }

        [JsonProperty("score")]
        public int? Score { get; set; }

        [JsonProperty("descendants")]
        public int? CommentCount { get; set; }
    }
}
