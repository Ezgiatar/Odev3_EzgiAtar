using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Odev3_EzgiAtar.Services;
using Odev3_EzgiAtar.Views;

namespace Odev3_EzgiAtar.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _authService;

        // Initialize with empty strings to avoid null warnings
        private string _email = string.Empty;
        private string _password = string.Empty;
        private bool _isBusy;

        public LoginViewModel()
        {
            _authService = new AuthService();
            LoginCommand = new Command(async () => await OnLoginClicked());
            RegisterCommand = new Command(async () => await OnRegisterClicked());
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        private async Task OnLoginClicked()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                if (Application.Current?.Windows[0].Page != null)
                    await Application.Current.Windows[0].Page.DisplayAlert("Hata", "Lütfen tüm alanları doldurun.", "Tamam");
                return;
            }

            IsBusy = true;
            var token = await _authService.LoginAsync(Email, Password);
            IsBusy = false;

            if (!string.IsNullOrEmpty(token))
            {
                // --- EKLENEN KISIM BAŞLANGIÇ ---
                // Giriş başarılıysa kullanıcının mailini temizleyip global değişkene atıyoruz
                string safeKey = Email.Replace(".", "-").Replace("@", "-");
                App.CurrentUserKey = safeKey;
                // --- EKLENEN KISIM BİTİŞ ---

                // Giriş Başarılı: Ana Uygulamaya (AppShell) geçiş yap
                if (Application.Current != null)
                {
                    Application.Current.Windows[0].Page = new AppShell();
                }
            }
            else
            {
                if (Application.Current?.Windows[0].Page != null)
                    await Application.Current.Windows[0].Page.DisplayAlert("Hata", "Giriş başarısız.", "Tamam");
            }
        }

        private async Task OnRegisterClicked()
        {
            if (Application.Current?.Windows[0].Page != null)
                await Application.Current.Windows[0].Page.Navigation.PushModalAsync(new RegisterPage());
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}