using Newtonsoft.Json;

namespace Odev3_EzgiAtar.Models
{
    public class RssRoot
    {
        public List<NewsItem>? items { get; set; }
    }

    public class NewsItem
    {
        public string? title { get; set; }
        public string? pubDate { get; set; }
        public string? link { get; set; }
        public string? description { get; set; }
        public string? author { get; set; }

        public Enclosure? enclosure { get; set; }
        public string? thumbnail { get; set; }

        public string ImageUrl => enclosure?.link ?? thumbnail ?? "dotnet_bot.png";
    }

    public class Enclosure
    {
        public string? link { get; set; }
    }
}