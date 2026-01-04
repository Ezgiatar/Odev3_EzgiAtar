using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Odev3_EzgiAtar.Services;

namespace Odev3_EzgiAtar.ViewModels
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _authService;
        private bool _isBusy;

        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }
        public ICommand BackToLoginCommand { get; }

        public RegisterViewModel()
        {
            _authService = new AuthService();
            RegisterCommand = new Command(async () => await OnRegisterClicked());

            // Giriş sayfasına geri dönme komutu
            BackToLoginCommand = new Command(async () =>
            {
                if (Application.Current?.Windows[0].Page?.Navigation != null)
                    await Application.Current.Windows[0].Page.Navigation.PopModalAsync();
            });
        }

        private async Task OnRegisterClicked()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Username))
            {
                if (Application.Current?.Windows[0].Page != null)
                    await Application.Current.Windows[0].Page.DisplayAlert("Uyarı", "Lütfen tüm alanları doldurun.", "Tamam");
                return;
            }

            IsBusy = true;
            string result = await _authService.RegisterAsync(Email, Password, Username);
            IsBusy = false;

            if (result == "Basarili")
            {
                if (Application.Current?.Windows[0].Page != null)
                {
                    await Application.Current.Windows[0].Page.DisplayAlert("Başarılı", "Kayıt oluşturuldu! Giriş yapabilirsiniz.", "Tamam");
                    await Application.Current.Windows[0].Page.Navigation.PopModalAsync(); // Başarılı olunca giriş ekranına dön
                }
            }
            else
            {
                if (Application.Current?.Windows[0].Page != null)
                    await Application.Current.Windows[0].Page.DisplayAlert("Hata", result, "Tamam");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}