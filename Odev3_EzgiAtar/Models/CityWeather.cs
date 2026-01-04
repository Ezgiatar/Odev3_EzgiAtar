namespace Odev3_EzgiAtar.Models
{
    public class CityWeather
    {
        public string? DisplayName { get; set; }
        public string? NormalizedName { get; set; }

        // GÜZELLEŞTİRME: "tahmin-show-2" kullanarak ikonlu ve renkli görünüm sağladık
        public string WidgetUrl => $"https://www.mgm.gov.tr/sunum/tahmin-show-2.aspx?m={NormalizedName}&basla=1&bitir=5&rC=111&rZ=fff";
    }
}