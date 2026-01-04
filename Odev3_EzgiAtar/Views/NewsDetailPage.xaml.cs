using Odev3_EzgiAtar.Models;

namespace Odev3_EzgiAtar.Views
{
    public partial class NewsDetailPage : ContentPage
    {
        private NewsItem _newsItem;

        public NewsDetailPage(NewsItem item)
        {
            InitializeComponent();
            _newsItem = item;

            // Verileri ekrana bas
            NewsTitle.Text = item.title;
            NewsDate.Text = item.pubDate;
            NewsImage.Source = item.ImageUrl;

            // WebView'da içeriði göster
            var htmlSource = new HtmlWebViewSource();
            htmlSource.Html = $"<html><body><h1>{item.title}</h1><p>{item.description}</p></body></html>";
            NewsWebView.Source = htmlSource;
        }

        private async void Share_Clicked(object sender, EventArgs e)
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Uri = _newsItem.link,
                Title = _newsItem.title
            });
        }

        private async void OpenBrowser_Clicked(object sender, EventArgs e)
        {
            await Launcher.OpenAsync(new Uri(_newsItem.link));
        }
    }
}