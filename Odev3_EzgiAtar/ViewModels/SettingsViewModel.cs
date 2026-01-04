using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Odev3_EzgiAtar.Views; // LoginPage'e erişim için

namespace Odev3_EzgiAtar.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private bool _isDarkTheme;

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (_isDarkTheme != value)
                {
                    _isDarkTheme = value;
                    OnPropertyChanged();
                    ChangeTheme(value);
                }
            }
        }

        public ICommand LogoutCommand { get; }
        public ICommand OpenUrlCommand { get; }

        public SettingsViewModel()
        {
            if (Application.Current != null)
            {
                _isDarkTheme = Application.Current.UserAppTheme == AppTheme.Dark;
            }

            // Çıkış Yap Komutu
            LogoutCommand = new Command(async () => await PerformLogout());

            // Link Açma Komutu (GitHub vb.)
            OpenUrlCommand = new Command<string>(async (url) => await Launcher.OpenAsync(new Uri(url)));
        }

        private void ChangeTheme(bool isDark)
        {
            if (Application.Current != null)
            {
                Application.Current.UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;
            }
        }

        private async Task PerformLogout()
        {
            bool answer = await Application.Current.Windows[0].Page.DisplayAlert("Çıkış", "Oturumu kapatmak istediğinize emin misiniz?", "Evet", "Vazgeç");

            if (answer)
            {
                // Uygulamanın ana sayfasını tekrar Login sayfası yapıyoruz.
                // Bu işlem "Navigation Stack"i sıfırlar.
                Application.Current.Windows[0].Page = new NavigationPage(new LoginPage());
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}