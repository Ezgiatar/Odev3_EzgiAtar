using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Odev3_EzgiAtar.Models;
using Odev3_EzgiAtar.Services;
using Odev3_EzgiAtar.Views;

namespace Odev3_EzgiAtar.ViewModels
{
    public class NewsViewModel : INotifyPropertyChanged
    {
        private readonly NewsService _service;
        public ObservableCollection<NewsItem> NewsList { get; set; }

        public ICommand LoadNewsCommand { get; }
        public ICommand OpenDetailCommand { get; }

        public NewsViewModel()
        {
            _service = new NewsService();
            NewsList = new ObservableCollection<NewsItem>();

            // Kategori butonlarına basınca bu komut çalışacak
            LoadNewsCommand = new Command<string>(async (url) => await LoadNews(url));

            // Habere tıklayınca detay açılacak
            OpenDetailCommand = new Command<NewsItem>(async (item) => await OpenDetail(item));

            // Başlangıçta "Manşet" haberlerini yükle
            Task.Run(() => LoadNews("https://www.trthaber.com/manset_articles.rss"));
        }

        private async Task LoadNews(string rssUrl)
        {
            var news = await _service.GetNewsAsync(rssUrl);

            if (Application.Current != null)
            {
                Application.Current.Dispatcher.Dispatch(() =>
                {
                    NewsList.Clear();
                    foreach (var item in news) NewsList.Add(item);
                });
            }
        }

        private async Task OpenDetail(NewsItem item)
        {
            if (item == null) return;
            // Detay sayfasına veriyi gönderiyoruz
            if (Application.Current?.Windows[0].Page != null)
                await Application.Current.Windows[0].Page.Navigation.PushAsync(new NewsDetailPage(item));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}