using Newtonsoft.Json;
using Odev3_EzgiAtar.Models;

namespace Odev3_EzgiAtar.Services
{
    public class CurrencyService
    {
        private const string Url = "https://finans.truncgil.com/today.json";

        public async Task<List<Currency>> GetCurrenciesAsync()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // 1. Veriyi çek
                    var json = await client.GetStringAsync(Url);

                    // 2. Truncgil API'si biraz karışıktır, önce Dictionary olarak almamız lazım
                    var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

                    var currencyList = new List<Currency>();

                    // 3. Bize lazım olan para birimlerini seçelim
                    string[] targets = { "USD", "EUR", "GBP", "gram-altin", "ceyrek-altin" };

                    foreach (var key in data.Keys)
                    {
                        // Sadece hedeflediklerimizi veya hepsini alabiliriz. 
                        // API'de "Update_Date" gibi para birimi olmayan alanlar var, onları atlıyoruz.
                        if (key == "Update_Date") continue;

                        // JSON parçasını Currency nesnesine çevir
                        var itemJson = data[key].ToString();
                        var currencyItem = JsonConvert.DeserializeObject<Currency>(itemJson);

                        // İsim düzeltmesi (API bazen teknik isim verir)
                        currencyItem.Name = key.Replace("USD", "Dolar").Replace("EUR", "Euro").Replace("GBP", "Sterlin").Replace("gram-altin", "Gram Altın").Replace("ceyrek-altin", "Çeyrek Altın");

                        currencyList.Add(currencyItem);
                    }

                    return currencyList;
                }
            }
            catch (Exception ex)
            {
                // Hata olursa boş liste dön
                return new List<Currency>();
            }
        }
    }
}