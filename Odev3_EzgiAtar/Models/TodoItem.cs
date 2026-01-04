namespace Odev3_EzgiAtar.Models
{
    public class TodoItem
    {
        // Firebase'in verdiği benzersiz kimlik (ID)
        public string? Key { get; set; }

        public string? Title { get; set; }       // Başlık
        public string? Description { get; set; } // Detay
        public DateTime Date { get; set; }       // Tarih ve Saat
        public bool IsDone { get; set; }         // Yapıldı mı?

        // Listede göstermek için tarih formatı
        public string DateString => Date.ToString("dd/MM/yyyy HH:mm");
    }
}