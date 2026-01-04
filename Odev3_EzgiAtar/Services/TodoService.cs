using Firebase.Database;
using Firebase.Database.Query;
using Odev3_EzgiAtar.Models;

namespace Odev3_EzgiAtar.Services
{
    public class TodoService
    {
        // Kendi linkin burada kalsın
        private const string BaseUrl = "https://ezgiatar-6f1d7-default-rtdb.firebaseio.com/";

        private readonly FirebaseClient _client;

        public TodoService()
        {
            _client = new FirebaseClient(BaseUrl);
        }

        // YARDIMCI METOT: O anki kullanıcının yolunu verir
        // Eğer giriş yapılmamışsa (hata olmasın diye) "Genel" klasörüne atar
        private ChildQuery GetUserTodoReference()
        {
            string userKey = string.IsNullOrEmpty(App.CurrentUserKey) ? "Genel" : App.CurrentUserKey;

            // Veri Yolu: Todos -> KullaniciMaili -> Görevler
            return _client.Child("Todos").Child(userKey);
        }

        // 1. Görev Ekle
        public async Task AddTodoAsync(TodoItem item)
        {
            // Child("Todos") yerine GetUserTodoReference() kullanıyoruz
            await GetUserTodoReference().PostAsync(item);
        }

        // 2. Tüm Görevleri Getir
        public async Task<List<TodoItem>> GetTodosAsync()
        {
            try
            {
                var todos = await GetUserTodoReference().OnceAsync<TodoItem>();

                return todos.Select(t => new TodoItem
                {
                    Key = t.Key,
                    Title = t.Object.Title,
                    Description = t.Object.Description,
                    Date = t.Object.Date,
                    IsDone = t.Object.IsDone
                }).ToList();
            }
            catch
            {
                return new List<TodoItem>();
            }
        }

        // 3. Görev Sil
        public async Task DeleteTodoAsync(string key)
        {
            await GetUserTodoReference().Child(key).DeleteAsync();
        }

        // 4. Görev Güncelle
        public async Task UpdateTodoAsync(TodoItem item)
        {
            await GetUserTodoReference().Child(item.Key).PutAsync(item);
        }
    }
}