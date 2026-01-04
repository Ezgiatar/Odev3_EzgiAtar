using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Odev3_EzgiAtar.Models;
using Odev3_EzgiAtar.Services;
using Odev3_EzgiAtar.Views;

namespace Odev3_EzgiAtar.ViewModels
{
    public class TodoViewModel : INotifyPropertyChanged
    {
        private readonly TodoService _service;
        public ObservableCollection<TodoItem> Todos { get; set; }
        private bool _isBusy;

        public ICommand RefreshCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public TodoViewModel()
        {
            _service = new TodoService();
            Todos = new ObservableCollection<TodoItem>();

            RefreshCommand = new Command(async () => await LoadData());
            AddCommand = new Command(async () => await OnAdd());
            EditCommand = new Command<TodoItem>(async (item) => await OnEdit(item));
            DeleteCommand = new Command<TodoItem>(async (item) => await OnDelete(item));
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        public async Task LoadData()
        {
            IsBusy = true;
            var list = await _service.GetTodosAsync();

            Todos.Clear();
            // Tarihe göre sıralayıp ekle (En yakın tarih en üstte)
            foreach (var item in list.OrderBy(x => x.Date))
            {
                Todos.Add(item);
            }
            IsBusy = false;
        }

        private async Task OnAdd()
        {
            // Yeni görev için boş detay sayfası aç
            if (Application.Current?.Windows[0].Page != null)
                await Application.Current.Windows[0].Page.Navigation.PushAsync(new TodoDetailPage(null));
        }

        private async Task OnEdit(TodoItem item)
        {
            // Mevcut görevi düzenlemek için sayfayı aç
            if (Application.Current?.Windows[0].Page != null)
                await Application.Current.Windows[0].Page.Navigation.PushAsync(new TodoDetailPage(item));
        }

        private async Task OnDelete(TodoItem item)
        {

            if (Application.Current?.Windows[0].Page != null)
            {
                bool answer = await Application.Current.Windows[0].Page.DisplayAlert("Silinsin mi?", "Bu görevi silmek istediğinize emin misiniz?", "Evet", "Hayır");
                if (answer)
                {
                    await _service.DeleteTodoAsync(item.Key);
                    await LoadData(); // Listeyi yenile
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}