namespace Odev3_EzgiAtar.Services
{
    public static class StringHelper
    {
        public static string ConvertToEnglish(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            // Önce Türkçe karakterleri düzelt
            text = text.Replace('ç', 'c').Replace('Ç', 'C')
                       .Replace('ğ', 'g').Replace('Ğ', 'G')
                       .Replace('ı', 'i').Replace('İ', 'I')
                       .Replace('ö', 'o').Replace('Ö', 'O')
                       .Replace('ş', 's').Replace('Ş', 'S')
                       .Replace('ü', 'u').Replace('Ü', 'U');

            // Sonra hepsini BÜYÜK HARFE çevir (MGM böyle istiyor)
            return text.ToUpperInvariant();
        }
    }
}