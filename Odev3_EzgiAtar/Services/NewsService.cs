using Newtonsoft.Json;
using Odev3_EzgiAtar.Models;

namespace Odev3_EzgiAtar.Services
{
    public class NewsService
    {
        // RSS linkini JSON'a çeviren servis
        private const string BaseUrl = "https://api.rss2json.com/v1/api.json?rss_url=";

        public async Task<List<NewsItem>> GetNewsAsync(string categoryUrl)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // URL'yi oluşturuyoruz
                    var finalUrl = BaseUrl + categoryUrl;

                    var json = await client.GetStringAsync(finalUrl);
                    var root = JsonConvert.DeserializeObject<RssRoot>(json);

                    return root?.items ?? new List<NewsItem>();
                }
            }
            catch
            {
                return new List<NewsItem>();
            }
        }
    }
}