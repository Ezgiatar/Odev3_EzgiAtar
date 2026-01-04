using Newtonsoft.Json;

namespace Odev3_EzgiAtar.Models
{
    public class Currency
    {
        public string? Name { get; set; }

        [JsonProperty("Alış")]
        public string? Buying { get; set; }

        [JsonProperty("Satış")]
        public string? Selling { get; set; }

        [JsonProperty("Değişim")]
        public string? Change { get; set; }

        // Change null ise hata vermemesi için kontrol ekledik
        public string DirectionIcon => (Change != null && Change.Contains('-')) ? "⬇" : "⬆";
        public string DirectionColor => (Change != null && Change.Contains('-')) ? "Red" : "Green";
    }
}